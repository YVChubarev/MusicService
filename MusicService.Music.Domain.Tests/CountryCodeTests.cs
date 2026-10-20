using MusicService.SharedKernel;

namespace MusicService.Music.Domain.Tests
{
    public class CountryCodeTests
    {
        [Theory]
        [InlineData("US")]
        [InlineData("RU")]
        public void Ctor_ValidCode_SetsCode(string code)
        {
            CountryCode countryCode = new(code);

            Assert.Equal(code, countryCode.Code);
        }

        [Theory]
        [InlineData("us", "US")]
        [InlineData(" RU", "RU")]
        public void Ctor_Normalizes_TrimAndUpper(string input, string expected)
        {
            CountryCode countryCode = new(input);

            Assert.Equal(expected, countryCode.Code);
        }

        [Theory]
        [InlineData("")]
        [InlineData("  ")]
        [InlineData("Russia")]
        public void Ctor_UncorrectCode_ThrowArgumentException(string input)
        {
            Assert.Throws<ArgumentException>(() =>
            {
                CountryCode _ = new(input);
            });
        }

        [Fact]
        public void Ctor_NullCode_ThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
            {
                CountryCode _ = new(null!);
            });
        }

        [Fact]
        public void Equals_SameCode_True()
        {
            CountryCode a = new("ru");
            CountryCode b = new("ru");

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentCode_False()
        {
            CountryCode a = new("ru");
            CountryCode b = new("us");

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_CaseInsensitive_True()
        {
            CountryCode a = new("ru");
            CountryCode b = new("RU");

            Assert.True(a.Equals(b));
            Assert.Equal(a.Code, b.Code);
        }

        [Fact]
        public void Equals_SameReference_True()
        {
            CountryCode a = new("ru");

            Assert.True(a.Equals(a));
        }

        [Fact]
        public void Equals_Null_False()
        {
            CountryCode a = new("ru");

            Assert.False(a.Equals(null));
        }

        [Fact]
        public void ObjectEquals_BoxedArtistType_True()
        {
            object boxed = new CountryCode("ru");
            CountryCode other = new("ru");

            Assert.True(Equals(other, boxed));
            Assert.True(Equals(boxed, other));
        }

        [Fact]
        public void ObjectEquals_Null_False()
        {
            CountryCode a = new("ru");

            Assert.False(Equals(a, null));
        }

        [Fact]
        public void ObjectEquals_OtherType_False()
        {
            CountryCode a = new("ru");

            Assert.False(Equals(a, a.Code));
            Assert.False(Equals(a, a.GetHashCode()));
        }

        [Theory]
        [InlineData("ru", "ru", true)]
        [InlineData("RU", "ru", true)]
        [InlineData("ru", "us", false)]
        public void OperatorEq_MatchesEquals(string left, string right, bool expected)
        {
            CountryCode a = new(left);
            CountryCode b = new(right);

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
            CountryCode b = new("ru");

            Assert.False(a == b);
            Assert.False(b == a);
            Assert.True(a != b);
            Assert.True(b != a);
        }

        [Fact]
        public void OperatorEq_SameReference_True()
        {
            CountryCode a = new("ru");

#pragma warning disable CS1718 // Выполнено сравнение с той же переменной
            Assert.True(a == a);
#pragma warning restore CS1718 // Выполнено сравнение с той же переменной
        }

        [Fact]
        public void GetHashCode_EqualObjects_SameHash()
        {
            CountryCode a = new("ru");
            CountryCode b = new("RU");

            Assert.True(a.Equals(b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentCodes_DifferentHash()
        {
            CountryCode a = new("ru");
            CountryCode b = new("us");

            Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_IsStable()
        {
            CountryCode a = new("ru");

            Assert.Equal(a.GetHashCode(), a.GetHashCode());
        }

        [Theory]
        [InlineData("RU")]
        public void ToString_ReturnsCode(string code)
        {
            CountryCode countryCode = new(code);

            Assert.Equal(code, countryCode.ToString());
        }

        [Theory]
        [InlineData("ru")]
        [InlineData(" RU ")]
        [InlineData("rU")]
        public void ToString_ReturnsNormalizedCode(string input)
        {
            CountryCode countryCode = new(input);

            Assert.Equal(countryCode.Code, countryCode.ToString());
            Assert.True(countryCode.ToString().All(c => char.IsUpper(c)));
        }

        [Fact]
        public void ToString_RoundTrip_ViaConstructor()
        {
            CountryCode original = new("ru");
            CountryCode reparsed = new(original.ToString());

            Assert.Equal(original, reparsed);
            Assert.Equal(original.Code, reparsed.Code);
        }
    }
}
