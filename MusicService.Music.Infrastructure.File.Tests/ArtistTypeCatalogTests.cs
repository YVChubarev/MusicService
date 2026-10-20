using MusicService.Music.Domain;

namespace MusicService.Music.Infrastructure.File.Tests
{
    public class ArtistTypeCatalogTests
    {
        [Fact]
        public async Task ArtistTypeCatalog_RoundTrip_FullFields()
        {
            var path = Path.Combine(Path.GetTempPath(), $"artist_types_{Guid.NewGuid():N}.bin");
            System.IO.File.WriteAllBytes(path, []);
            try
            {
                await using var repo = new ArtistTypeCatalog(path);
                var item = new ArtistType("group");
                await repo.AddAsync(item);

                var loaded = await repo.ElementAtAsync(0);
                Assert.Equal(item, loaded);
            }
            finally { System.IO.File.Delete(path); }
        }
    }
}
