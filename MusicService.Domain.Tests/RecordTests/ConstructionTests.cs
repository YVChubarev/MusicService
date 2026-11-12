using MusicService.Domain;
using Record = MusicService.Domain.Record;

namespace MusicService.DomainTests.RecordTests
{
    public class ConstructionTests
    {
        // ------------------------------------------------------------------
        // Валидное создание
        // ------------------------------------------------------------------

        [Fact]
        public void Ctor_ValidMinimalData_CreatesRecord()
        {
            var track = TestData.CreateTrack();
            var record = new Record { Audio = [track] };

            Assert.NotEqual(Guid.Empty, record.Id);
            Assert.Single(record.Audio);
            Assert.Same(track, record.Audio.First());
            Assert.Empty(record.Video);
            Assert.Null(record.Type);
            Assert.Null(record.Subtitle);
            Assert.Null(record.Language);
            Assert.Equal(PartialDate.Unknown, record.ReleaseDate);
            Assert.Empty(record.Genres);
            Assert.Null(record.Lyrics);
            Assert.Empty(record.MainArtists);
            Assert.Empty(record.FeatArtists);
            Assert.Null(record.CoverUrl);
            Assert.Equal(TimeSpan.Zero, record.VideoToAudioOffset);
        }

        // ------------------------------------------------------------------
        // Audio (required)
        // ------------------------------------------------------------------

