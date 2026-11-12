using MusicService.Application.Abstractions;
using MusicService.Domain;

namespace MusicService.Application.Records.StreamRecord
{
    /// <summary>
    /// Use case: потоковое воспроизведение записи.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Алгоритм:
    /// <list type="number">
    ///   <item>Находит запись по идентификатору.</item>
    ///   <item>Проверяет, что у записи есть аудиодорожки.</item>
    ///   <item>
    ///   Определяет запрошенное качество:
    ///   <list type="bullet">
    ///     <item>код не указан → <see cref="IQualityRegistry.GetMaxAsync"/>;</item>
    ///     <item>код указан и известен → соответствующее <see cref="Quality"/>;</item>
    ///     <item>код указан и неизвестен → <see cref="IQualityRegistry.GetMaxAsync"/> (fallback, не ошибка).</item>
    ///   </list>
    ///   </item>
    ///   <item>Выбирает дорожку: точное совпадение по качеству, иначе лучшее доступное у записи.</item>
    ///   <item>Открывает поток через <see cref="IAudioSource"/>.</item>
    ///   <item>Применяет Range: вычисляет фактический диапазон и позиционирует поток.</item>
    /// </list>
    /// </para>
    /// <para>
    /// Range-логика реализована здесь, а не в API, чтобы её можно было тестировать
    /// без HTTP и чтобы Api оставался тонким слоем.
    /// </para>
    /// </remarks>
    public sealed class StreamRecordHandler
    {
        private readonly IRecordRepository _records;
        private readonly IQualityRegistry _qualities;
        private readonly IAudioSource _audioSource;

        /// <summary>
        /// Создаёт handler.
        /// </summary>
        public StreamRecordHandler(
            IRecordRepository records,
            IQualityRegistry qualities,
            IAudioSource audioSource)
        {
            _records = records ?? throw new ArgumentNullException(nameof(records));
            _qualities = qualities ?? throw new ArgumentNullException(nameof(qualities));
            _audioSource = audioSource ?? throw new ArgumentNullException(nameof(audioSource));
        }

        /// <summary>
        /// Выполняет use case.
        /// </summary>
        public async Task<StreamRecordOutcome> HandleAsync(
            StreamRecordQuery query,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            var record = await _records.GetByIdAsync(query.RecordId, cancellationToken)
                .ConfigureAwait(false);

            if (record is null)
                return StreamRecordOutcome.Failure(StreamRecordError.RecordNotFound);

            if (record.Audio.Count == 0)
                return StreamRecordOutcome.Failure(StreamRecordError.NoAudioTracks);

            // Шаг 1: строковый код → Quality (единственная точка сопоставления).
            var requestedQuality = await ResolveQualityAsync(query.QualityCode, cancellationToken)
                .ConfigureAwait(false);

            // Шаг 2: Quality → конкретная дорожка (точное совпадение или fallback 2b).
            // record.Audio гарантированно не пуст и не содержит null, поэтому track != null.
            var track = SelectTrack(record, requestedQuality);

            var opened = await _audioSource.OpenAsync(record.Id, track.Quality, cancellationToken)
                .ConfigureAwait(false);

            if (opened is null)
                return StreamRecordOutcome.Failure(StreamRecordError.AudioUnavailable);

            return ApplyRange(opened, query);
        }

        private async Task<Quality> ResolveQualityAsync(
            string? qualityCode,
            CancellationToken cancellationToken)
        {
            // Пустой/пробельный код эквивалентен отсутствию.
            if (string.IsNullOrWhiteSpace(qualityCode))
                return await _qualities.GetMaxAsync(cancellationToken).ConfigureAwait(false);

            var found = await _qualities.FindAsync(qualityCode, cancellationToken).ConfigureAwait(false);

            // Неизвестный код — не ошибка: fallback на максимальное качество.
            return found ?? await _qualities.GetMaxAsync(cancellationToken).ConfigureAwait(false);
        }

        private static Track SelectTrack(Record record, Quality requested)
        {
            // record.Audio отсортирован по возрастанию Quality.Order.
            var exact = record.Audio.FirstOrDefault(t => t.Quality.Equals(requested));
            if (exact is not null)
                return exact;

            // Уровень 2b: лучшее доступное у записи.
            // record.Audio.Count > 0 гарантированно (проверено в HandleAsync).
            return record.Audio.Last();
        }

        private static StreamRecordOutcome ApplyRange(AudioStream opened, StreamRecordQuery query)
        {
            // Длина неизвестна — Range не поддерживаем, отдаём весь поток как есть.
            if (opened.Length is not long totalLength || totalLength <= 0)
            {
                return StreamRecordOutcome.Success(new StreamRecordResult(
                    opened.Content,
                    opened.ContentType,
                    TotalLength: opened.Length ?? 0,
                    RangeStart: 0,
                    RangeEnd: Math.Max(0, (opened.Length ?? 0) - 1)));
            }

            // Range не запрошен — весь ресурс.
            if (query.RangeStart is null && query.RangeEnd is null)
            {
                return StreamRecordOutcome.Success(new StreamRecordResult(
                    opened.Content,
                    opened.ContentType,
                    totalLength,
                    RangeStart: 0,
                    RangeEnd: totalLength - 1));
            }

            if (!opened.SupportsRangeRequests)
            {
                opened.Content.Dispose();
                return StreamRecordOutcome.Failure(StreamRecordError.RangeNotSatisfiable);
            }

            long start = query.RangeStart ?? 0;
            long end = query.RangeEnd ?? (totalLength - 1);

            if (start < 0 || start >= totalLength || end < start)
            {
                opened.Content.Dispose();
                return StreamRecordOutcome.Failure(StreamRecordError.RangeNotSatisfiable);
            }

            if (end >= totalLength)
                end = totalLength - 1;

            // InMemory-поток всегда seek; для не-seek потоков Range не поддерживаем.
            if (!opened.Content.CanSeek)
            {
                opened.Content.Dispose();
                return StreamRecordOutcome.Failure(StreamRecordError.RangeNotSatisfiable);
            }

            opened.Content.Seek(start, SeekOrigin.Begin);

            return StreamRecordOutcome.Success(new StreamRecordResult(
                opened.Content,
                opened.ContentType,
                totalLength,
                RangeStart: start,
                RangeEnd: end));
        }
    }
}