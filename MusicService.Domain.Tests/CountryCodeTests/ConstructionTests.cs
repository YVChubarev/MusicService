using MusicService.Domain;

namespace MusicService.DomainTests.CountryCodeTests
{
    public class ConstructionTests
    {
        // ------------------------------------------------------------------
        // Валидные коды
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("GB")]
        [InlineData("US")]
        [InlineData("RU")]
        [InlineData("DE")]
        [InlineData("ZZ")]
        public void Ctor_ValidTwoLetterCode_SetsCode(string code)
        {
            var cc = new CountryCode(code);

            Assert.Equal(code, cc.Code);
        }

        // ------------------------------------------------------------------
        // Нормализация: Trim + ToUpperInvariant
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("gb", "GB")]
        [InlineData("Us", "US")]
        [InlineData("dE", "DE")]
        [InlineData(" us ", "US")]
        [InlineData("\tgb\n", "GB")]
        public void Ctor_Normalizes_TrimAndUpper(string input, string expected)
        {
            var cc = new CountryCode(input);

            Assert.Equal(expected, cc.Code);
        }

        // ------------------------------------------------------------------
        // Невалидные: null / пусто / пробелы
        // ------------------------------------------------------------------

        [Fact]
        public void Ctor_Null_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new CountryCode(null!));
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        [InlineData("\t")]
        [InlineData("\n")]
        public void Ctor_EmptyOrWhitespace_ThrowsArgumentException(string input)
        {
            Assert.Throws<ArgumentException>(() => new CountryCode(input));
        }

        // ------------------------------------------------------------------
        // Невалидные: длина
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("G")]
        [InlineData("U")]
        [InlineData("GBR")]
        [InlineData("USA")]
        [InlineData("U S")]      // после Trim длина 3
        public void Ctor_WrongLength_ThrowsArgumentException(string input)
        {
            Assert.Throws<ArgumentException>(() => new CountryCode(input));
        }

        // ------------------------------------------------------------------
        // Невалидные: не латинские / не буквы
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("Р")]        // кириллица
        [InlineData("РУ")]       // кириллица
        [InlineData("РU")]       // смесь
        [InlineData("12")]
        [InlineData("1A")]
        [InlineData("A1")]
        [InlineData("A!")]
        [InlineData("!!")]
        [InlineData("A_")]
        [InlineData("A-")]
        public void Ctor_NotLatinLetters_ThrowsArgumentException(string input)
        {
            Assert.Throws<ArgumentException>(() => new CountryCode(input));
        }
    }
}
