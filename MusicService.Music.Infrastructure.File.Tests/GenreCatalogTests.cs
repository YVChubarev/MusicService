using MusicService.Music.Domain;

namespace MusicService.Music.Infrastructure.File.Tests
{
    public class GenreCatalogTests
    {
        [Fact]
        public async Task GenreCatalog_RoundTrip_FullFields()
        {
            var path = Path.Combine(Path.GetTempPath(), $"genres_{Guid.NewGuid():N}.bin");
            System.IO.File.WriteAllBytes(path, []);
            try
            {
                await using var repo = new GenreCatalog(path);
                var item = new Genre("rock");
                await repo.AddAsync(item);

                var loaded = await repo.ElementAtAsync(0);
                Assert.Equal(item, loaded);
            }
            finally { System.IO.File.Delete(path); }
        }
    }
}
