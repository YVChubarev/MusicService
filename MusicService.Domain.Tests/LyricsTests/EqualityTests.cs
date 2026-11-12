using MusicService.Domain;

namespace MusicService.DomainTests.LyricsTests
{
    public class EqualityTests
    {
        // ------------------------------------------------------------------
        // Equals(Lyrics?)
        // ------------------------------------------------------------------

        [Fact]
        public void Equals_SameTypeAndUrl_True()
        {
            var a = new Lyrics(LyricsType.PlainText, "https://example.com/lyrics.txt");
            var b = new Lyrics(LyricsType.PlainText, "https://example.com/lyrics.txt");

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentType_False()
        {
            var a = new Lyrics(LyricsType.PlainText, "https://example.com/lyrics.txt");
            var b = new Lyrics(LyricsType.LineSynced, "https://example.com/lyrics.txt");

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentUrl_False()
        {
            var a = new Lyrics(LyricsType.PlainText, "https://example.com/lyrics1.txt");
            var b = new Lyrics(LyricsType.PlainText, "https://example.com/lyrics2.txt");

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_UrlCaseSensitive_False()
        {
            // В Lyrics используется StringComparison.Ordinal — регистр ВАЖЕН
            var a = new Lyrics(LyricsType.PlainText, "https://example.com/LYRICS.txt");
            var b = new Lyrics(LyricsType.PlainText, "https://example.com/lyrics.txt");

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_SameReference_True()
        {
            var a = new Lyrics(LyricsType.PlainText, "https://example.com/lyrics.txt");

            Assert.True(a.Equals(a));
        }

        [Fact]
        public void Equals_Null_False()
        {
            var a = new Lyrics(LyricsType.PlainText, "https://example.com/lyrics.txt");

            Assert.False(a.Equals((Lyrics?)null));
        }

        // ------------------------------------------------------------------
        // Equals(object?)
        // ------------------------------------------------------------------

        [Fact]
        public void ObjectEquals_BoxedLyrics_True()
        {
            object boxed = new Lyrics(LyricsType.PlainText, "https://example.com/lyrics.txt");
            var other = new Lyrics(LyricsType.PlainText, "https://example.com/lyrics.txt");

            Assert.True(other.Equals(boxed));
            Assert.True(boxed.Equals(other));
        }

        [Fact]
        public void ObjectEquals_Null_False()
        {
            Assert.False(new Lyrics(LyricsType.PlainText, "url").Equals((object?)null));
        }

        [Fact]
        public void ObjectEquals_OtherType_False()
        {
            Assert.False(new Lyrics(LyricsType.PlainText, "url").Equals("url"));
            Assert.False(new Lyrics(LyricsType.PlainText, "url").Equals(42));
        }

        // ------------------------------------------------------------------
        // Операторы == / !=
        // ------------------------------------------------------------------

        [Theory]
        [InlineData(LyricsType.PlainText, "url1", LyricsType.PlainText, "url1", true)]
        [InlineData(LyricsType.PlainText, "url1", LyricsType.LineSynced, "url1", false)]
        [InlineData(LyricsType.PlainText, "url1", LyricsType.PlainText, "url2", false)]
        public void OperatorEq_MatchesEquals(
            LyricsType type1, string url1,
            LyricsType type2, string url2,
            bool expected)
        {
            var a = new Lyrics(type1, url1);
            var b = new Lyrics(type2, url2);

            Assert.Equal(expected, a == b);
            Assert.Equal(!expected, a != b);
        }

        [Fact]
        public void OperatorEq_NullVsNull_True()
        {
            Lyrics? a = null;
            Lyrics? b = null;

            Assert.True(a == b);
        }

        [Fact]
        public void OperatorEq_NullVsInstance_False()
        {
            Lyrics? a = null;
            var b = new Lyrics(LyricsType.PlainText, "url");

            Assert.False(a == b);
            Assert.False(b == a);
            Assert.True(a != b);
            Assert.True(b != a);
        }

        [Fact]
        public void OperatorEq_SameReference_True()
        {
            var a = new Lyrics(LyricsType.PlainText, "url");

            Assert.True(a == a);
        }

        // ------------------------------------------------------------------
        // GetHashCode
        // ------------------------------------------------------------------

        [Fact]
        public void GetHashCode_EqualObjects_SameHash()
        {
            var a = new Lyrics(LyricsType.PlainText, "https://example.com/lyrics.txt");
            var b = new Lyrics(LyricsType.PlainText, "https://example.com/lyrics.txt");

            Assert.True(a.Equals(b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentType_DifferentHash()
        {
            Assert.NotEqual(
                new Lyrics(LyricsType.PlainText, "url").GetHashCode(),
                new Lyrics(LyricsType.LineSynced, "url").GetHashCode());
        }

        [Fact]
        public void GetHashCode_UrlCaseSensitive_DifferentHash()
        {
            // Раз регистр важен в Equals, он должен влиять и на хеш
            Assert.NotEqual(
                new Lyrics(LyricsType.PlainText, "URL").GetHashCode(),
                new Lyrics(LyricsType.PlainText, "url").GetHashCode());
        }

        [Fact]
        public void GetHashCode_IsStable()
        {
            var a = new Lyrics(LyricsType.PlainText, "url");

            Assert.Equal(a.GetHashCode(), a.GetHashCode());
        }
    }
}
