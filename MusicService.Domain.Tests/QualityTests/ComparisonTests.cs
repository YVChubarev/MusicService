using MusicService.Domain;

namespace MusicService.DomainTests.QualityTests
{
    public class ComparisonTests
    {
        // ------------------------------------------------------------------
        // CompareTo (сортировка по Order, затем по Code)
        // ------------------------------------------------------------------

        [Fact]
        public void CompareTo_SameReference_Zero()
        {
            var a = new Quality("high", 10);
            Assert.Equal(0, a.CompareTo(a));
        }

        [Fact]
        public void CompareTo_Null_ReturnsPositive()
        {
            var a = new Quality("high", 10);
            Assert.True(a.CompareTo(null) > 0);
        }

        [Fact]
        public void CompareTo_DifferentOrder_ComparesByOrder()
        {
            var low = new Quality("low", 1);
            var high = new Quality("high", 10);

            Assert.True(low.CompareTo(high) < 0);
            Assert.True(high.CompareTo(low) > 0);
        }

        [Fact]
        public void CompareTo_SameOrder_ComparesByCode()
        {
            var a = new Quality("aaa", 10);
            var b = new Quality("bbb", 10);

            Assert.True(a.CompareTo(b) < 0);
            Assert.True(b.CompareTo(a) > 0);
        }

        [Fact]
        public void CompareTo_SameOrderAndCode_Zero()
        {
            var a = new Quality("high", 10);
            var b = new Quality("HIGH", 10);

            Assert.Equal(0, a.CompareTo(b));
        }

        // ------------------------------------------------------------------
        // Операторы <, >, <=, >=
        // ------------------------------------------------------------------

        [Fact]
        public void Operators_LessAndGreater()
        {
            var low = new Quality("low", 1);
            var high = new Quality("high", 10);

            Assert.True(low < high);
            Assert.True(high > low);
            Assert.False(high < low);
            Assert.False(low > high);
        }

        [Fact]
        public void Operators_LessOrEqualAndGreaterOrEqual()
        {
            var a = new Quality("a", 10);
            var b = new Quality("a", 10);

            Assert.True(a <= b);
            Assert.True(a >= b);
            Assert.False(a < b);
            Assert.False(a > b);
        }

        [Fact]
        public void Operators_WithNull()
        {
            var a = new Quality("high", 10);
            Quality? n = null;

            // По коду: left is null ? right is not null : ...
            Assert.True(n < a);
            Assert.False(a < n);
            Assert.True(a > n);
            Assert.False(n > a);

            // <= и >=
            Assert.True(n <= n); // null <= null
            Assert.True(n <= a);
            Assert.False(a <= n);
            Assert.True(a >= n);
            Assert.True(n >= n);
        }
    }
}
