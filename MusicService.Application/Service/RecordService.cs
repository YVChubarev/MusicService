using MusicService.Application.Dto;
using MusicService.Music.Domain;
using MusicService.SharedKernel.Repos;

namespace MusicService.Application.Service
{
    /// <summary>
    /// Сервис для работы с <see cref="Record"/>.
    /// </summary>
    /// <remarks>
    /// Создание записи: забирает загруженные исходники из <see cref="IUploadStorage"/>,
    /// перемещает их в постоянное хранилище под <c>{recordId}/audio.{ext}</c>
    /// и <c>{recordId}/video.{ext}</c>, создаёт дорожки.
    ///
    /// <b>MVP-заглушки (TODO — заменить при реализации транскодирования):</b>
    /// <list type="bullet">
    ///   <item><description>Качество всегда <see cref="AudioQuality.Low"/> / <see cref="VideoQuality.ULD"/>.</description></item>
    ///   <item><description>Транскодирования нет — файл копируется как есть.</description></item>
    ///   <item><description>Длительность — фиксированная заглушка <see cref="StubDuration"/>.</description></item>
    ///   <item><description>Codec — из расширения файла; bitrate — фиксированные значения.</description></item>
    ///   <item><description>Видео-размеры — фиксированные (640×360).</description></item>
    /// </list>
    /// </remarks>
    public sealed class RecordService(
        IRepository<Record> recordRepo,
        IRepository<Song> songRepo,
        IUploadStorage uploads,
        string mediaRoot)
    {
        // TODO: убрать, когда появится probe (ffprobe / TagLib#).
        private static readonly TimeSpan StubDuration = TimeSpan.FromSeconds(200);
        private const string AUDIO_FOLDER = "audio";
        private const string VIDEO_FOLDER = "video";
        private const string COVER_FILENAME = "cover";
        private readonly SemaphoreSlim recordRepoLock = new(1, 1);

        public async Task<RecordDto?> TryGetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var record = await recordRepo.TryGetValueAsync(id, ct).ConfigureAwait(false);
            return record?.ToDto();
        }

