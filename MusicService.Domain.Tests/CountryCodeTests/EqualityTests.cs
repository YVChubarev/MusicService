using MusicService.Domain;

namespace MusicService.DomainTests.CountryCodeTests
{
    public class EqualityTests
    {
        // ------------------------------------------------------------------
        // Equals(CountryCode?)
        // ------------------------------------------------------------------

        [Fact]
        public void Equals_SameCode_True()
        {
            var a = new CountryCode("GB");
            var b = new CountryCode("GB");

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentCode_False()
        {
            var a = new CountryCode("GB");
            var b = new CountryCode("US");

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_CaseInsensitive_True()
        {
            // конструктор нормализует в верхний регистр, но Equals тоже регистронезависим
            var a = new CountryCode("gb");
            var b = new CountryCode("GB");

            Assert.True(a.Equals(b));
            Assert.Equal(a.Code, b.Code);
        }

        [Fact]
        public void Equals_SameReference_True()
        {
            var a = new CountryCode("GB");

            Assert.True(a.Equals(a));
        }

        [Fact]
        public void Equals_Null_False()
        {
            var a = new CountryCode("GB");

            Assert.False(a.Equals((CountryCode?)null));
        }

        // ------------------------------------------------------------------
        // Equals(object?)
        // ------------------------------------------------------------------

        [Fact]
        public void ObjectEquals_BoxedCountryCode_True()
        {
            object boxed = new CountryCode("GB");
            var other = new CountryCode("GB");

            Assert.True(other.Equals(boxed));
            Assert.True(boxed.Equals(other));
        }

        [Fact]
        public void ObjectEquals_Null_False()
        {
            Assert.False(new CountryCode("GB").Equals((object?)null));
        }

        [Fact]
        public void ObjectEquals_OtherType_False()
        {
            Assert.False(new CountryCode("GB").Equals("GB"));
            Assert.False(new CountryCode("GB").Equals(42));
        }

        // ------------------------------------------------------------------
        // Операторы == / !=
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("GB", "GB", true)]
        [InlineData("gb", "GB", true)]
        [InlineData("GB", "US", false)]
        public void OperatorEq_MatchesEquals(string left, string right, bool expected)
        {
            var a = new CountryCode(left);
            var b = new CountryCode(right);

            Assert.Equal(expected, a == b);
            Assert.Equal(!expected, a != b);
        }

        [Fact]
        public void OperatorEq_NullVsNull_True()
        {
            CountryCode? a = null;
            CountryCode? b = null;

            Assert.True(a == b);
        }

        [Fact]
        public void OperatorEq_NullVsInstance_False()
        {
            CountryCode? a = null;
            var b = new CountryCode("GB");

            Assert.False(a == b);
            Assert.False(b == a);
            Assert.True(a != b);
            Assert.True(b != a);
        }

        [Fact]
        public void OperatorEq_SameReference_True()
        {
            var a = new CountryCode("GB");

            Assert.True(a == a);
        }

        // ------------------------------------------------------------------
        // GetHashCode
        // ------------------------------------------------------------------

        [Fact]
        public void GetHashCode_EqualObjects_SameHash()
        {
            var a = new CountryCode("GB");
            var b = new CountryCode("gb");

            Assert.True(a.Equals(b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentCodes_DifferentHash()
        {
            // не контракт, но для "GB"/"US" StringComparer даёт разные хеши
            Assert.NotEqual(
                new CountryCode("GB").GetHashCode(),
                new CountryCode("US").GetHashCode());
        }

        [Fact]
        public void GetHashCode_IsStable()
        {
            var a = new CountryCode("GB");

            Assert.Equal(a.GetHashCode(), a.GetHashCode());
        }
    }
}
