using MusicService.Application.Dto;
using MusicService.Music.Domain;

namespace MusicService.Application.Tests.Dto
{
    public class GenreMapperTests
    {
        // ---------- ToDto ----------

        [Fact]
        public void ToDto_ValidGenre_ReturnsCode()
            => Assert.Equal("rock", new Genre("rock").ToDto());

        [Fact]
        public void ToDto_NormalizedGenre_ReturnsLowercaseCode()
            => Assert.Equal("rock", new Genre("ROCK").ToDto());

        [Fact]
        public void ToDto_Unknown_ReturnsEmptyString()
            => Assert.Equal("", Genre.Unknown.ToDto());

        [Fact]
        public void ToDto_NullCollection_ReturnsEmpty()
            => Assert.Empty(((IEnumerable<Genre>?)null).ToDto());

        [Fact]
        public void ToDto_EmptyCollection_ReturnsEmpty()
            => Assert.Empty(Array.Empty<Genre>().ToDto());

        [Fact]
        public void ToDto_Collection_ReturnsCodes()
        {
            var genres = new[] { new Genre("rock"), new Genre("pop") };
            Assert.Equal(["rock", "pop"], genres.ToDto());
        }

        [Fact]
        public void ToDto_CollectionWithUnknown_IncludesEmptyCode()
        {
            // Mapper не фильтрует Unknown — это задача домена (Song.Genres / Record.Genres).
            var genres = new[] { new Genre("rock"), Genre.Unknown };
            Assert.Equal(["rock", ""], genres.ToDto());
        }

        // ---------- ToGenre ----------

        [Fact]
        public void ToGenre_Null_ReturnsUnknown()
            => Assert.Equal(Genre.Unknown, ((string?)null).ToGenre());

        [Fact]
        public void ToGenre_Empty_ReturnsUnknown()
            => Assert.Equal(Genre.Unknown, "".ToGenre());

        [Theory]
        [InlineData(" ")]
        [InlineData("   ")]
        [InlineData("\t")]
        public void ToGenre_Whitespace_ReturnsUnknown(string input)
            => Assert.Equal(Genre.Unknown, input.ToGenre());

        [Theory]
        [InlineData("unknown")]
        [InlineData("UNKNOWN")]
        public void ToGenre_UnknownLiteral_ReturnsUnknown(string input)
            => Assert.Equal(Genre.Unknown, input.ToGenre());

        [Fact]
        public void ToGenre_Valid_NormalizesToLowercase()
            => Assert.Equal(new Genre("rock"), "ROCK".ToGenre());

        [Fact]
        public void ToGenre_Valid_TrimsWhitespace()
            => Assert.Equal(new Genre("rock"), "  rock  ".ToGenre());

        // ---------- ToGenreArray ----------

        [Fact]
        public void ToGenreArray_Null_ReturnsEmpty()
            => Assert.Empty(((IEnumerable<string?>?)null).ToGenreArray());

        [Fact]
        public void ToGenreArray_Empty_ReturnsEmpty()
            => Assert.Empty(Array.Empty<string?>().ToGenreArray());

        [Fact]
        public void ToGenreArray_Mixed_ReturnsAllNormalized()
        {
            var result = new[] { "rock", "POP", "Unknown", null, "jazz" }.ToGenreArray();

            Assert.Equal(
                new[] { new Genre("rock"), new Genre("pop"), Genre.Unknown, Genre.Unknown, new Genre("jazz") },
                result);
        }
    }
}