        public async Task<RecordDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var record = await recordRepo.GetValueAsync(id, ct).ConfigureAwait(false);
            return record.ToDto();
        }

        public async Task<RecordDto> CreateAsync(
            Guid songId,
            RecordRequestData request,
            CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            if (!await songRepo.ContainsAsync(songId, ct).ConfigureAwait(false))
                throw new KeyNotFoundException($"Song with id '{songId}' not found.");

            // --- 1. Достаём загруженный исходник аудио ---
            var audioSource = await uploads.GetPathAsync(request.SourceAudioUploadId, ct).ConfigureAwait(false)
                ?? throw new ArgumentException(
                    $"Upload '{request.SourceAudioUploadId}' not found.", nameof(request));

            // --- 2. Готовим папку записи
            var recordId = Guid.NewGuid();
            var recordDir = Path.Combine(mediaRoot, recordId.ToString("N"));
            Directory.CreateDirectory(recordDir);

            // --- 3. Перемещаем аудио на постоянное место ---
            var audioExt = Path.GetExtension(audioSource);
            var audioDir = Path.Combine(recordDir, AUDIO_FOLDER);
            Directory.CreateDirectory(audioDir);
            var audioDest = Path.Combine(audioDir, AudioQuality.Low.ToString().ToLower() + audioExt); // TODO: из probe
            File.Move(audioSource, audioDest, overwrite: true);

            var audioTrack = new AudioTrack(
                url: Path.GetRelativePath(mediaRoot, audioDest),   // "{recordId:N}/audio/{quality}.mp3"
                quality: AudioQuality.Low,                         // TODO: определять по probe
                codec: audioExt.TrimStart('.').ToLowerInvariant(), // TODO: из probe
                bitrateKbps: 128);                                 // TODO: из probe

            // --- 4. Видео (опционально) ---
            VideoTrack[] videoTracks = [];
            if (request.SourceVideoUploadId is { } videoUploadId)
            {
                var videoSource = await uploads.GetPathAsync(videoUploadId, ct).ConfigureAwait(false)
                    ?? throw new ArgumentException(
                        $"Upload '{videoUploadId}' not found.", nameof(request));

                var videoExt = Path.GetExtension(videoSource);
                var videoDir = Path.Combine(recordDir, VIDEO_FOLDER);
                var videoDest = Path.Combine(videoDir, VideoQuality.ULD.ToString().ToLower() + videoExt); // TODO
                File.Move(videoSource, videoDest, overwrite: true);

                videoTracks =
                [
                    new VideoTrack(
                        url: Path.GetRelativePath(mediaRoot, videoDest),
                        quality: VideoQuality.ULD,                  // TODO
                        codec: videoExt.TrimStart('.').ToLowerInvariant(),
                        bitrateKbps: 500,
                        width: 640, height: 360, frameRate: 30),    // TODO: из probe
                ];
            }

            // --- 5. Обложка (опционально) ---
            string? coverPath = null;
            if (request.SourceCoverUploadId is { } coverUploadId)
            {
                var coverSource = await uploads.GetPathAsync(coverUploadId, ct).ConfigureAwait(false)
                    ?? throw new ArgumentException(
                        $"Upload '{coverUploadId}' not found.", nameof(request));

                var coverExt = Path.GetExtension(coverSource);
                var coverDest = Path.Combine(recordDir, COVER_FILENAME + coverExt);
                File.Move(coverSource, coverDest, overwrite: true);

                coverPath = Path.GetRelativePath(mediaRoot, coverDest);
            }

            // --- 6. Собираем запись ---
            var record = request.ToDomain(
                songId: songId,
                duration: StubDuration,                             // TODO: из probe
                audio: [audioTrack],
                video: videoTracks,
                coverUrl: coverPath,
                id: recordId);

            await recordRepoLock.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                await recordRepo.AddAsync(record, ct).ConfigureAwait(false);
            }
            finally
            {
                recordRepoLock.Release();
            }
            return record.ToDto();
        }

        public async Task<bool> RemoveAsync(Guid id, CancellationToken ct = default)
        {
            var record = await recordRepo.TryGetValueAsync(id, ct).ConfigureAwait(false);
            if (record is null) return false;

            // Удаляем медиа-файлы до удаления записи.
            var recordDir = Path.Combine(mediaRoot, id.ToString("N"));
            if (Directory.Exists(recordDir))
            {
                try { Directory.Delete(recordDir, recursive: true); }
                catch (IOException) { /* файл занят — оставим, вычистит фоновый GC */ }
            }

            await recordRepoLock.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                return await recordRepo.RemoveAsync(id, ct).ConfigureAwait(false);
            }
            finally
            {
                recordRepoLock.Release();
            }
            
        }

        /// <summary>
        /// Возвращает путь к файлу обложки записи.
        /// </summary>
        /// <returns>
        /// Абсолютный путь к существующему файлу, либо <see langword="null"/>,
        /// если запись не найдена или обложка не установлена.
        /// </returns>
        public async Task<string?> TryGetCoverPathAsync(Guid id, CancellationToken ct = default)
        {
            var record = await recordRepo.TryGetValueAsync(id, ct).ConfigureAwait(false);
            if (record?.CoverUrl is not { Length: > 0 } relative)
                return null;

            var path = Path.GetFullPath(Path.Combine(mediaRoot, relative));
            return File.Exists(path) ? path : null;
        }

        /// <summary>
        /// Возвращает путь к файлу аудио записи.
        /// </summary>
        /// <returns>
        /// Абсолютный путь к существующему файлу, либо <see langword="null"/>,
        /// если запись не найдена.
        /// </returns>
        public async Task<string?> TryGetAudioPathAsync(Guid id, AudioQuality? quality, CancellationToken ct = default)
        {
            var record = await recordRepo.TryGetValueAsync(id, ct).ConfigureAwait(false);
            var audio = record?.Audio.LastOrDefault(i => quality is null || quality == i.Quality);

            if (audio?.Url is not { Length: > 0 } relative)
                return null;

            var path = Path.GetFullPath(Path.Combine(mediaRoot, relative));
            return File.Exists(path) ? path : null;
        }

        public async Task<RecordDto?> GetRandomAsync(CancellationToken ct = default)
        {
            await recordRepoLock.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                var size = await recordRepo.CountAsync(ct).ConfigureAwait(false);
                if (size == 0) return null; // пустая коллекция - вернуть null

                var random = Random.Shared.NextInt64(size);
                var skiped = 0L;

                var enumerator = recordRepo.GetAsyncEnumerator(ct);

                while(await enumerator.MoveNextAsync().ConfigureAwait(false))
                    if (skiped++ == random) return enumerator.Current.ToDto();

                return null;
            }
            finally
            {
                recordRepoLock.Release();
            }
        }
    }
}
