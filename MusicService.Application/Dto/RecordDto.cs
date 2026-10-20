using MusicService.Music.Domain;

namespace MusicService.Application.Dto
{
    /// <summary>
    /// Запись (конкретное исполнение песни) для чтения (выдача API).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Даты представлены строками в формате <c>yyyy</c>, <c>yyyy-MM</c>, <c>yyyy-MM-dd</c>;
    /// <see langword="null"/> — дата неизвестна.
    /// </para>
    /// <para>
    /// Ссылки на файлы (<see cref="AudioTrack.Url"/>, <see cref="VideoTrack.Url"/>,
    /// <see cref="Record.CoverUrl"/>, <see cref="Record.Lyrics"/>) в DTO не передаются.
    /// Поток запрашивается по шаблону <c>GET /api/records/{recordId}/audio/{quality}</c> или
    /// <c>GET /api/records/{recordId}/video/{quality}</c>, где <c>quality</c> — код из
    /// <see cref="AudioTrackDto.Quality"/> / <see cref="VideoTrackDto.Quality"/>. Обложка —
    /// <c>GET /api/records/{recordId}/cover</c>.
    /// </para>
    /// </remarks>
    /// <param name="Id"><see cref="Record.Id"/>.</param>
    /// <param name="SongId"><see cref="Record.SongId"/>.</param>
    /// <param name="Type">Строковое представление <see cref="Record.Type"/>.</param>
    /// <param name="Subtitle"><see cref="Record.Subtitle"/>.</param>
    /// <param name="Language">Строковое представление <see cref="Record.Language"/>.</param>
    /// <param name="ReleaseDate">Строковое представление <see cref="Record.ReleaseDate"/>.</param>
    /// <param name="Genres">Строковое представление <see cref="Record.Genres"/>.</param>
    /// <param name="MainArtistIds"><see cref="Record.MainArtistIds"/>.</param>
    /// <param name="FeatArtistIds"><see cref="Record.FeatArtistIds"/>.</param>
    /// <param name="DurationMs">Длительность записи в миллисекундах.</param>
    /// <param name="VideoToAudioOffsetMs">
    /// Смещение синхронизации аудио и видео в миллисекундах.
    /// Формула для клиента: <c>audioPos = videoPos + videoToAudioOffsetMs</c>.
    /// </param>
    /// <param name="Audio">Доступные аудиодорожки (отсортированы по качеству).</param>
    /// <param name="Video">Доступные видеодорожки (отсортированы по качеству); пустой — если клипа нет.</param>
    public sealed record RecordDto(
        Guid Id,
        Guid SongId,
        string Type,
        string? Subtitle,
        string? Language,
        string? ReleaseDate,
        IReadOnlyCollection<string> Genres,
        IReadOnlyCollection<Guid> MainArtistIds,
        IReadOnlyCollection<Guid> FeatArtistIds,
        long DurationMs,
        long VideoToAudioOffsetMs,
        IReadOnlyCollection<AudioTrackDto> Audio,
        IReadOnlyCollection<VideoTrackDto> Video);
}
