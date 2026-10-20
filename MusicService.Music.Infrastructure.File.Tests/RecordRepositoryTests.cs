using MusicService.Music.Domain;
using Record = MusicService.Music.Domain.Record;

namespace MusicService.Music.Infrastructure.File.Tests
{
    public class RecordRepositoryTests
    {
        [Fact]
        public async Task RecordRepository_RoundTrip_FullFields()
        {
            var path = Path.Combine(Path.GetTempPath(), $"records_{Guid.NewGuid():N}.bin");
            System.IO.File.WriteAllBytes(path, []);
            try
            {
                await using var repo = new RecordRepository(path);
                var item = new Record
                {
                    SongId = Guid.NewGuid(),
                    MainArtistIds = [Guid.NewGuid(), Guid.NewGuid()],
                    FeatArtistIds = [Guid.NewGuid()],
                    Duration = TimeSpan.FromMinutes(3).Add(TimeSpan.FromSeconds(45)),
                    Audio = [new("https://example.com/audio.mp3", AudioQuality.Medium, "flac", 256), new("https://example.com/audio-high.mp3", AudioQuality.High, "mp3", 128)],
                    Video = [new("https://example.com/video.mp4", VideoQuality.MD, "h254", 256, 480, 240, 24), new("https://example.com/video-high.mp4", VideoQuality.FHD, "h254", 256, 1080, 920, 24)],
                    Type = new RecordType("single"),
                    Subtitle = "Hey Jude (Remastered)",
                    Language = new("en"),
                    Genres = [new Genre("rock"), new Genre("pop")],
                    ReleaseDate = new PartialDate(1968, 8, 26),
                    Lyrics = new Lyrics(LyricsType.PlainText, "Hey Jude, don't make it bad..."),
                };
                await repo.AddAsync(item);

                var loaded = await repo.GetValueAsync(item.Id);
                Assert.Equal(item.SongId, loaded.SongId);
                Assert.Equal(item.MainArtistIds, loaded.MainArtistIds);
                Assert.Equal(item.FeatArtistIds, loaded.FeatArtistIds);
                Assert.Equal(item.Duration, loaded.Duration);
                Assert.Equal(item.Audio, loaded.Audio);
                Assert.Equal(item.Video, loaded.Video);
                Assert.Equal(item.Type, loaded.Type);
                Assert.Equal(item.Subtitle, loaded.Subtitle);
                Assert.Equal(item.Language, loaded.Language);
                Assert.Equal(item.Genres, loaded.Genres);
                Assert.Equal(item.ReleaseDate, loaded.ReleaseDate);
                Assert.Equal(item.Lyrics, loaded.Lyrics);
            }
            finally { System.IO.File.Delete(path); }
        }
    }
}
