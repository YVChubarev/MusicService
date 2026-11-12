using MusicService.Domain;
using MusicService.DomainTests.RecordTests;

namespace MusicService.DomainTests.SongTests
{
    public class ToStringTests
    {
        [Fact]
        public void ToString_ReturnsTitle()
        {
            var song = new Song
            {
                Title = "Bohemian Rhapsody",
                Records = [TestData.CreateMinimalRecord()]
            };

            Assert.Equal("Bohemian Rhapsody", song.ToString());
        }

        [Fact]
        public void ToString_ReturnsTrimmedTitle()
        {
            var song = new Song
            {
                Title = "  Bohemian Rhapsody  ",
                Records = [TestData.CreateMinimalRecord()]
            };

            Assert.Equal("Bohemian Rhapsody", song.ToString());
        }
    }
}
