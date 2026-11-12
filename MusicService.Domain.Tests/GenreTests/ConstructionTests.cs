using MusicService.Domain;

namespace MusicService.DomainTests.GenreTests
{
    public class ConstructionTests
    {
        // ------------------------------------------------------------------
        // Валидные коды (нет ограничений на длину и алфавит)
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("rock")]
        [InlineData("pop")]
        [InlineData("r")]
        [InlineData("very-long-genre-name")]
        [InlineData("123")]
        [InlineData("a b c")] // пробелы внутри допустимы
        public void Ctor_ValidCode_SetsCode(string code)
        {
            var genre = new Genre(code);

            Assert.Equal(code, genre.Code);
        }

        // ------------------------------------------------------------------
        // Нормализация: Trim + ToLowerInvariant
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("ROCK", "rock")]
        [InlineData("Pop", "pop")]
        [InlineData(" rock ", "rock")]
        [InlineData("\tJAZZ\n", "jazz")]
        [InlineData("  MeTaL  ", "metal")]
        public void Ctor_Normalizes_TrimAndLower(string input, string expected)
        {
            var genre = new Genre(input);

            Assert.Equal(expected, genre.Code);
        }

        // ------------------------------------------------------------------
        // Невалидные: null / пусто / пробелы
        // ------------------------------------------------------------------

        [Fact]
        public void Ctor_Null_ThrowsArgumentException()
        {
            // В реализации используется ArgumentException, а не ArgumentNullException
            Assert.Throws<ArgumentException>(() => new Genre(null!));
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        [InlineData("\t")]
        [InlineData("\n")]
        public void Ctor_EmptyOrWhitespace_ThrowsArgumentException(string input)
        {
            Assert.Throws<ArgumentException>(() => new Genre(input));
        }
    }
}
