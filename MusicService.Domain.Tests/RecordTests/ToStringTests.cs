using MusicService.Domain;
using Record = MusicService.Domain.Record;

namespace MusicService.DomainTests.RecordTests
{
    public class ToStringTests
    {
        [Fact]
        public void ToString_TypeAndSubtitle_ReturnsCombined()
        {
            var record = new Record
            {
                Audio = [TestData.CreateTrack()],
                Type = new RecordType("album"),
                Subtitle = "Remix 2020"
            };

            Assert.Equal("album (Remix 2020)", record.ToString());
        }

        [Fact]
        public void ToString_TypeOnly_ReturnsType()
        {
            var record = new Record
            {
                Audio = [TestData.CreateTrack()],
                Type = new RecordType("album")
            };

            Assert.Equal("album", record.ToString());
        }

        [Fact]
        public void ToString_SubtitleOnly_ReturnsSubtitle()
        {
            var record = new Record
            {
                Audio = [TestData.CreateTrack()],
                Subtitle = "Live at Wembley"
            };

            Assert.Equal("Live at Wembley", record.ToString());
        }

        [Fact]
        public void ToString_Nothing_ReturnsEmpty()
        {
            var record = new Record { Audio = [TestData.CreateTrack()] };
            Assert.Equal(string.Empty, record.ToString());
        }
    }
}
