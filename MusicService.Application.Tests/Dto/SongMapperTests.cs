using MusicService.Application.Dto;
using MusicService.Music.Domain;

namespace MusicService.Application.Tests.Dto
{
    public class SongMapperTests
    {
        private static readonly Guid ArtistId = Guid.NewGuid();
        private static readonly Guid ComposerId = Guid.NewGuid();
        private static readonly Guid AuthorId = Guid.NewGuid();

        private static SongRequestData MakeRequest(
            string title = "Song",
            IReadOnlyCollection<Guid>? mainArtists = null,
            IReadOnlyCollection<Guid>? composers = null,
            IReadOnlyCollection<Guid>? authors = null,
            IReadOnlyCollection<string>? genres = null,
            string? releaseDate = null)
            => new(title, mainArtists, composers, authors, genres, releaseDate);

        private static Song MakeSong(
            IReadOnlyCollection<Guid>? mainArtists = null,
            IReadOnlyCollection<Guid>? composers = null,
            IReadOnlyCollection<Guid>? authors = null,
            IReadOnlyCollection<Genre>? genres = null,
            PartialDate? releaseDate = null,
            string? title = null) => new()
            {
                Title = title ?? "Song",
                MainArtistIds = mainArtists ?? [],
                ComposerIds = composers ?? [],
                AuthorIds = authors ?? [],
                Genres = genres ?? [],
                ReleaseDate = releaseDate ?? PartialDate.Unknown,
            };

        // ---------- ToDto ----------

        [Fact]
        public void ToDto_MapsAllFields()
        {
            var song = new Song
            {
                Id = Guid.NewGuid(),
                Title = "Bohemian Rhapsody",
                MainArtistIds = [ArtistId],
                ComposerIds = [ComposerId],
                AuthorIds = [AuthorId],
                Genres = [new Genre("rock"), new Genre("classic rock")],
                ReleaseDate = new PartialDate(1975, 10, 31),
            };

            var dto = song.ToDto();

            Assert.Equal(song.Id, dto.Id);
            Assert.Equal("Bohemian Rhapsody", dto.Title);
            Assert.Equal([ArtistId], dto.MainArtistIds);
            Assert.Equal([ComposerId], dto.ComposerIds);
            Assert.Equal([AuthorId], dto.AuthorIds);
            Assert.Equal(["rock", "classic rock"], dto.Genres);
            Assert.Equal("1975-10-31", dto.ReleaseDate);
        }

        [Fact]
        public void ToDto_UnknownReleaseDate_ReturnsNull()
            => Assert.Null(MakeSong(releaseDate: PartialDate.Unknown).ToDto().ReleaseDate);

        [Fact]
        public void ToDto_EmptyCollections_ReturnsEmpty()
        {
            var dto = MakeSong().ToDto();

            Assert.Empty(dto.MainArtistIds);
            Assert.Empty(dto.ComposerIds);
            Assert.Empty(dto.AuthorIds);
            Assert.Empty(dto.Genres);
        }

        // ---------- ToDomain (create) ----------

        [Fact]
        public void ToDomain_MapsAllFields()
        {
            var request = MakeRequest(
                title: "Bohemian Rhapsody",
                mainArtists: [ArtistId],
                composers: [ComposerId],
                authors: [AuthorId],
                genres: ["rock", "pop"],
                releaseDate: "1975-10-31");

            var song = request.ToDomain();

            Assert.NotEqual(Guid.Empty, song.Id);
            Assert.Equal("Bohemian Rhapsody", song.Title);
            Assert.Equal([ArtistId], song.MainArtistIds);
            Assert.Equal([ComposerId], song.ComposerIds);
            Assert.Equal([AuthorId], song.AuthorIds);
            Assert.Equal(2, song.Genres.Count);
            Assert.Equal("1975-10-31", song.ReleaseDate.ToString());
        }

        [Fact]
        public void ToDomain_NullCollections_UseEmptyDefaults()
        {
            var song = MakeRequest().ToDomain();

            Assert.Empty(song.MainArtistIds);
            Assert.Empty(song.ComposerIds);
            Assert.Empty(song.AuthorIds);
            Assert.Empty(song.Genres);
            Assert.Equal(PartialDate.Unknown, song.ReleaseDate);
        }

        [Fact]
        public void ToDomain_InvalidReleaseDate_LeavesUnknown()
        {
            var song = MakeRequest(releaseDate: "not a date").ToDomain();

            Assert.Equal(PartialDate.Unknown, song.ReleaseDate);
        }

        [Fact]
        public void ToDomain_UnknownGenre_FilteredByDomain()
        {
            var song = MakeRequest(genres: ["rock", "unknown", "pop"]).ToDomain();

            Assert.Equal(2, song.Genres.Count);
            Assert.All(song.Genres, g => Assert.False(g.IsUnknown));
        }

        [Fact]
        public void ToDomain_DuplicateGenres_DedupedByDomain()
        {
            var song = MakeRequest(genres: ["rock", "ROCK", "pop"]).ToDomain();

            Assert.Equal(2, song.Genres.Count);
        }

        [Fact]
        public void ToDomain_EmptyGuidInArtists_FilteredByDomain()
        {
            var song = MakeRequest(mainArtists: [ArtistId, Guid.Empty]).ToDomain();

            Assert.Equal([ArtistId], song.MainArtistIds);
        }

        [Fact]
        public void ToDomain_WhitespaceTitle_ThrowsFromDomain()
        {
            var request = MakeRequest(title: "   ");

            Assert.Throws<ArgumentException>(() => request.ToDomain());
        }

        // ---------- ToDomain (update, with id) ----------

        [Fact]
        public void ToDomain_WithId_SetsId()
        {
            var id = Guid.NewGuid();

            var song = MakeRequest().ToDomain(id);

            Assert.Equal(id, song.Id);
        }

        [Fact]
        public void ToDomain_WithEmptyId_ThrowsFromDomain()
        {
            var request = MakeRequest();

            Assert.Throws<ArgumentException>(() => request.ToDomain(Guid.Empty));
        }
    }
}