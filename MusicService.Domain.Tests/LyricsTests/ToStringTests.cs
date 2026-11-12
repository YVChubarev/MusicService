using MusicService.Domain;

namespace MusicService.DomainTests.LyricsTests
{
    public class ToStringTests
    {
        [Theory]
        [InlineData(LyricsType.PlainText, "https://example.com/lyrics.txt", "PlainText: https://example.com/lyrics.txt")]
        [InlineData(LyricsType.LineSynced, "file:///C:/lyrics.lrc", "LineSynced: file:///C:/lyrics.lrc")]
        [InlineData(LyricsType.WordSynced, "url", "WordSynced: url")]
        public void ToString_ReturnsFormattedString(LyricsType type, string url, string expected)
        {
            var lyrics = new Lyrics(type, url);

            Assert.Equal(expected, lyrics.ToString());
        }

        [Fact]
        public void ToString_UsesEnumName()
        {
            var lyrics = new Lyrics(LyricsType.PlainText, "url");

            // Проверяем, что в строке используется именно имя enum, а не его числовое значение
            Assert.StartsWith("PlainText:", lyrics.ToString());
        }
    }
}
