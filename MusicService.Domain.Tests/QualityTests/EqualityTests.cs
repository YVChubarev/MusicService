using MusicService.Domain;

namespace MusicService.DomainTests.QualityTests
{
    public class EqualityTests
    {
        // ------------------------------------------------------------------
        // Equals(Quality?)
        // ------------------------------------------------------------------

        [Fact]
        public void Equals_SameCode_True()
        {
            var a = new Quality("high", 10);
            var b = new Quality("high", 10);

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentCode_False()
        {
            var a = new Quality("high", 10);
            var b = new Quality("low", 10);

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_CaseInsensitive_True()
        {
            var a = new Quality("HIGH", 10);
            var b = new Quality("high", 10);

            Assert.True(a.Equals(b));
        }

        [Fact]
        public void Equals_DifferentOrderButSameCode_True()
        {
            // Order игнорируется в Equals!
            var a = new Quality("high", 10);
            var b = new Quality("high", 99);

            Assert.True(a.Equals(b));
        }

        [Fact]
        public void Equals_Null_False()
        {
            var a = new Quality("high", 10);
            Assert.False(a.Equals((Quality?)null));
        }

        // ------------------------------------------------------------------
        // Операторы == / !=
        // ------------------------------------------------------------------

        [Fact]
        public void OperatorEq_MatchesEquals()
        {
            var a = new Quality("high", 10);
            var b = new Quality("high", 99);
            var c = new Quality("low", 10);

            Assert.True(a == b); // код одинаковый
            Assert.False(a == c);
            Assert.True(a != c);
        }

        [Fact]
        public void OperatorEq_NullVsNull_True()
        {
            Quality? a = null;
            Quality? b = null;
            Assert.True(a == b);
        }

        [Fact]
        public void OperatorEq_NullVsInstance_False()
        {
            Quality? a = null;
            var b = new Quality("high", 10);

            Assert.False(a == b);
            Assert.True(a != b);
        }

        // ------------------------------------------------------------------
        // GetHashCode
        // ------------------------------------------------------------------

        [Fact]
        public void GetHashCode_EqualObjects_SameHash()
        {
            var a = new Quality("high", 10);
            var b = new Quality("HIGH", 99);

            Assert.True(a.Equals(b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }
    }
}
