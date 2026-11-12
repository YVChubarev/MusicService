using MusicService.Domain;

namespace MusicService.DomainTests.LanguageCodeTests
{
    public class EqualityTests
    {
        // ------------------------------------------------------------------
        // Equals(LanguageCode?)
        // ------------------------------------------------------------------

        [Fact]
        public void Equals_SameCode_True()
        {
            var a = new LanguageCode("ru");
            var b = new LanguageCode("ru");

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentCode_False()
        {
            var a = new LanguageCode("ru");
            var b = new LanguageCode("en");

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_CaseInsensitive_True()
        {
            // конструктор нормализует, но Equals тоже должен быть регистронезависимым
            var a = new LanguageCode("RU");
            var b = new LanguageCode("ru");

            Assert.True(a.Equals(b));
            Assert.Equal(a.Code, b.Code);
        }

        [Fact]
        public void Equals_SameReference_True()
        {
            var a = new LanguageCode("ru");

            Assert.True(a.Equals(a));
        }

        [Fact]
        public void Equals_Null_False()
        {
            var a = new LanguageCode("ru");

            Assert.False(a.Equals((LanguageCode?)null));
        }

        // ------------------------------------------------------------------
        // Equals(object?)
        // ------------------------------------------------------------------

        [Fact]
        public void ObjectEquals_BoxedLanguageCode_True()
        {
            object boxed = new LanguageCode("ru");
            var other = new LanguageCode("ru");

            Assert.True(other.Equals(boxed));
            Assert.True(boxed.Equals(other));
        }

        [Fact]
        public void ObjectEquals_Null_False()
        {
            Assert.False(new LanguageCode("ru").Equals((object?)null));
        }

        [Fact]
        public void ObjectEquals_OtherType_False()
        {
            Assert.False(new LanguageCode("ru").Equals("ru"));
            Assert.False(new LanguageCode("ru").Equals(42));
        }

        // ------------------------------------------------------------------
        // Операторы == / !=
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("ru", "ru", true)]
        [InlineData("ru", "RU", true)]
        [InlineData("ru", "en", false)]
        public void OperatorEq_MatchesEquals(string left, string right, bool expected)
        {
            var a = new LanguageCode(left);
            var b = new LanguageCode(right);

            Assert.Equal(expected, a == b);
            Assert.Equal(!expected, a != b);
        }

        [Fact]
        public void OperatorEq_NullVsNull_True()
        {
            LanguageCode? a = null;
            LanguageCode? b = null;

            Assert.True(a == b);
        }

        [Fact]
        public void OperatorEq_NullVsInstance_False()
        {
            LanguageCode? a = null;
            var b = new LanguageCode("ru");

            Assert.False(a == b);
            Assert.False(b == a);
            Assert.True(a != b);
            Assert.True(b != a);
        }

        [Fact]
        public void OperatorEq_SameReference_True()
        {
            var a = new LanguageCode("ru");

            Assert.True(a == a);
        }

        // ------------------------------------------------------------------
        // GetHashCode
        // ------------------------------------------------------------------

        [Fact]
        public void GetHashCode_EqualObjects_SameHash()
        {
            var a = new LanguageCode("ru");
            var b = new LanguageCode("RU");

            Assert.True(a.Equals(b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentCodes_DifferentHash()
        {
            // не контракт, но для "ru"/"en" StringComparer даёт разные хеши
            Assert.NotEqual(
                new LanguageCode("ru").GetHashCode(),
                new LanguageCode("en").GetHashCode());
        }

        [Fact]
        public void GetHashCode_IsStable()
        {
            var a = new LanguageCode("ru");

            Assert.Equal(a.GetHashCode(), a.GetHashCode());
        }
    }
}
