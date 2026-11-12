using MusicService.Domain;
using Record = MusicService.Domain.Record;

namespace MusicService.DomainTests.RecordTests
{
    public class InvariantTests
    {
        // ------------------------------------------------------------------
        // Инвариант: Audio всегда содержит хотя бы один элемент и отсортирован
        // ------------------------------------------------------------------

        [Fact]
        public void Audio_IsAlwaysSortedByQuality()
        {
            var high = TestData.CreateTrack("u1", "high", 2);
            var low = TestData.CreateTrack("u2", "low", 1);
            var record = new Record { Audio = [high, low] };

            Assert.Equal("low", record.Audio.First().Quality.Code);
            Assert.Equal("high", record.Audio.Last().Quality.Code);
        }

        // ------------------------------------------------------------------
        // Инвариант: FeatArtists не пересекается с MainArtists
        // ------------------------------------------------------------------

        [Fact]
        public void FeatArtists_DoesNotIntersectWithMainArtists()
        {
            var main = TestData.CreateArtist("Main");
            var feat = TestData.CreateArtist("Feat");

            var record = new Record
            {
                Audio = [TestData.CreateTrack()],
                MainArtists = [main],
                FeatArtists = [main, feat]
            };

            Assert.Single(record.FeatArtists);
            Assert.Equal("Feat", record.FeatArtists.First().Name);
        }

        // ------------------------------------------------------------------
        // Инвариант: Id всегда не пустой
        // ------------------------------------------------------------------

        [Fact]
        public void Id_IsNeverEmpty()
        {
            var record = new Record { Audio = [TestData.CreateTrack()] };
            Assert.NotEqual(Guid.Empty, record.Id);
        }

        // ------------------------------------------------------------------
        // Инвариант: Subtitle и CoverUrl нормализованы (Trim или null)
        // ------------------------------------------------------------------

        [Fact]
        public void SubtitleAndCoverUrl_AreNormalized()
        {
            var record = new Record
            {
                Audio = [TestData.CreateTrack()],
                Subtitle = "  test  ",
                CoverUrl = "  url  "
            };

            Assert.Equal("test", record.Subtitle);
            Assert.Equal("url", record.CoverUrl);
        }
    }
}
