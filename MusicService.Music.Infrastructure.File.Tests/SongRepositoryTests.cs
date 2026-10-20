using MusicService.Music.Domain;

namespace MusicService.Music.Infrastructure.File.Tests
{
    public class SongRepositoryTests
    {
        [Fact]
        public async Task SongRepository_RoundTrip_FullFields()
        {
            var path = Path.Combine(Path.GetTempPath(), $"songs_{Guid.NewGuid():N}.bin");
            System.IO.File.WriteAllBytes(path, []);
            try
            {
                await using var repo = new SongRepository(path);
                var item = new Song
                {
                    AuthorIds = [Guid.NewGuid()],
                    MainArtistIds = [Guid.NewGuid(), Guid.NewGuid()],
                    ComposerIds = [Guid.NewGuid()],
                    Title = "Hey Jude",
                    Genres = [new Genre("rock"), new Genre("pop")],
                    ReleaseDate = new PartialDate(1968, 8, 26),
                };
                await repo.AddAsync(item);

                var loaded = await repo.GetValueAsync(item.Id);
                Assert.Equal(item.AuthorIds, loaded.AuthorIds);
                Assert.Equal(item.MainArtistIds, loaded.MainArtistIds);
                Assert.Equal(item.ComposerIds, loaded.ComposerIds);
                Assert.Equal(item.Title, loaded.Title);
                Assert.Equal(item.Genres, loaded.Genres);
                Assert.Equal(item.ReleaseDate, loaded.ReleaseDate);
            }
            finally { System.IO.File.Delete(path); }
        }
    }
}
