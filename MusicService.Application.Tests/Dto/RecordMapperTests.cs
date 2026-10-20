using MusicService.Application.Dto;
using MusicService.Music.Domain;
using MusicService.SharedKernel;
using Record = MusicService.Music.Domain.Record;

namespace MusicService.Application.Tests.Dto
{
    public class RecordMapperTests
    {
        private static readonly Guid SongId = Guid.NewGuid();
        private static readonly Guid Artist1 = Guid.NewGuid();
        private static readonly Guid Artist2 = Guid.NewGuid();
        private static readonly TimeSpan Duration = TimeSpan.FromMinutes(3.5);

        private static AudioTrack Audio(
            AudioQuality quality = AudioQuality.High,
            string codec = "mp3",
            int bitrateKbps = 320,
            string? url = null)
            => new(url ?? $"https://example.com/audio-{quality.ToString().ToLowerInvariant()}.{codec}",
                   quality, codec, bitrateKbps);

        private static VideoTrack Video(
            VideoQuality quality = VideoQuality.FHD,
            string codec = "h264",
            int bitrateKbps = 8000,
            int width = 1920,
            int height = 1080,
            double frameRate = 30,
            string? url = null)
            => new(url ?? $"https://example.com/video-{quality.ToString().ToLowerInvariant()}.mp4",
                   quality, codec, bitrateKbps, width, height, frameRate);

        private static RecordRequestData MakeRequest(
            string? type = null,
            string? subtitle = null,
            string? language = null,
            string? releaseDate = null,
            IReadOnlyCollection<string>? genres = null,
            IReadOnlyCollection<Guid>? mainArtists = null,
            IReadOnlyCollection<Guid>? featArtists = null,
            long offsetMs = 0)
            => new(
                SourceAudioUploadId: Guid.NewGuid(),
                SourceVideoUploadId: null,
                SourceCoverUploadId: null,
                Type: type,
                Subtitle: subtitle,
                Language: language,
                ReleaseDate: releaseDate,
                Genres: genres,
                MainArtistIds: mainArtists,
                FeatArtistIds: featArtists,
                VideoToAudioOffsetMs: offsetMs);

        // ---------- ToDto ----------

        [Fact]
        public void ToDto_MapsAllFields()
        {
            var record = new Record
            {
                Id = Guid.NewGuid(),
                SongId = SongId,
                Type = new RecordType("studio"),
                Subtitle = "Remastered 2020",
                Language = new LanguageCode("en"),
                ReleaseDate = new PartialDate(2020, 5, 15),
                Genres = [new Genre("rock"), new Genre("pop")],
                MainArtistIds = [Artist1],
                FeatArtistIds = [Artist2],
                Duration = Duration,
                VideoToAudioOffset = TimeSpan.FromSeconds(5),
                Audio = [Audio(AudioQuality.Low), Audio(AudioQuality.High)],
                Video = [Video(VideoQuality.HD), Video(VideoQuality.FHD)],
            };

            var dto = record.ToDto();

            Assert.Equal(record.Id, dto.Id);
            Assert.Equal(SongId, dto.SongId);
            Assert.Equal("studio", dto.Type);
            Assert.Equal("Remastered 2020", dto.Subtitle);
            Assert.Equal("en", dto.Language);
            Assert.Equal("2020-05-15", dto.ReleaseDate);
            Assert.Equal(["rock", "pop"], dto.Genres);
            Assert.Equal([Artist1], dto.MainArtistIds);
            Assert.Equal([Artist2], dto.FeatArtistIds);
            Assert.Equal((long)Duration.TotalMilliseconds, dto.DurationMs);
            Assert.Equal(5000, dto.VideoToAudioOffsetMs);
            Assert.Equal(2, dto.Audio.Count);
            Assert.Equal(2, dto.Video.Count);
        }

        [Fact]
        public void ToDto_UnknownType_ReturnsEmptyString()
        {
            var record = new Record { SongId = SongId, Duration = Duration, Audio = [Audio()] };

            Assert.Equal("", record.ToDto().Type);
        }

        [Fact]
        public void ToDto_UnknownReleaseDate_ReturnsNull()
        {
            var record = new Record { SongId = SongId, Duration = Duration, Audio = [Audio()] };

            Assert.Null(record.ToDto().ReleaseDate);
        }

        [Fact]
        public void ToDto_EmptyVideo_ReturnsEmptyCollection()
        {
            var record = new Record { SongId = SongId, Duration = Duration, Audio = [Audio()] };

            Assert.Empty(record.ToDto().Video);
        }

        [Fact]
        public void ToDto_NegativeOffset_PreservedWithSign()
        {
            var record = new Record
            {
                SongId = SongId,
                Duration = Duration,
                Audio = [Audio()],
                VideoToAudioOffset = TimeSpan.FromSeconds(-2),
            };

            Assert.Equal(-2000, record.ToDto().VideoToAudioOffsetMs);
        }

