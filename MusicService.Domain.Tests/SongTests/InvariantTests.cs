using MusicService.Domain;
using MusicService.DomainTests.RecordTests;

namespace MusicService.DomainTests.SongTests
{
    public class InvariantTests
    {
        [Fact]
        public void Records_IsNeverEmpty()
        {
            var song = new Song
            {
                Title = "A",
                Records = [TestData.CreateMinimalRecord()]
            };

            Assert.NotEmpty(song.Records);
        }

        [Fact]
        public void Id_IsNeverEmpty()
        {
            var song = new Song
            {
                Title = "A",
                Records = [TestData.CreateMinimalRecord()]
            };

            Assert.NotEqual(Guid.Empty, song.Id);
        }

        [Fact]
        public void Title_IsNeverWhitespace()
        {
            var song = new Song
            {
                Title = "A",
                Records = [TestData.CreateMinimalRecord()]
            };

            Assert.False(string.IsNullOrWhiteSpace(song.Title));
        }

        [Fact]
        public void ToString_EqualsTitle()
        {
            var song = new Song
            {
                Title = "A",
                Records = [TestData.CreateMinimalRecord()]
            };

            Assert.Equal(song.Title, song.ToString());
        }
    }
}
