using MusicService.Domain;

namespace MusicService.DomainTests.ArtistTypeTests
{
    public class ConstructionTests
    {
        // ------------------------------------------------------------------
        // Валидные коды (нет ограничений на длину и алфавит)
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("solo")]
        [InlineData("band")]
        [InlineData("group")]
        [InlineData("a")]
        [InlineData("very-long-artist-type-name")]
        [InlineData("123")]
        [InlineData("a b c")]
        public void Ctor_ValidCode_SetsCode(string code)
        {
            var artistType = new ArtistType(code);

            Assert.Equal(code, artistType.Code);
        }

        // ------------------------------------------------------------------
        // Нормализация: Trim + ToLowerInvariant
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("SOLO", "solo")]
        [InlineData("Band", "band")]
        [InlineData(" group ", "group")]
        [InlineData("\tDUO\n", "duo")]
        [InlineData("  OrChEsTrA  ", "orchestra")]
        public void Ctor_Normalizes_TrimAndLower(string input, string expected)
        {
            var artistType = new ArtistType(input);

            Assert.Equal(expected, artistType.Code);
        }

        // ------------------------------------------------------------------
        // Невалидные: null / пусто / пробелы
        // ------------------------------------------------------------------

        [Fact]
        public void Ctor_Null_ThrowsArgumentException()
        {
            // В реализации выбрасывается ArgumentException
            var ex = Assert.Throws<ArgumentException>(() => new ArtistType(null!));
            Assert.Contains("ArtistType code cannot be empty", ex.Message);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        [InlineData("\t")]
        [InlineData("\n")]
        public void Ctor_EmptyOrWhitespace_ThrowsArgumentException(string input)
        {
            Assert.Throws<ArgumentException>(() => new ArtistType(input));
        }
    }
}