        [Fact]
        public void ToDto_AudioSortedByQualityAscending()
        {
            var record = new Record
            {
                SongId = SongId,
                Duration = Duration,
                Audio = [
                    Audio(AudioQuality.Lossless),
                    Audio(AudioQuality.Low),
                    Audio(AudioQuality.High),
                    Audio(AudioQuality.Medium),
                ],
            };

            var dto = record.ToDto();

            Assert.Equal(
                ["low", "medium", "high", "lossless"],
                [.. dto.Audio.Select(a => a.Quality)]);
        }

        [Theory]
        [InlineData(AudioQuality.Low, "low", "Low")]
        [InlineData(AudioQuality.Medium, "medium", "Medium")]
        [InlineData(AudioQuality.High, "high", "High")]
        [InlineData(AudioQuality.Lossless, "lossless", "Lossless")]
        public void ToDto_AudioQualityAndLabelMapping(
            AudioQuality quality, string expectedCode, string expectedLabel)
        {
            var record = new Record
            {
                SongId = SongId,
                Duration = Duration,
                Audio = [Audio(quality)],
            };

            var dto = record.ToDto();

            Assert.Equal(expectedCode, dto.Audio.ElementAt(0).Quality);
            Assert.Equal(expectedLabel, dto.Audio.ElementAt(0).Label);
        }

        [Theory]
        [InlineData(VideoQuality.ULD, 144, "uld", "144p")]
        [InlineData(VideoQuality.LD, 240, "ld", "240p")]
        [InlineData(VideoQuality.MD, 360, "md", "360p")]
        [InlineData(VideoQuality.SD, 480, "sd", "480p")]
        [InlineData(VideoQuality.SD, 576, "sd", "576p")]
        [InlineData(VideoQuality.HD, 720, "hd", "720p")]
        [InlineData(VideoQuality.FHD, 1080, "fhd", "1080p")]
        [InlineData(VideoQuality.QHD, 1440, "qhd", "1440p")]
        [InlineData(VideoQuality.UHD, 2160, "uhd", "2160p")]
        [InlineData(VideoQuality.FUHD, 4320, "fuhd", "4320p")]
        public void ToDto_VideoQualityAndLabelMapping(
            VideoQuality quality, int height, string expectedCode, string expectedLabel)
        {
            var record = new Record
            {
                SongId = SongId,
                Duration = Duration,
                Audio = [Audio()],
                Video = [Video(quality, height: height)],
            };

            var dto = record.ToDto();

            Assert.Equal(expectedCode, dto.Video.ElementAt(0).Quality);
            Assert.Equal(expectedLabel, dto.Video.ElementAt(0).Label);
        }

        [Fact]
        public void ToDto_VideoLetterboxFhd_LabelUsesQualityNotHeight()
        {
            // FHD с letterbox: 1920×1038 → label должен быть "1080p", не "1038p".
            var record = new Record
            {
                SongId = SongId,
                Duration = Duration,
                Audio = [Audio()],
                Video = [Video(VideoQuality.FHD, height: 1038)],
            };

            Assert.Equal("1080p", record.ToDto().Video.ElementAt(0).Label);
        }

        // ---------- ToDomain ----------

        [Fact]
        public void ToDomain_MapsAllFields()
        {
            var request = MakeRequest(
                type: "studio",
                subtitle: "Remastered 2020",
                language: "en",
                releaseDate: "2020-05-15",
                genres: ["rock", "pop"],
                mainArtists: [Artist1],
                featArtists: [Artist2],
                offsetMs: 5000);

            var audio = new[] { Audio() };
            var video = new[] { Video() };
            var duration = TimeSpan.FromMinutes(3.5);

            var record = request.ToDomain(SongId, duration, audio, video);

            Assert.Equal(SongId, record.SongId);
            Assert.Equal("studio", record.Type.Code);
            Assert.Equal("Remastered 2020", record.Subtitle);
            Assert.Equal("en", record.Language?.Code);
            Assert.Equal("2020-05-15", record.ReleaseDate.ToString());
            Assert.Equal(2, record.Genres.Count);
            Assert.Equal([Artist1], record.MainArtistIds);
            Assert.Equal([Artist2], record.FeatArtistIds);
            Assert.Equal(duration, record.Duration);
            Assert.Equal(TimeSpan.FromSeconds(5), record.VideoToAudioOffset);
            Assert.Single(record.Audio);
            Assert.Single(record.Video);
        }

        [Fact]
        public void ToDomain_NullOptionals_UseDefaults()
        {
            var request = MakeRequest();

            var record = request.ToDomain(SongId, Duration, [Audio()]);

            Assert.Equal(RecordType.Unknown, record.Type);
            Assert.Null(record.Subtitle);
            Assert.Null(record.Language);
            Assert.Equal(PartialDate.Unknown, record.ReleaseDate);
            Assert.Empty(record.Genres);
            Assert.Empty(record.MainArtistIds);
            Assert.Empty(record.FeatArtistIds);
            Assert.Equal(TimeSpan.Zero, record.VideoToAudioOffset);
            Assert.Empty(record.Video);
        }

        [Fact]
        public void ToDomain_NoVideo_VideoIsEmpty()
        {
            var record = MakeRequest().ToDomain(SongId, Duration, [Audio()]);

            Assert.Empty(record.Video);
        }