        [Fact]
        public void Audio_Null_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new Record { Audio = null! });
        }

        [Fact]
        public void Audio_Empty_ThrowsArgumentException()
        {
            var ex = Assert.Throws<ArgumentException>(() => new Record { Audio = [] });
            Assert.Contains("at least one audio track", ex.Message);
        }

        [Fact]
        public void Audio_ContainsNull_IsFiltered()
        {
            var track = TestData.CreateTrack();
            var record = new Record { Audio = [null!, track] };

            Assert.Single(record.Audio);
            Assert.Same(track, record.Audio.First());
        }

        [Fact]
        public void Audio_DuplicateQualities_ThrowsArgumentException()
        {
            var t1 = TestData.CreateTrack(url: "url1", qualityCode: "high");
            var t2 = TestData.CreateTrack(url: "url2", qualityCode: "high");

            var ex = Assert.Throws<ArgumentException>(() => new Record { Audio = [t1, t2] });
            Assert.Contains("multiple identical qualities", ex.Message);
        }

        [Fact]
        public void Audio_SortsByQuality()
        {
            // Quality сортируется по Order, затем по Code
            var low = new Track("url1", new Quality("low", 1));
            var high = new Track("url2", new Quality("high", 10));
            var medium = new Track("url3", new Quality("medium", 5));

            // Передаём в разном порядке
            var record = new Record { Audio = [high, low, medium] };

            Assert.Collection(record.Audio,
                t => Assert.Equal("low", t.Quality.Code),
                t => Assert.Equal("medium", t.Quality.Code),
                t => Assert.Equal("high", t.Quality.Code));
        }

        // ------------------------------------------------------------------
        // Video
        // ------------------------------------------------------------------

        [Fact]
        public void Video_Null_BecomesEmpty()
        {
            var record = new Record { Audio = [TestData.CreateTrack()], Video = null! };
            Assert.Empty(record.Video);
        }

        [Fact]
        public void Video_DuplicateQualities_ThrowsArgumentException()
        {
            var v1 = TestData.CreateTrack("v1", "high");
            var v2 = TestData.CreateTrack("v2", "high");

            var ex = Assert.Throws<ArgumentException>(() => new Record
            {
                Audio = [TestData.CreateTrack()],
                Video = [v1, v2]
            });
            Assert.Contains("multiple identical qualities", ex.Message);
        }

        [Fact]
        public void Video_SortsByQuality()
        {
            var high = new Track("v1", new Quality("high", 10));
            var low = new Track("v2", new Quality("low", 1));

            var record = new Record { Audio = [TestData.CreateTrack()], Video = [high, low] };

            Assert.Collection(record.Video,
                t => Assert.Equal("low", t.Quality.Code),
                t => Assert.Equal("high", t.Quality.Code));
        }

        // ------------------------------------------------------------------
        // Id
        // ------------------------------------------------------------------

        [Fact]
        public void Id_Default_GeneratesNewGuid()
        {
            var record = new Record { Audio = [TestData.CreateTrack()] };
            Assert.NotEqual(Guid.Empty, record.Id);
        }

        [Fact]
        public void Id_CanBeSet()
        {
            var id = Guid.NewGuid();
            var record = new Record { Id = id, Audio = [TestData.CreateTrack()] };
            Assert.Equal(id, record.Id);
        }

        [Fact]
        public void Id_Empty_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Record
            {
                Id = Guid.Empty,
                Audio = [TestData.CreateTrack()]
            });
        }

        // ------------------------------------------------------------------
        // Subtitle / CoverUrl (Trim или null)
        // ------------------------------------------------------------------

        [Theory]
        [InlineData(" Remix 2020 ", "Remix 2020")]
        [InlineData("Live at Wembley", "Live at Wembley")]
        public void Subtitle_TrimsValue(string input, string expected)
        {
            var record = new Record { Audio = [TestData.CreateTrack()], Subtitle = input };
            Assert.Equal(expected, record.Subtitle);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Subtitle_EmptyOrWhitespace_BecomesNull(string? input)
        {
            var record = new Record { Audio = [TestData.CreateTrack()], Subtitle = input };
            Assert.Null(record.Subtitle);
        }

        [Theory]
        [InlineData(" https://example.com/cover.jpg ", "https://example.com/cover.jpg")]
        public void CoverUrl_TrimsValue(string input, string expected)
        {
            var record = new Record { Audio = [TestData.CreateTrack()], CoverUrl = input };
            Assert.Equal(expected, record.CoverUrl);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void CoverUrl_EmptyOrWhitespace_BecomesNull(string? input)
        {
            var record = new Record { Audio = [TestData.CreateTrack()], CoverUrl = input };
            Assert.Null(record.CoverUrl);
        }

        // ------------------------------------------------------------------
        // Genres / MainArtists (Distinct)
        // ------------------------------------------------------------------

        [Fact]
        public void Genres_RemovesNullsAndDuplicates()
        {
            var rock = TestData.CreateGenre("rock");
            var rock2 = TestData.CreateGenre("ROCK"); // равен по Equals
            var pop = TestData.CreateGenre("pop");

            var record = new Record { Audio = [TestData.CreateTrack()], Genres = [rock, null!, rock2, pop] };

            Assert.Equal(2, record.Genres.Count);
            Assert.Contains(record.Genres, g => g.Code == "rock");
            Assert.Contains(record.Genres, g => g.Code == "pop");
        }

        [Fact]
        public void MainArtists_RemovesNullsAndDuplicates()
        {
            var a1 = TestData.CreateArtist("Artist 1");
            var a2 = TestData.CreateArtist("Artist 2");
            // Для Artist дубли определяются по Id, поэтому создаём копию с тем же Id
            var a1Dup = new Artist { Id = a1.Id, Name = "Artist 1", Type = new ArtistType("person") };

            var record = new Record { Audio = [TestData.CreateTrack()], MainArtists = [a1, null!, a2, a1Dup] };

            Assert.Equal(2, record.MainArtists.Count);
        }

        // ------------------------------------------------------------------
        // FeatArtists (исключает тех, кто в MainArtists)
        // ------------------------------------------------------------------

        [Fact]
        public void FeatArtists_ExcludesMainArtists()
        {
            var mainArtist = TestData.CreateArtist("Main");
            var feat1 = TestData.CreateArtist("Feat 1");
            var feat2 = TestData.CreateArtist("Feat 2");

            var record = new Record
            {
                Audio = [TestData.CreateTrack()],
                MainArtists = [mainArtist],
                FeatArtists = [mainArtist, feat1, feat2]
            };

            Assert.Equal(2, record.FeatArtists.Count);
            Assert.DoesNotContain(record.FeatArtists, a => a.Name == "Main");
        }

        [Fact]
        public void FeatArtists_IfNoMainArtists_ReturnsAllFeatArtists()
        {
            var feat1 = TestData.CreateArtist("Feat 1");
            var feat2 = TestData.CreateArtist("Feat 2");

            var record = new Record { Audio = [TestData.CreateTrack()], FeatArtists = [feat1, feat2] };

            Assert.Equal(2, record.FeatArtists.Count);
        }

        [Fact]
        public void FeatArtists_CachesResult()
        {
            var feat = TestData.CreateArtist("Feat");
            var record = new Record
            {
                Audio = [TestData.CreateTrack()],
                MainArtists = [TestData.CreateArtist("Main")],
                FeatArtists = [feat]
            };

            var firstCall = record.FeatArtists;
            var secondCall = record.FeatArtists;

            Assert.Same(firstCall, secondCall); // Кэш работает
        }
    }
}
