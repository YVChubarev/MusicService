namespace MusicService.Music.Domain.Tests
{
    public class GenreTests
    {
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
            Genre genre = new(code);

            Assert.Equal(code, genre.Code);
        }

        [Theory]
        [InlineData("SOLO", "solo")]
        [InlineData("Band", "band")]
        [InlineData(" group ", "group")]
        [InlineData("\tDUO\n", "duo")]
        [InlineData("  OrChEsTrA  ", "orchestra")]
        public void Ctor_Normalizes_TrimAndLower(string input, string expected)
        {
            Genre genre = new(input);

            Assert.Equal(expected, genre.Code);
        }

        [Fact]
        public void Ctor_Null_Unknown()
        {
            Genre genre = new(null);

            Assert.Equal(Genre.Unknown, genre);
        }

        [Fact]
        public void Equals_SameCode_True()
        {
            Genre a = new("solo");
            Genre b = new("solo");

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentCode_False()
        {
            Genre a = new("solo");
            Genre b = new("band");

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_CaseInsensitive_True()
        {
            Genre a = new("SOLO");
            Genre b = new("solo");

            Assert.True(a.Equals(b));
            Assert.Equal(a.Code, b.Code);
        }

        [Fact]
        public void Equals_SameReference_True()
        {
            Genre a = new("solo");

            Assert.True(a.Equals(a));
        }

        [Fact]
        public void ObjectEquals_BoxedGenre_True()
        {
            Genre genre = new("solo");
            object boxed = genre;

            Assert.True(Equals(genre, boxed));
            Assert.True(Equals(boxed, genre));
        }

        [Fact]
        public void ObjectEquals_Null_False()
        {
            Genre a = new("solo");

            Assert.False(Equals(a, null));
        }

        [Fact]
        public void ObjectEquals_OtherType_False()
        {
            Genre a = new("solo");

            Assert.False(Equals(a, a.Code));
            Assert.False(Equals(a, a.GetHashCode()));
        }

        [Theory]
        [InlineData("solo", "solo", true)]
        [InlineData("SOLO", "solo", true)]
        [InlineData("solo", "band", false)]
        public void OperatorEq_MatchesEquals(string left, string right, bool expected)
        {
            Genre a = new(left);
            Genre b = new(right);

            Assert.Equal(expected, a == b);
            Assert.Equal(!expected, a != b);
        }

        [Fact]
        public void OperatorEq_NullVsNull_True()
        {
            Genre? a = null;
            Genre? b = null;

            Assert.True(a == b);
        }

        [Fact]
        public void OperatorEq_NullVsInstance_False()
        {
            Genre? a = null;
            Genre b = new("solo");

            Assert.False(a == b);
            Assert.False(b == a);
            Assert.True(a != b);
            Assert.True(b != a);
        }

        [Fact]
        public void OperatorEq_SameReference_True()
        {
            Genre a = new("solo");

#pragma warning disable CS1718 // Выполнено сравнение с той же переменной
            Assert.True(a == a);
#pragma warning restore CS1718 // Выполнено сравнение с той же переменной
        }

        [Fact]
        public void GetHashCode_EqualObjects_SameHash()
        {
            Genre a = new("solo");
            Genre b = new("SOLO");

            Assert.True(a.Equals(b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentCodes_DifferentHash()
        {
            Genre a = new("solo");
            Genre b = new("band");

            Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_IsStable()
        {
            Genre a = new("solo");

            Assert.Equal(a.GetHashCode(), a.GetHashCode());
        }

        [Theory]
        [InlineData("solo")]
        [InlineData("band")]
        [InlineData("group")]
        public void ToString_ReturnsCode(string code)
        {
            Genre genre = new(code);

            Assert.Equal(code, genre.ToString());
        }

        [Theory]
        [InlineData("SOLO")]
        [InlineData(" Solo ")]
        [InlineData("bAnD")]
        public void ToString_ReturnsNormalizedCode(string input)
        {
            Genre genre = new(input);

            Assert.Equal(genre.Code, genre.ToString());
            Assert.True(genre.ToString().All(c => !char.IsUpper(c)));
        }

        [Fact]
        public void ToString_RoundTrip_ViaConstructor()
        {
            Genre original = new("solo");
            Genre reparsed = new(original.ToString());

            Assert.Equal(original, reparsed);
            Assert.Equal(original.Code, reparsed.Code);
        }
    }
}
