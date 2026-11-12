using MusicService.Domain;

namespace MusicService.DomainTests.RecordTypeTests
{
    public class EqualityTests
    {
        // ------------------------------------------------------------------
        // Equals(RecordType?)
        // ------------------------------------------------------------------

        [Fact]
        public void Equals_SameCode_True()
        {
            var a = new RecordType("studio");
            var b = new RecordType("studio");

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentCode_False()
        {
            var a = new RecordType("studio");
            var b = new RecordType("live");

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_CaseInsensitive_True()
        {
            var a = new RecordType("STUDIO");
            var b = new RecordType("studio");

            Assert.True(a.Equals(b));
            Assert.Equal(a.Code, b.Code);
        }

        [Fact]
        public void Equals_SameReference_True()
        {
            var a = new RecordType("studio");

            Assert.True(a.Equals(a));
        }

        [Fact]
        public void Equals_Null_False()
        {
            var a = new RecordType("studio");

            Assert.False(a.Equals((RecordType?)null));
        }

        // ------------------------------------------------------------------
        // Equals(object?)
        // ------------------------------------------------------------------

        [Fact]
        public void ObjectEquals_BoxedRecordType_True()
        {
            object boxed = new RecordType("studio");
            var other = new RecordType("studio");

            Assert.True(other.Equals(boxed));
            Assert.True(boxed.Equals(other));
        }

        [Fact]
        public void ObjectEquals_Null_False()
        {
            Assert.False(new RecordType("studio").Equals((object?)null));
        }

        [Fact]
        public void ObjectEquals_OtherType_False()
        {
            Assert.False(new RecordType("studio").Equals("studio"));
            Assert.False(new RecordType("studio").Equals(42));
        }

        // ------------------------------------------------------------------
        // Операторы == / !=
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("studio", "studio", true)]
        [InlineData("STUDIO", "studio", true)]
        [InlineData("studio", "live", false)]
        public void OperatorEq_MatchesEquals(string left, string right, bool expected)
        {
            var a = new RecordType(left);
            var b = new RecordType(right);

            Assert.Equal(expected, a == b);
            Assert.Equal(!expected, a != b);
        }

        [Fact]
        public void OperatorEq_NullVsNull_True()
        {
            RecordType? a = null;
            RecordType? b = null;

            Assert.True(a == b);
        }

        [Fact]
        public void OperatorEq_NullVsInstance_False()
        {
            RecordType? a = null;
            var b = new RecordType("studio");

            Assert.False(a == b);
            Assert.False(b == a);
            Assert.True(a != b);
            Assert.True(b != a);
        }

        [Fact]
        public void OperatorEq_SameReference_True()
        {
            var a = new RecordType("studio");

            Assert.True(a == a);
        }

        // ------------------------------------------------------------------
        // GetHashCode
        // ------------------------------------------------------------------

        [Fact]
        public void GetHashCode_EqualObjects_SameHash()
        {
            var a = new RecordType("studio");
            var b = new RecordType("STUDIO");

            Assert.True(a.Equals(b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentCodes_DifferentHash()
        {
            Assert.NotEqual(
                new RecordType("studio").GetHashCode(),
                new RecordType("live").GetHashCode());
        }

        [Fact]
        public void GetHashCode_IsStable()
        {
            var a = new RecordType("studio");

            Assert.Equal(a.GetHashCode(), a.GetHashCode());
        }
    }
}
