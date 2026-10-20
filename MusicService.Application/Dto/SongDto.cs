using MusicService.Music.Domain;

namespace MusicService.Application.Dto
{
    /// <summary>
    /// Песня (произведение) для чтения (выдача API).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Даты представлены строками в формате <c>yyyy</c>, <c>yyyy-MM</c>, <c>yyyy-MM-dd</c>;
    /// <see langword="null"/> — дата неизвестна.
    /// </para>
    /// </remarks>
    /// <param name="Id"><see cref="Song.Id"/>.</param>
    /// <param name="Title"><see cref="Song.Title"/>.</param>
    /// <param name="MainArtistIds"><see cref="Song.MainArtistIds"/>.</param>
    /// <param name="ComposerIds"><see cref="Song.ComposerIds"/>.</param>
    /// <param name="AuthorIds"><see cref="Song.AuthorIds"/>.</param>
    /// <param name="Genres">Строковое представление <see cref="Song.Genres"/>.</param>
    /// <param name="ReleaseDate">Строковое представление <see cref="Song.ReleaseDate"/>.</param>
    public sealed record SongDto(
        Guid Id,
        string Title,
        IReadOnlyCollection<Guid> MainArtistIds,
        IReadOnlyCollection<Guid> ComposerIds,
        IReadOnlyCollection<Guid> AuthorIds,
        IReadOnlyCollection<string> Genres,
        string? ReleaseDate);
}
