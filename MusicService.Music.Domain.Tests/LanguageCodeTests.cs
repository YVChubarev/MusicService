using MusicService.SharedKernel;

namespace MusicService.Music.Domain.Tests
{
    public class LanguageCodeTests
    {
        [Theory]
        [InlineData("ru")]
        [InlineData("us")]
        public void Ctor_ValidCode_SetsCode(string code)
        {
            LanguageCode languageCode = new(code);

            Assert.Equal(code, languageCode.Code);
        }

        [Theory]
        [InlineData("us", "us")]
        [InlineData(" RU", "ru")]
        public void Ctor_Normalizes_TrimAndLower(string input, string expected)
        {
            LanguageCode languageCode = new(input);

            Assert.Equal(expected, languageCode.Code);
        }

        [Theory]
        [InlineData("")]
        [InlineData("  ")]
        [InlineData("Russia")]
        public void Ctor_UncorrectCode_ThrowArgumentException(string input)
        {
            Assert.Throws<ArgumentException>(() =>
            {
                LanguageCode _ = new(input);
            });
        }

        [Fact]
        public void Ctor_NullCode_ThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
            {
                LanguageCode _ = new(null!);
            });
        }

        [Fact]
        public void Equals_SameCode_True()
        {
            LanguageCode a = new("ru");
            LanguageCode b = new("ru");

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentCode_False()
        {
            LanguageCode a = new("ru");
            LanguageCode b = new("us");

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_CaseInsensitive_True()
        {
            LanguageCode a = new("ru");
            LanguageCode b = new("RU");

            Assert.True(a.Equals(b));
            Assert.Equal(a.Code, b.Code);
        }

        [Fact]
        public void Equals_SameReference_True()
        {
            LanguageCode a = new("ru");

            Assert.True(a.Equals(a));
        }

        [Fact]
        public void Equals_Null_False()
        {
            LanguageCode a = new("ru");

            Assert.False(a.Equals(null));
        }

        [Fact]
        public void ObjectEquals_BoxedArtistType_True()
        {
            LanguageCode languageCode = new("ru");
            object boxed = languageCode;

            Assert.True(Equals(languageCode, boxed));
            Assert.True(Equals(boxed, languageCode));
        }

        [Fact]
        public void ObjectEquals_Null_False()
        {
            LanguageCode a = new("ru");

            Assert.False(Equals(a, null));
        }

        [Fact]
        public void ObjectEquals_OtherType_False()
        {
            LanguageCode a = new("ru");

            Assert.False(Equals(a, a.Code));
            Assert.False(Equals(a, a.GetHashCode()));
        }

        [Theory]
        [InlineData("ru", "ru", true)]
        [InlineData("RU", "ru", true)]
        [InlineData("ru", "us", false)]
        public void OperatorEq_MatchesEquals(string left, string right, bool expected)
        {
            LanguageCode a = new(left);
            LanguageCode b = new(right);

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
            LanguageCode b = new("ru");

            Assert.False(a == b);
            Assert.False(b == a);
            Assert.True(a != b);
            Assert.True(b != a);
        }

        [Fact]
        public void OperatorEq_SameReference_True()
        {
            LanguageCode a = new("ru");

#pragma warning disable CS1718 // Выполнено сравнение с той же переменной
            Assert.True(a == a);
#pragma warning restore CS1718 // Выполнено сравнение с той же переменной
        }

        [Fact]
        public void GetHashCode_EqualObjects_SameHash()
        {
            LanguageCode a = new("ru");
            LanguageCode b = new("RU");

            Assert.True(a.Equals(b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentCodes_DifferentHash()
        {
            LanguageCode a = new("ru");
            LanguageCode b = new("us");

            Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_IsStable()
        {
            LanguageCode a = new ("ru");

            Assert.Equal(a.GetHashCode(), a.GetHashCode());
        }

        [Theory]
        [InlineData("ru")]
        public void ToString_ReturnsCode(string code)
        {
            LanguageCode languageCode = new(code);

            Assert.Equal(code, languageCode.ToString());
        }

        [Theory]
        [InlineData("ru")]
        [InlineData(" RU ")]
        [InlineData("rU")]
        public void ToString_ReturnsNormalizedCode(string input)
        {
            LanguageCode languageCode = new(input);

            Assert.Equal(languageCode.Code, languageCode.ToString());
            Assert.True(languageCode.ToString().All(c => char.IsLower(c)));
        }

        [Fact]
        public void ToString_RoundTrip_ViaConstructor()
        {
            LanguageCode original = new("ru");
            LanguageCode reparsed = new(original.ToString());

            Assert.Equal(original, reparsed);
            Assert.Equal(original.Code, reparsed.Code);
        }
    }
}
