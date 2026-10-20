using MusicService.Music.Domain;

namespace MusicService.Music.Infrastructure.File.Tests
{
    public class RecordTypeCatalogTests
    {
        [Fact]
        public async Task RecordTypeCatalog_RoundTrip_FullFields()
        {
            var path = Path.Combine(Path.GetTempPath(), $"record_types_{Guid.NewGuid():N}.bin");
            System.IO.File.WriteAllBytes(path, []);
            try
            {
                await using var repo = new RecordTypeCatalog(path);
                var item = new RecordType("vinyl");
                await repo.AddAsync(item);

                var loaded = await repo.ElementAtAsync(0);
                Assert.Equal(item, loaded);
            }
            finally { System.IO.File.Delete(path); }
        }
    }
}
