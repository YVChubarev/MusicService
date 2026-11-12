using MusicService.Domain;

namespace MusicService.DomainTests.LanguageCodeTests
{
    public class ConstructionTests
    {
        // ------------------------------------------------------------------
        // Валидные коды
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("ru")]
        [InlineData("en")]
        [InlineData("de")]
        [InlineData("fr")]
        [InlineData("zz")]
        public void Ctor_ValidTwoLetterCode_SetsCode(string code)
        {
            var lc = new LanguageCode(code);

            Assert.Equal(code, lc.Code);
        }

        // ------------------------------------------------------------------
        // Нормализация: Trim + ToLowerInvariant
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("RU", "ru")]
        [InlineData("En", "en")]
        [InlineData("dE", "de")]
        [InlineData(" ru ", "ru")]
        [InlineData("\tEN\n", "en")]
        public void Ctor_Normalizes_TrimAndLower(string input, string expected)
        {
            var lc = new LanguageCode(input);

            Assert.Equal(expected, lc.Code);
        }

        // ------------------------------------------------------------------
        // Невалидные: null / пусто / пробелы
        // ------------------------------------------------------------------

        [Fact]
        public void Ctor_Null_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new LanguageCode(null!));
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        [InlineData("\t")]
        [InlineData("\n")]
        public void Ctor_EmptyOrWhitespace_ThrowsArgumentException(string input)
        {
            Assert.Throws<ArgumentException>(() => new LanguageCode(input));
        }

        // ------------------------------------------------------------------
        // Невалидные: длина
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("r")]
        [InlineData("e")]
        [InlineData("rus")]
        [InlineData("engl")]
        [InlineData("r u")]      // после Trim длина 3
        public void Ctor_WrongLength_ThrowsArgumentException(string input)
        {
            Assert.Throws<ArgumentException>(() => new LanguageCode(input));
        }

        // ------------------------------------------------------------------
        // Невалидные: не латинские / не буквы
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("р")]
        [InlineData("ру")]       // кириллица
        [InlineData("рu")]       // смесь
        [InlineData("12")]
        [InlineData("1a")]
        [InlineData("a1")]
        [InlineData("a!")]
        [InlineData("!!")]
        [InlineData("a_")]
        [InlineData("a-")]
        public void Ctor_NotLatinLetters_ThrowsArgumentException(string input)
        {
            Assert.Throws<ArgumentException>(() => new LanguageCode(input));
        }
    }
}
