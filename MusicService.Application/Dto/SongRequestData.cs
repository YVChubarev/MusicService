using MusicService.Music.Domain;

namespace MusicService.Application.Dto
{
    /// <summary>
    /// Песня (произведение) для записи.
    /// </summary>
    /// <remarks>
    /// Даты представлены строками в формате <c>yyyy</c>, <c>yyyy-MM</c>, <c>yyyy-MM-dd</c>;
    /// <see langword="null"/> / <c>unknown</c> — дата неизвестна.
    /// </remarks>
    /// <param name="Title"><see cref="Song.Title"/>.</param>
    /// <param name="MainArtistIds"><see cref="Song.MainArtistIds"/>.</param>
    /// <param name="ComposerIds"><see cref="Song.ComposerIds"/>.</param>
    /// <param name="AuthorIds"><see cref="Song.AuthorIds"/>.</param>
    /// <param name="Genres">Строковое представление <see cref="Song.Genres"/>.</param>
    /// <param name="ReleaseDate">Строковое представление <see cref="Song.ReleaseDate"/>.</param>
    public sealed record SongRequestData(
        string Title,
        IReadOnlyCollection<Guid>? MainArtistIds = null,
        IReadOnlyCollection<Guid>? ComposerIds = null,
        IReadOnlyCollection<Guid>? AuthorIds = null,
        IReadOnlyCollection<string>? Genres = null,
        string? ReleaseDate = null);
}
