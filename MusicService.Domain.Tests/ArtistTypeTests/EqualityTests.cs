using MusicService.Domain;

namespace MusicService.DomainTests.ArtistTypeTests
{
    public class EqualityTests
    {
        // ------------------------------------------------------------------
        // Equals(ArtistType?)
        // ------------------------------------------------------------------

        [Fact]
        public void Equals_SameCode_True()
        {
            var a = new ArtistType("solo");
            var b = new ArtistType("solo");

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentCode_False()
        {
            var a = new ArtistType("solo");
            var b = new ArtistType("band");

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_CaseInsensitive_True()
        {
            var a = new ArtistType("SOLO");
            var b = new ArtistType("solo");

            Assert.True(a.Equals(b));
            Assert.Equal(a.Code, b.Code);
        }

        [Fact]
        public void Equals_SameReference_True()
        {
            var a = new ArtistType("solo");

            Assert.True(a.Equals(a));
        }

        [Fact]
        public void Equals_Null_False()
        {
            var a = new ArtistType("solo");

            Assert.False(a.Equals((ArtistType?)null));
        }

        // ------------------------------------------------------------------
        // Equals(object?)
        // ------------------------------------------------------------------

        [Fact]
        public void ObjectEquals_BoxedArtistType_True()
        {
            object boxed = new ArtistType("solo");
            var other = new ArtistType("solo");

            Assert.True(other.Equals(boxed));
            Assert.True(boxed.Equals(other));
        }

        [Fact]
        public void ObjectEquals_Null_False()
        {
            Assert.False(new ArtistType("solo").Equals((object?)null));
        }

        [Fact]
        public void ObjectEquals_OtherType_False()
        {
            Assert.False(new ArtistType("solo").Equals("solo"));
            Assert.False(new ArtistType("solo").Equals(42));
        }

        // ------------------------------------------------------------------
        // Операторы == / !=
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("solo", "solo", true)]
        [InlineData("SOLO", "solo", true)]
        [InlineData("solo", "band", false)]
        public void OperatorEq_MatchesEquals(string left, string right, bool expected)
        {
            var a = new ArtistType(left);
            var b = new ArtistType(right);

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
            var b = new ArtistType("solo");

            Assert.False(a == b);
            Assert.False(b == a);
            Assert.True(a != b);
            Assert.True(b != a);
        }

        [Fact]
        public void OperatorEq_SameReference_True()
        {
            var a = new ArtistType("solo");

            Assert.True(a == a);
        }

        // ------------------------------------------------------------------
        // GetHashCode
        // ------------------------------------------------------------------

        [Fact]
        public void GetHashCode_EqualObjects_SameHash()
        {
            var a = new ArtistType("solo");
            var b = new ArtistType("SOLO");

            Assert.True(a.Equals(b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentCodes_DifferentHash()
        {
            Assert.NotEqual(
                new ArtistType("solo").GetHashCode(),
                new ArtistType("band").GetHashCode());
        }

        [Fact]
        public void GetHashCode_IsStable()
        {
            var a = new ArtistType("solo");

            Assert.Equal(a.GetHashCode(), a.GetHashCode());
        }
    }
}
