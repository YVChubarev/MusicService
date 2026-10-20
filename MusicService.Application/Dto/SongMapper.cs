using MusicService.Music.Domain;

namespace MusicService.Application.Dto
{
    internal static class SongMapper
    {
        public static SongDto ToDto(this Song value) => new(
            value.Id,
            value.Title,
            value.MainArtistIds,
            value.ComposerIds,
            value.AuthorIds,
            value.Genres.ToDto(),
            value.ReleaseDate.ToDto());

        public static Song ToDomain(this SongRequestData value) => new()
        {
            Title = value.Title ?? string.Empty,
            MainArtistIds = value.MainArtistIds ?? [],
            ComposerIds = value.ComposerIds ?? [],
            AuthorIds = value.AuthorIds ?? [],
            Genres = value.Genres.ToGenreArray(),
            ReleaseDate = value.ReleaseDate.ToPartialDate(),
        };

        public static Song ToDomain(this SongRequestData value, Guid id) => new()
        {
            Id = id,
            Title = value.Title ?? string.Empty,
            MainArtistIds = value.MainArtistIds ?? [],
            ComposerIds = value.ComposerIds ?? [],
            AuthorIds = value.AuthorIds ?? [],
            Genres = value.Genres.ToGenreArray(),
            ReleaseDate = value.ReleaseDate.ToPartialDate(),
        };
    }
}
