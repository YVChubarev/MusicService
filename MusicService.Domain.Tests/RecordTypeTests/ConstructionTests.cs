using MusicService.Domain;

namespace MusicService.DomainTests.RecordTypeTests
{
    public class ConstructionTests
    {
        // ------------------------------------------------------------------
        // Валидные коды (нет ограничений на длину и алфавит)
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("studio")]
        [InlineData("live")]
        [InlineData("compilation")]
        [InlineData("a")]
        [InlineData("very-long-record-type-name")]
        [InlineData("123")]
        [InlineData("a b c")]
        public void Ctor_ValidCode_SetsCode(string code)
        {
            var recordType = new RecordType(code);

            Assert.Equal(code, recordType.Code);
        }

        // ------------------------------------------------------------------
        // Нормализация: Trim + ToLowerInvariant
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("STUDIO", "studio")]
        [InlineData("Live", "live")]
        [InlineData(" compilation ", "compilation")]
        [InlineData("\tDEMO\n", "demo")]
        [InlineData("  B-Side  ", "b-side")]
        public void Ctor_Normalizes_TrimAndLower(string input, string expected)
        {
            var recordType = new RecordType(input);

            Assert.Equal(expected, recordType.Code);
        }

        // ------------------------------------------------------------------
        // Невалидные: null / пусто / пробелы
        // ------------------------------------------------------------------

        [Fact]
        public void Ctor_Null_ThrowsArgumentException()
        {
            // В реализации выбрасывается ArgumentException
            var ex = Assert.Throws<ArgumentException>(() => new RecordType(null!));
            Assert.Contains("RecordType code cannot be empty", ex.Message);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        [InlineData("\t")]
        [InlineData("\n")]
        public void Ctor_EmptyOrWhitespace_ThrowsArgumentException(string input)
        {
            Assert.Throws<ArgumentException>(() => new RecordType(input));
        }
    }
}
