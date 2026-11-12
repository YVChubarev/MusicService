using MusicService.Domain;

namespace MusicService.DomainTests.TrackTests
{
    public class EqualityTests
    {
        private static Quality CreateQuality(string name = "high") => new Quality(name, 1);

        // ------------------------------------------------------------------
        // Equals(Track?)
        // ------------------------------------------------------------------

        [Fact]
        public void Equals_SameUrlAndQuality_True()
        {
            var q = CreateQuality();
            var a = new Track("url", q);
            var b = new Track("url", q);

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_SameUrlDifferentQualityInstances_True()
        {
            var a = new Track("url", new Quality("high", 1));
            var b = new Track("url", new Quality("high", 2)); // другой инстанс

            // Если Quality не переопределяет Equals, они не равны.
            // Если переопределяет (как мы делали для LanguageCode) — равны.
            // Проверяем фактическое поведение:
            Assert.True(a.Equals(b));
        }

        [Fact]
        public void Equals_DifferentUrl_False()
        {
            var q = CreateQuality();
            var a = new Track("url1", q);
            var b = new Track("url2", q);

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_UrlCaseSensitive_False()
        {
            var q = CreateQuality();
            var a = new Track("URL", q);
            var b = new Track("url", q);

            Assert.False(a.Equals(b));
        }

        [Fact]
        public void Equals_SameReference_True()
        {
            var a = new Track("url", CreateQuality());

            Assert.True(a.Equals(a));
        }

        [Fact]
        public void Equals_Null_False()
        {
            var a = new Track("url", CreateQuality());

            Assert.False(a.Equals((Track?)null));
        }

        // ------------------------------------------------------------------
        // Equals(object?)
        // ------------------------------------------------------------------

        [Fact]
        public void ObjectEquals_BoxedTrack_True()
        {
            var q = CreateQuality();
            object boxed = new Track("url", q);
            var other = new Track("url", q);

            Assert.True(other.Equals(boxed));
            Assert.True(boxed.Equals(other));
        }

        [Fact]
        public void ObjectEquals_Null_False()
        {
            Assert.False(new Track("url", CreateQuality()).Equals((object?)null));
        }

        [Fact]
        public void ObjectEquals_OtherType_False()
        {
            Assert.False(new Track("url", CreateQuality()).Equals("url"));
            Assert.False(new Track("url", CreateQuality()).Equals(42));
        }

        // ------------------------------------------------------------------
        // Операторы == / !=
        // ------------------------------------------------------------------

        [Fact]
        public void OperatorEq_MatchesEquals()
        {
            var q = CreateQuality();
            var a = new Track("url", q);
            var b = new Track("url", q);
            var c = new Track("url2", q);

            Assert.True(a == b);
            Assert.False(a != b);
            Assert.False(a == c);
            Assert.True(a != c);
        }

        [Fact]
        public void OperatorEq_NullVsNull_True()
        {
            Track? a = null;
            Track? b = null;

            Assert.True(a == b);
        }

        [Fact]
        public void OperatorEq_NullVsInstance_False()
        {
            Track? a = null;
            var b = new Track("url", CreateQuality());

            Assert.False(a == b);
            Assert.False(b == a);
            Assert.True(a != b);
            Assert.True(b != a);
        }

        // ------------------------------------------------------------------
        // GetHashCode
        // ------------------------------------------------------------------

        [Fact]
        public void GetHashCode_EqualObjects_SameHash()
        {
            var q = CreateQuality();
            var a = new Track("url", q);
            var b = new Track("url", q);

            Assert.True(a.Equals(b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_UrlCaseSensitive_DifferentHash()
        {
            var q = CreateQuality();
            Assert.NotEqual(
                new Track("URL", q).GetHashCode(),
                new Track("url", q).GetHashCode());
        }
    }
}