        [Fact]
        public void ToDomain_NegativeOffset_Preserved()
        {
            var record = MakeRequest(offsetMs: -2000)
                .ToDomain(SongId, Duration, [Audio()]);

            Assert.Equal(TimeSpan.FromSeconds(-2), record.VideoToAudioOffset);
        }

        [Fact]
        public void ToDomain_UnknownGenres_FilteredByDomain()
        {
            var record = MakeRequest(genres: ["rock", "unknown", "pop"])
                .ToDomain(SongId, Duration, [Audio()]);

            Assert.Equal(2, record.Genres.Count);
            Assert.All(record.Genres, g => Assert.False(g.IsUnknown));
        }

        [Fact]
        public void ToDomain_DuplicateGenres_DedupedByDomain()
        {
            var record = MakeRequest(genres: ["rock", "ROCK", "pop"])
                .ToDomain(SongId, Duration, [Audio()]);

            Assert.Equal(2, record.Genres.Count);
        }

        [Fact]
        public void ToDomain_EmptyGuidInArtists_FilteredByDomain()
        {
            var record = MakeRequest(
                    mainArtists: [Artist1, Guid.Empty],
                    featArtists: [Artist2, Guid.Empty])
                .ToDomain(SongId, Duration, [Audio()]);

            Assert.Equal([Artist1], record.MainArtistIds);
            Assert.Equal([Artist2], record.FeatArtistIds);
        }

        [Fact]
        public void ToDomain_FeatOverlapsMain_ExcludedByDomain()
        {
            var record = MakeRequest(
                    mainArtists: [Artist1],
                    featArtists: [Artist1, Artist2])
                .ToDomain(SongId, Duration, [Audio()]);

            Assert.Equal([Artist1], record.MainArtistIds);
            Assert.Equal([Artist2], record.FeatArtistIds);
        }

        [Fact]
        public void ToDomain_EmptyAudio_ThrowsFromDomain()
        {
            var request = MakeRequest();

            Assert.Throws<ArgumentException>(() => request.ToDomain(SongId, Duration, []));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-1000)]
        public void ToDomain_NonPositiveDuration_ThrowsFromDomain(long milliseconds)
        {
            var request = MakeRequest();
            var duration = TimeSpan.FromMilliseconds(milliseconds);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => request.ToDomain(SongId, duration, [Audio()]));
        }

        [Fact]
        public void ToDomain_IdenticalAudioTrack_DeduplicatedByDistinct()
        {
            // Два структурно равных трека — Distinct() схлопывает их в один,
            // дубликатом качества это не считается.
            var request = MakeRequest();
            var audio = new[]
            {
                Audio(AudioQuality.High),
                Audio(AudioQuality.High),
            };

            var record = request.ToDomain(SongId, Duration, audio);

            Assert.Single(record.Audio);
        }

        [Fact]
        public void ToDomain_IdenticalVideoTrack_DeduplicatedByDistinct()
        {
            var request = MakeRequest();
            var video = new[]
            {
                Video(VideoQuality.FHD),
                Video(VideoQuality.FHD),
            };

            var record = request.ToDomain(SongId, Duration, [Audio()], video);

            Assert.Single(record.Video);
        }

        [Fact]
        public void ToDomain_DuplicateAudioQuality_ThrowsFromDomain()
        {
            var request = MakeRequest();
            var audio = new[]
            {
                Audio(AudioQuality.High, url: "https://example.com/a.mp3"),
                Audio(AudioQuality.High, url: "https://example.com/b.mp3"),
            };

            Assert.Throws<ArgumentException>(
                () => request.ToDomain(SongId, Duration, audio));
        }

        [Fact]
        public void ToDomain_DuplicateVideoQuality_ThrowsFromDomain()
        {
            var request = MakeRequest();
            var video = new[]
            {
                Video(VideoQuality.FHD, url: "https://example.com/a.mp4"),
                Video(VideoQuality.FHD, url: "https://example.com/b.mp4"),
            };

            Assert.Throws<ArgumentException>(
                () => request.ToDomain(SongId, Duration, [Audio()], video));
        }

        // ---------- Round-trip ----------

        [Fact]
        public void RoundTrip_RequestToDomainToDto_PreservesMappedFields()
        {
            var request = MakeRequest(
                type: "studio",
                subtitle: "Remastered",
                language: "en",
                releaseDate: "2020-05-15",
                genres: ["rock", "pop"],
                mainArtists: [Artist1],
                offsetMs: 0);
            var audio = new[] { Audio(AudioQuality.High) };
            var duration = TimeSpan.FromMinutes(3);

            var record = request.ToDomain(SongId, duration, audio);
            var dto = record.ToDto();

            Assert.Equal("studio", dto.Type);
            Assert.Equal("Remastered", dto.Subtitle);
            Assert.Equal("en", dto.Language);
            Assert.Equal("2020-05-15", dto.ReleaseDate);
            Assert.Equal(2, dto.Genres.Count);
            Assert.Single(dto.Audio);
            Assert.Empty(dto.Video);
            Assert.Equal(SongId, dto.SongId);
            Assert.Equal((long)duration.TotalMilliseconds, dto.DurationMs);
        }
    }
}