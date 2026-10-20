using MusicService.Music.Domain;
using MusicService.SharedKernel.Repos;

namespace MusicService.Music.Infrastructure.File.Tests
{
    public class ArtistRepositoryTests
    {
        [Fact]
        public async Task ArtistRepository_RoundTrip_FullFields()
        {
            var path = Path.Combine(Path.GetTempPath(), $"artists_{Guid.NewGuid():N}.bin");
            System.IO.File.WriteAllBytes(path, []);
            try
            {
                await using var repo = new ArtistRepository(path);
                var item = new Artist
                {
                    Name = "The Beatles",
                    SortName = "Beatles",
                    Type = new ArtistType("group"),
                    Genres = [new Genre("rock"), new Genre("pop")],
                    Country = CountryCodeCatalog.UnitedKingdom,
                    BeginDate = new PartialDate(1960),
                    EndDate = new PartialDate(1970),
                    Description = "The Beatles were an English rock band formed in Liverpool in 1960. With a line-up comprising John Lennon, Paul McCartney, George Harrison and Ringo Starr, they are regarded as the most influential band of all time.",
                    PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/d/df/The_Fabs.JPG/800px-The_Fabs.JPG",
                };
                await repo.AddAsync(item);

                var loaded = await repo.GetValueAsync(item.Id);
                Assert.Equal(item.Name, loaded.Name);
                Assert.Equal(item.Type, loaded.Type);
                Assert.Equal(item.Genres, loaded.Genres);
                Assert.Equal(item.Country, loaded.Country);
                Assert.Equal(item.BeginDate, loaded.BeginDate);
                Assert.Equal(item.EndDate, loaded.EndDate);
                Assert.Equal(item.SortName, loaded.SortName);
                Assert.Equal(item.Description, loaded.Description);
                Assert.Equal(item.Id, loaded.Id);
                Assert.Equal(item.PhotoUrl, loaded.PhotoUrl);

            }
            finally { System.IO.File.Delete(path); }
        }
    }
}
