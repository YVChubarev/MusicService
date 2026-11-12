using MusicService.Domain;

namespace MusicService.DomainTests.TrackTests
{
    public class ConstructionTests
    {
        // ------------------------------------------------------------------
        // Валидные данные
        // ------------------------------------------------------------------

        [Fact]
        public void Ctor_ValidData_SetsProperties()
        {
            var quality = new Quality("high", 1); // предполагаем, что Quality можно создать
            var track = new Track(" https://example.com/track.mp3 ", quality);

            Assert.Equal("https://example.com/track.mp3", track.Url);
            Assert.Same(quality, track.Quality);
        }

        // ------------------------------------------------------------------
        // Нормализация Url: Trim (без изменения регистра)
        // ------------------------------------------------------------------

        [Theory]
        [InlineData(" url ", "url")]
        [InlineData("\thttps://example.com/audio.mp3\n", "https://example.com/audio.mp3")]
        [InlineData("  File:///C:/Audio.MP3  ", "File:///C:/Audio.MP3")]
        public void Ctor_Normalizes_UrlTrimOnly(string input, string expected)
        {
            var quality = new Quality("high", 1);
            var track = new Track(input, quality);

            Assert.Equal(expected, track.Url);
        }

        // ------------------------------------------------------------------
        // Невалидный Url
        // ------------------------------------------------------------------

        [Fact]
        public void Ctor_NullUrl_ThrowsArgumentException()
        {
            var quality = new Quality("high", 1);
            Assert.Throws<ArgumentException>(() => new Track(null!, quality));
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        [InlineData("\n")]
        public void Ctor_EmptyOrWhitespaceUrl_ThrowsArgumentException(string url)
        {
            var quality = new Quality("high", 1);
            Assert.Throws<ArgumentException>(() => new Track(url, quality));
        }

        // ------------------------------------------------------------------
        // Невалидный Quality (null)
        // ------------------------------------------------------------------

        [Fact]
        public void Ctor_NullQuality_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new Track("url", null!));
        }
    }
}
