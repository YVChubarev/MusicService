using MusicService.Music.Domain;

namespace MusicService.Application.Dto
{
    /// <summary>
    /// Запись для создания (тело запроса).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Клиент передаёт <b>ссылки на исходники</b> в максимальном доступном качестве
    /// (<paramref name="SourceAudioUploadId"/> обязательно, <paramref name="SourceVideoUploadId"/> — опционально).
    /// Аудио/видеодорожки по качествам, длительность и обложка строятся сервером:
    /// он скачивает исходники, валидирует, сжимает в целевые качества, после чего
    /// создаёт запись с готовыми <see cref="AudioTrack"/>/<see cref="VideoTrack"/>.
    /// </para>
    /// <para>
    /// Даты — строками в формате <c>yyyy</c>, <c>yyyy-MM</c>, <c>yyyy-MM-dd</c>;
    /// <see langword="null"/> или пустая строка — дата неизвестна.
    /// </para>
    /// </remarks>
    /// <param name="SourceAudioUploadId">
    /// Идентификатор загруженного аудиофайла.
    /// </param>
    /// <param name="SourceVideoUploadId">
    /// Идентификатор загруженного видеофайла; <see langword="null"/> — клипа нет.
    /// </param>
    /// <param name="SourceCoverUploadId">
    /// Идентификатор загруженного файла обложкм; <see langword="null"/> — нет.
    /// </param>
    /// <param name="Type">Код типа записи (<c>"studio"</c>, <c>"live"</c>, <c>"remix"</c>…); <see langword="null"/> — <see cref="RecordType.Unknown"/>.</param>
    /// <param name="Subtitle">Подзаголовок; <see langword="null"/> — отсутствует.</param>
    /// <param name="Language">Код языка (ISO 639-1); <see langword="null"/> — не указан.</param>
    /// <param name="ReleaseDate">Дата релиза записи.</param>
    /// <param name="Genres">Коды жанров; <see langword="null"/> — пустая коллекция.</param>
    /// <param name="MainArtistIds">Идентификаторы основных исполнителей; <see langword="null"/> — пустая коллекция.</param>
    /// <param name="FeatArtistIds">Идентификаторы соисполнителей; <see langword="null"/> — пустая коллекция.</param>
    /// <param name="VideoToAudioOffsetMs">
    /// Смещение синхронизации аудио и видео в миллисекундах.
    /// Имеет смысл только при заданном <paramref name="SourceVideoUploadId"/>; при отсутствии
    /// клипа — <c>0</c>.
    /// </param>
    public sealed record RecordRequestData(
        Guid SourceAudioUploadId,
        Guid? SourceVideoUploadId,
        Guid? SourceCoverUploadId,
        string? Type,
        string? Subtitle,
        string? Language,
        string? ReleaseDate,
        IReadOnlyCollection<string>? Genres,
        IReadOnlyCollection<Guid>? MainArtistIds,
        IReadOnlyCollection<Guid>? FeatArtistIds,
        long VideoToAudioOffsetMs);
}
