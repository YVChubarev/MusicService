namespace MusicService.Music.Domain.Tests
{
    public class LyricsTests
    {

        [Theory]
        [InlineData(LyricsType.PlainText, "https://example.com/lyrics.txt")]
        [InlineData(LyricsType.LineSynced, "https://example.com/lyrics.lrc")]
        [InlineData(LyricsType.WordSynced, "file:///C:/lyrics.kar")]
        public void Ctor_ValidData_SetsProperties(LyricsType type, string url)
        {
            Lyrics lyrics = new(type, url);

            Assert.Equal(type, lyrics.Type);
            Assert.Equal(url, lyrics.Url);
        }

        [Theory]
        [InlineData(" https://example.com/lyrics.txt ", "https://example.com/lyrics.txt")]
        [InlineData("\thttps://example.com/lyrics.txt\n", "https://example.com/lyrics.txt")]
        [InlineData("  File:///C:/Lyrics.TXT  ", "File:///C:/Lyrics.TXT")] // регистр сохраняется
        public void Ctor_Normalizes_TrimOnly(string input, string expected)
        {
            var lyrics = new Lyrics(LyricsType.PlainText, input);

            Assert.Equal(expected, lyrics.Url);
        }

        [Fact]
        public void Ctor_NullUrl_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
            {
                Lyrics _ = new(LyricsType.PlainText, null!);
            });
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        [InlineData("\t")]
        [InlineData("\n")]
        public void Ctor_EmptyOrWhitespaceUrl_ThrowsArgumentException(string url)
        {
            Assert.Throws<ArgumentException>(() =>
            {
                Lyrics _ = new(LyricsType.PlainText, url);
            });
        }

        [Fact]
        public void Ctor_InvalidEnumValue_ThrowArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                Lyrics _ = new((LyricsType)999, "https://example.com/lyrics.txt");
            });
        }

        [Fact]
        public void Equals_SameTypeAndUrl_True()
        {
            Lyrics a = new(LyricsType.PlainText, "https://example.com/lyrics.txt");
            Lyrics b = new(LyricsType.PlainText, "https://example.com/lyrics.txt");

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentType_False()
        {
            Lyrics a = new(LyricsType.PlainText, "https://example.com/lyrics.txt");
            Lyrics b = new(LyricsType.LineSynced, "https://example.com/lyrics.txt");

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentUrl_False()
        {
            Lyrics a = new(LyricsType.PlainText, "https://example.com/lyrics1.txt");
            Lyrics b = new(LyricsType.PlainText, "https://example.com/lyrics2.txt");

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_UrlCaseSensitive_False()
        {
            Lyrics a = new(LyricsType.PlainText, "https://example.com/LYRICS.txt");
            Lyrics b = new(LyricsType.PlainText, "https://example.com/lyrics.txt");

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_SameReference_True()
        {
            Lyrics a = new(LyricsType.PlainText, "https://example.com/lyrics.txt");

            Assert.True(a.Equals(a));
        }

        [Fact]
        public void Equals_Null_False()
        {
            Lyrics a = new(LyricsType.PlainText, "https://example.com/lyrics.txt");

            Assert.False(a.Equals((Lyrics?)null));
        }

        [Fact]
        public void ObjectEquals_Null_False()
        {
            Lyrics a = new(LyricsType.PlainText, "https://example.com/lyrics.txt");

            Assert.False(Equals(a, null));
        }

        [Fact]
        public void ObjectEquals_OtherType_False()
        {
            Lyrics a = new(LyricsType.PlainText, "https://example.com/lyrics.txt");

            Assert.False(a.Equals(a.Url));
            Assert.False(a.Equals(a.Type));
            Assert.False(a.Equals(a.GetHashCode()));
        }

        [Theory]
        [InlineData(LyricsType.PlainText, "url1", LyricsType.PlainText, "url1", true)]
        [InlineData(LyricsType.PlainText, "url1", LyricsType.LineSynced, "url1", false)]
        [InlineData(LyricsType.PlainText, "url1", LyricsType.PlainText, "url2", false)]
        public void OperatorEq_MatchesEquals(
            LyricsType type1, string url1,
            LyricsType type2, string url2,
            bool expected)
        {
            Lyrics a = new(type1, url1);
            Lyrics b = new(type2, url2);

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
            Lyrics b = new(LyricsType.PlainText, "url");

            Assert.False(a == b);
            Assert.False(b == a);
            Assert.True(a != b);
            Assert.True(b != a);
        }

        [Fact]
        public void OperatorEq_SameReference_True()
        {
            Lyrics a = new(LyricsType.PlainText, "url");

#pragma warning disable CS1718 // Выполнено сравнение с той же переменной
            Assert.True(a == a);
#pragma warning restore CS1718 // Выполнено сравнение с той же переменной
        }

        [Fact]
        public void GetHashCode_EqualObjects_SameHash()
        {
            Lyrics a = new(LyricsType.PlainText, "https://example.com/lyrics.txt");
            Lyrics b = new(LyricsType.PlainText, "https://example.com/lyrics.txt");

            Assert.True(a.Equals(b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentType_DifferentHash()
        {
            Lyrics a = new(LyricsType.PlainText, "https://example.com/lyrics.txt");
            Lyrics b = new(LyricsType.LineSynced, "https://example.com/lyrics.txt");

            Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_UrlCaseSensitive_DifferentHash()
        {
            Lyrics a = new(LyricsType.PlainText, "https://example.com/lyrics.txt");
            Lyrics b = new(LyricsType.PlainText, "https://example.com/Lyrics.txt");

            Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_IsStable()
        {
            Lyrics a = new(LyricsType.PlainText, "url");

            Assert.Equal(a.GetHashCode(), a.GetHashCode());
        }

        [Theory]
        [InlineData(LyricsType.PlainText, "https://example.com/lyrics.txt", "PlainText: https://example.com/lyrics.txt")]
        [InlineData(LyricsType.LineSynced, "file:///C:/lyrics.lrc", "LineSynced: file:///C:/lyrics.lrc")]
        [InlineData(LyricsType.WordSynced, "url", "WordSynced: url")]
        public void ToString_ReturnsFormattedString(LyricsType type, string url, string expected)
        {
            Lyrics lyrics = new(type, url);

            Assert.Equal(expected, lyrics.ToString());
        }

        [Fact]
        public void ToString_UsesEnumName()
        {
            Lyrics lyrics = new(LyricsType.PlainText, "url");

            // Проверяем, что в строке используется именно имя enum, а не его числовое значение
            Assert.StartsWith("PlainText:", lyrics.ToString());
        }
    }
}
