using MusicService.Domain;

namespace MusicService.DomainTests.LyricsTests
{
    public class ConstructionTests
    {
        // ------------------------------------------------------------------
        // Валидные данные
        // ------------------------------------------------------------------

        [Theory]
        [InlineData(LyricsType.PlainText, "https://example.com/lyrics.txt")]
        [InlineData(LyricsType.LineSynced, "https://example.com/lyrics.lrc")]
        [InlineData(LyricsType.WordSynced, "file:///C:/lyrics.kar")]
        public void Ctor_ValidData_SetsProperties(LyricsType type, string url)
        {
            var lyrics = new Lyrics(type, url);

            Assert.Equal(type, lyrics.Type);
            Assert.Equal(url, lyrics.Url);
        }

        // ------------------------------------------------------------------
        // Нормализация Url: Trim (но без ToLower — регистр важен!)
        // ------------------------------------------------------------------

        [Theory]
        [InlineData(" https://example.com/lyrics.txt ", "https://example.com/lyrics.txt")]
        [InlineData("\thttps://example.com/lyrics.txt\n", "https://example.com/lyrics.txt")]
        [InlineData("  File:///C:/Lyrics.TXT  ", "File:///C:/Lyrics.TXT")] // регистр сохраняется
        public void Ctor_Normalizes_TrimOnly(string input, string expected)
        {
            var lyrics = new Lyrics(LyricsType.PlainText, input);

            Assert.Equal(expected, lyrics.Url);
        }

        // ------------------------------------------------------------------
        // Невалидные: null / пусто / пробелы
        // ------------------------------------------------------------------

        [Fact]
        public void Ctor_NullUrl_ThrowsArgumentException()
        {
            // В реализации используется ArgumentException (через !IsNullOrWhiteSpace)
            Assert.Throws<ArgumentException>(() => new Lyrics(LyricsType.PlainText, null!));
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        [InlineData("\t")]
        [InlineData("\n")]
        public void Ctor_EmptyOrWhitespaceUrl_ThrowsArgumentException(string url)
        {
            Assert.Throws<ArgumentException>(() => new Lyrics(LyricsType.PlainText, url));
        }

        // ------------------------------------------------------------------
        // Enum LyricsType
        // ------------------------------------------------------------------

        [Fact]
        public void Ctor_InvalidEnumValue_DoesNotThrow()
        {
            // C# позволяет передать любое число как enum, если нет явной проверки.
            // В классе Lyrics нет проверки Enum.IsDefined, поэтому объект создастся.
            var lyrics = new Lyrics((LyricsType)999, "https://example.com/lyrics.txt");

            Assert.Equal((LyricsType)999, lyrics.Type);
        }
    }
}
