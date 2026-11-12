using MusicService.Domain;

namespace MusicService.DomainTests.ArtistTests
{
    public class InvariantTests
    {
        [Fact]
        public void SortName_AlwaysFallsBackToName_WhenNotSet()
        {
            var artist = new Artist { Name = "Queen", Type = new ArtistType("band") };
            Assert.Equal("Queen", artist.SortName);
        }

        [Fact]
        public void Id_IsNeverEmpty()
        {
            var artist = new Artist { Name = "A", Type = new ArtistType("person") };
            Assert.NotEqual(Guid.Empty, artist.Id);
        }

        [Fact]
        public void BeginDate_IsBeforeOrEqualEndDate()
        {
            var artist = new Artist
            {
                Name = "A",
                Type = new ArtistType("person"),
                BeginDate = new PartialDate(1950),
                EndDate = new PartialDate(2000)
            };

            Assert.True(artist.BeginDate.IsBeforeOrEqual(artist.EndDate));
        }
    }
}
