using MusicService.Domain;

namespace MusicService.DomainTests.GenreTests
{
    public class EqualityTests
    {
        // ------------------------------------------------------------------
        // Equals(Genre?)
        // ------------------------------------------------------------------

        [Fact]
        public void Equals_SameCode_True()
        {
            var a = new Genre("rock");
            var b = new Genre("rock");

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentCode_False()
        {
            var a = new Genre("rock");
            var b = new Genre("pop");

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_CaseInsensitive_True()
        {
            var a = new Genre("ROCK");
            var b = new Genre("rock");

            Assert.True(a.Equals(b));
            Assert.Equal(a.Code, b.Code);
        }

        [Fact]
        public void Equals_SameReference_True()
        {
            var a = new Genre("rock");

            Assert.True(a.Equals(a));
        }

        [Fact]
        public void Equals_Null_False()
        {
            var a = new Genre("rock");

            Assert.False(a.Equals((Genre?)null));
        }

        // ------------------------------------------------------------------
        // Equals(object?)
        // ------------------------------------------------------------------

        [Fact]
        public void ObjectEquals_BoxedGenre_True()
        {
            object boxed = new Genre("rock");
            var other = new Genre("rock");

            Assert.True(other.Equals(boxed));
            Assert.True(boxed.Equals(other));
        }

        [Fact]
        public void ObjectEquals_Null_False()
        {
            Assert.False(new Genre("rock").Equals((object?)null));
        }

        [Fact]
        public void ObjectEquals_OtherType_False()
        {
            Assert.False(new Genre("rock").Equals("rock"));
            Assert.False(new Genre("rock").Equals(42));
        }

        // ------------------------------------------------------------------
        // Операторы == / !=
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("rock", "rock", true)]
        [InlineData("ROCK", "rock", true)]
        [InlineData("rock", "pop", false)]
        public void OperatorEq_MatchesEquals(string left, string right, bool expected)
        {
            var a = new Genre(left);
            var b = new Genre(right);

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
            var b = new Genre("rock");

            Assert.False(a == b);
            Assert.False(b == a);
            Assert.True(a != b);
            Assert.True(b != a);
        }

        [Fact]
        public void OperatorEq_SameReference_True()
        {
            var a = new Genre("rock");

            Assert.True(a == a);
        }

        // ------------------------------------------------------------------
        // GetHashCode
        // ------------------------------------------------------------------

        [Fact]
        public void GetHashCode_EqualObjects_SameHash()
        {
            var a = new Genre("rock");
            var b = new Genre("ROCK");

            Assert.True(a.Equals(b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentCodes_DifferentHash()
        {
            // не контракт, но для "rock"/"pop" StringComparer даёт разные хеши
            Assert.NotEqual(
                new Genre("rock").GetHashCode(),
                new Genre("pop").GetHashCode());
        }

        [Fact]
        public void GetHashCode_IsStable()
        {
            var a = new Genre("rock");

            Assert.Equal(a.GetHashCode(), a.GetHashCode());
        }
    }
}
