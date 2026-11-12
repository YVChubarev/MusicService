using MusicService.Domain;

namespace MusicService.DomainTests.RecordTypeTests
{
    public class InvariantTests
    {
        // ------------------------------------------------------------------
        // Инвариант: Code всегда в нижнем регистре и не пуст
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("studio")]
        [InlineData("STUDIO")]
        [InlineData(" Studio ")]
        [InlineData("123")]
        public void AnyValidInput_CodeIsLowerAndNotEmpty(string input)
        {
            var recordType = new RecordType(input);

            Assert.False(string.IsNullOrWhiteSpace(recordType.Code));
            Assert.True(recordType.Code.All(c => !char.IsUpper(c)));
        }

        // ------------------------------------------------------------------
        // Инвариант: ToString() == Code
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("studio")]
        [InlineData("STUDIO")]
        [InlineData(" Studio ")]
        public void ToString_EqualsCode(string input)
        {
            var recordType = new RecordType(input);

            Assert.Equal(recordType.Code, recordType.ToString());
        }

        // ------------------------------------------------------------------
        // Инвариант: конструктор идемпотентен на нормализованном значении
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("studio")]
        [InlineData("STUDIO")]
        [InlineData(" Studio ")]
        public void Ctor_IsIdempotent_OnNormalizedValue(string input)
        {
            var once = new RecordType(input);
            var twice = new RecordType(once.Code);

            Assert.Equal(once, twice);
            Assert.Equal(once.Code, twice.Code);
            Assert.Equal(once.GetHashCode(), twice.GetHashCode());
        }

        // ------------------------------------------------------------------
        // Инвариант: равные коды → равные хеши
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("studio", "STUDIO")]
        [InlineData("live", " Live ")]
        [InlineData("compilation", "COMPILATION")]
        public void EqualCodes_HaveEqualHashes(string a, string b)
        {
            var x = new RecordType(a);
            var y = new RecordType(b);

            Assert.Equal(x, y);
            Assert.Equal(x.GetHashCode(), y.GetHashCode());
        }

        // ------------------------------------------------------------------
        // Инвариант: любой невалидный ввод → исключение
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        public void AnyInvalidInput_Throws(string input)
        {
            Assert.ThrowsAny<ArgumentException>(() => new RecordType(input));
        }
    }
}
