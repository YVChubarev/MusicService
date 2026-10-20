namespace MusicService.Music.Domain.Tests
{
    public class ArtistTypeTests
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
            ArtistType artistType = new(code);

            Assert.Equal(code, artistType.Code);
        }

        [Theory]
        [InlineData("SOLO", "solo")]
        [InlineData("Band", "band")]
        [InlineData(" group ", "group")]
        [InlineData("\tDUO\n", "duo")]
        [InlineData("  OrChEsTrA  ", "orchestra")]
        public void Ctor_Normalizes_TrimAndLower(string input, string expected)
        {
            ArtistType artistType = new(input);

            Assert.Equal(expected, artistType.Code);
        }

        [Fact]
        public void Ctor_Null_Unknown()
        {
            ArtistType artistType = new(null);

            Assert.Equal(ArtistType.Unknown, artistType);
        }

        [Fact]
        public void Equals_SameCode_True()
        {
            ArtistType a = new("solo");
            ArtistType b = new("solo");

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentCode_False()
        {
            ArtistType a = new("solo");
            ArtistType b = new("band");

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_CaseInsensitive_True()
        {
            ArtistType a = new("SOLO");
            ArtistType b = new("solo");

            Assert.True(a.Equals(b));
            Assert.Equal(a.Code, b.Code);
        }

        [Fact]
        public void Equals_SameReference_True()
        {
            ArtistType a = new("solo");

            Assert.True(a.Equals(a));
        }

        [Fact]
        public void ObjectEquals_BoxedArtistType_True()
        {
            object boxed = new ArtistType("solo");
            ArtistType other = new("solo");

            Assert.True(Equals(other, boxed));
            Assert.True(Equals(boxed, other));
        }

        [Fact]
        public void ObjectEquals_Null_False()
        {
            Assert.False(Equals(new ArtistType("solo"), null));
        }

        [Fact]
        public void ObjectEquals_OtherType_False()
        {
            ArtistType a = new("solo");

            Assert.False(Equals(a, a.Code));
        }

        [Theory]
        [InlineData("solo", "solo", true)]
        [InlineData("SOLO", "solo", true)]
        [InlineData("solo", "band", false)]
        public void OperatorEq_MatchesEquals(string left, string right, bool expected)
        {
            ArtistType a = new(left);
            ArtistType b = new(right);

            Assert.Equal(expected, a == b);
            Assert.Equal(!expected, a != b);
        }

        [Fact]
        public void OperatorEq_NullVsNull_True()
        {
            ArtistType? a = null;
            ArtistType? b = null;

            Assert.True(a == b);
        }

        [Fact]
        public void OperatorEq_NullVsInstance_False()
        {
            ArtistType? a = null;
            ArtistType b = new("solo");

            Assert.False(a == b);
            Assert.False(b == a);
            Assert.True(a != b);
            Assert.True(b != a);
        }

        [Fact]
        public void OperatorEq_SameReference_True()
        {
            ArtistType a = new("solo");

#pragma warning disable CS1718 // Выполнено сравнение с той же переменной
            Assert.True(a == a);
#pragma warning restore CS1718 // Выполнено сравнение с той же переменной
        }

        [Fact]
        public void GetHashCode_EqualObjects_SameHash()
        {
            ArtistType a = new("solo");
            ArtistType b = new("SOLO");

            Assert.True(a.Equals(b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentCodes_DifferentHash()
        {
            ArtistType a = new("solo");
            ArtistType b = new("band");

            Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_IsStable()
        {
            ArtistType a = new("solo");

            Assert.Equal(a.GetHashCode(), a.GetHashCode());
        }

        [Theory]
        [InlineData("solo")]
        [InlineData("band")]
        [InlineData("group")]
        public void ToString_ReturnsCode(string code)
        {
            Assert.Equal(code, new ArtistType(code).ToString());
        }

        [Theory]
        [InlineData("SOLO")]
        [InlineData(" Solo ")]
        [InlineData("bAnD")]
        public void ToString_ReturnsNormalizedCode(string input)
        {
            ArtistType artistType = new(input);

            Assert.Equal(artistType.Code, artistType.ToString());
            Assert.True(artistType.ToString().All(c => !char.IsUpper(c)));
        }

        [Fact]
        public void ToString_RoundTrip_ViaConstructor()
        {
            ArtistType original = new("solo");
            ArtistType reparsed = new(original.ToString());

            Assert.Equal(original, reparsed);
            Assert.Equal(original.Code, reparsed.Code);
        }
    }
}
