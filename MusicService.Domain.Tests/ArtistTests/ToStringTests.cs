using MusicService.Domain;

namespace MusicService.DomainTests.ArtistTests
{
    public class ToStringTests
    {
        [Fact]
        public void ToString_ReturnsName()
        {
            var artist = new Artist { Name = "Queen", Type = new ArtistType("band") };
            Assert.Equal("Queen", artist.ToString());
        }

        [Fact]
        public void ToString_ReturnsTrimmedName()
        {
            var artist = new Artist { Name = "  Queen  ", Type = new ArtistType("band") };
            Assert.Equal("Queen", artist.ToString());
        }
    }
}
