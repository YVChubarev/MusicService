using MusicService.Domain;

namespace MusicService.DomainTests.TrackTests
{
    public class ToStringTests
    {
        [Fact]
        public void ToString_ReturnsUrlAndQuality()
        {
            var q = new Quality("high", 1);
            var track = new Track("https://example.com/track.mp3", q);

            Assert.Equal("https://example.com/track.mp3: high", track.ToString());
        }

        [Fact]
        public void ToString_UsesQualityToString()
        {
            var q = new Quality("low", 1);
            var track = new Track("url", q);

            Assert.Contains(q.ToString(), track.ToString());
        }
    }
}
