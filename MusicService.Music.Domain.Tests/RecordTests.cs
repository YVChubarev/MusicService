using MusicService.SharedKernel;

namespace MusicService.Music.Domain.Tests
{
    public class RecordTests
    {
        private static AudioTrack MakeAudio(AudioQuality quality, string? url = null)
            => new(url ?? $"http://example.com/audio-{quality}.mp3", quality, "mp3", 320);

        private static VideoTrack MakeVideo(VideoQuality quality, string? url = null)
            => new(url ?? $"http://example.com/video-{quality}.mp4", quality, "h264", 5000, 1920, 1080, 30);

        private static Record CreateValidRecord(
            Guid? id = null,
            Guid? songId = null,
            TimeSpan? duration = null,
            IReadOnlyCollection<AudioTrack>? audio = null,
            IReadOnlyCollection<VideoTrack>? video = null,
            IReadOnlyCollection<Guid>? mainArtistIds = null,
            IReadOnlyCollection<Guid>? featArtistIds = null,
            IReadOnlyCollection<Genre>? genres = null,
            string? subtitle = null,
            RecordType? type = null,
            string? coverUrl = null,
            LanguageCode? language = null,
            PartialDate? releaseDate = null,
            Lyrics? lyrics = null,
            TimeSpan? videoToAudioOffset = null)
        {
            return new Record
            {
                Id = id ?? Guid.NewGuid(),
                SongId = songId ?? Guid.NewGuid(),
                Duration = duration ?? TimeSpan.FromMinutes(3),
                Audio = audio ?? [MakeAudio(AudioQuality.Medium)],
                Video = video ?? [],
                MainArtistIds = mainArtistIds ?? [],
                FeatArtistIds = featArtistIds ?? [],
                Genres = genres ?? [],
                Subtitle = subtitle,
                Type = type ?? new RecordType("studio"),
                CoverUrl = coverUrl,
                Language = language,
                ReleaseDate = releaseDate ?? PartialDate.Unknown,
                Lyrics = lyrics,
                VideoToAudioOffset = videoToAudioOffset ?? TimeSpan.Zero
            };
        }

        [Fact]
        public void Ctor_ValidParams_CreatesRecord()
        {
            var id = new Guid(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1);
            var songId = new Guid(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2);
            var mainArtistId = Guid.NewGuid();
            var featArtistId = Guid.NewGuid();
            var lyrics = new Lyrics(LyricsType.LineSynced, "http://example.com/lrc");

            Record record = new()
            {
                Id = id,
                SongId = songId,
                Duration = TimeSpan.FromMinutes(4),
                Audio = [MakeAudio(AudioQuality.Lossless), MakeAudio(AudioQuality.High)],
                Video = [MakeVideo(VideoQuality.FHD)],
                Type = new RecordType("studio"),
                Subtitle = "Remastered",
                Language = new LanguageCode("en"),
                ReleaseDate = new PartialDate(2000, 1, 1),
                Genres = [new Genre("Rock")],
                MainArtistIds = [mainArtistId],
                FeatArtistIds = [featArtistId],
                CoverUrl = "cover.png",
                Lyrics = lyrics,
                VideoToAudioOffset = TimeSpan.FromSeconds(5)
            };

            Assert.Equal(id, record.Id);
            Assert.Equal(songId, record.SongId);
            Assert.Equal(TimeSpan.FromMinutes(4), record.Duration);
            Assert.Equal(2, record.Audio.Count);
            Assert.Single(record.Video);
            Assert.Equal(new RecordType("studio"), record.Type);
            Assert.Equal("Remastered", record.Subtitle);
            Assert.Equal(new LanguageCode("en"), record.Language);
            Assert.Equal(new PartialDate(2000, 1, 1), record.ReleaseDate);
            Assert.Equal([new Genre("Rock")], record.Genres);
            Assert.Contains(mainArtistId, record.MainArtistIds);
            Assert.Contains(featArtistId, record.FeatArtistIds);
            Assert.Equal("cover.png", record.CoverUrl);
            Assert.Same(lyrics, record.Lyrics);
            Assert.Equal(TimeSpan.FromSeconds(5), record.VideoToAudioOffset);
        }

        [Fact]
        public void Ctor_WithoutId_CreateNoEmptyGuid()
        {
            Record record = CreateValidRecord();
            Assert.NotEqual(Guid.Empty, record.Id);
        }

        [Fact]
        public void Ctor_DefaultVideoToAudioOffset_IsZero()
        {
            Record record = CreateValidRecord();
            Assert.Equal(TimeSpan.Zero, record.VideoToAudioOffset);
        }

        [Fact]
        public void Ctor_DefaultLyrics_IsNull()
        {
            Assert.Null(CreateValidRecord().Lyrics);
        }

        [Fact]
        public void Ctor_DefaultLanguage_IsNull()
        {
            Assert.Null(CreateValidRecord().Language);
        }

        [Fact]
        public void Ctor_DefaultReleaseDate_IsUnknown()
        {
            Assert.Equal(PartialDate.Unknown, CreateValidRecord().ReleaseDate);
        }

        [Fact]
        public void Ctor_EmptyGuid_ThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
            {
                Record _ = new()
                {
                    Id = Guid.Empty,
                    SongId = Guid.NewGuid(),
                    Duration = TimeSpan.FromMinutes(3),
                    Audio = [MakeAudio(AudioQuality.Medium)]
                };
            });
        }

        [Fact]
        public void Ctor_EmptySongId_ThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
            {
                Record _ = new()
                {
                    SongId = Guid.Empty,
                    Duration = TimeSpan.FromMinutes(3),
                    Audio = [MakeAudio(AudioQuality.Medium)]
                };
            });
        }

        [Fact]
        public void Ctor_ZeroDuration_ThrowArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                Record _ = new()
                {
                    SongId = Guid.NewGuid(),
                    Duration = TimeSpan.Zero,
                    Audio = [MakeAudio(AudioQuality.Medium)]
                };
            });
        }

        [Fact]
        public void Ctor_NegativeDuration_ThrowArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                Record _ = new()
                {
                    SongId = Guid.NewGuid(),
                    Duration = TimeSpan.FromSeconds(-1),
                    Audio = [MakeAudio(AudioQuality.Medium)]
                };
            });
        }

        [Fact]
        public void Ctor_NullAudio_ThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
            {
                Record _ = new()
                {
                    SongId = Guid.NewGuid(),
                    Duration = TimeSpan.FromMinutes(3),
                    Audio = null!
                };
            });
        }

        [Fact]
        public void Ctor_EmptyAudio_ThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
            {
                Record _ = new()
                {
                    SongId = Guid.NewGuid(),
                    Duration = TimeSpan.FromMinutes(3),
                    Audio = []
                };
            });
        }

        [Fact]
        public void Ctor_DuplicateAudioQuality_ThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
            {
                Record _ = new()
                {
                    SongId = Guid.NewGuid(),
                    Duration = TimeSpan.FromMinutes(3),
                    Audio =
                    [
                        MakeAudio(AudioQuality.High, "http://example.com/a.mp3"),
                        MakeAudio(AudioQuality.High, "http://example.com/b.mp3")
                    ]
                };
            });
        }

        [Fact]
        public void Ctor_Audio_ExactDuplicateDeduped_NoThrow()
        {
            Record record = CreateValidRecord(audio:
            [
                MakeAudio(AudioQuality.High, "http://example.com/a.mp3"),
                MakeAudio(AudioQuality.High, "http://example.com/a.mp3")
            ]);
            Assert.Single(record.Audio);
        }

        [Fact]
        public void Ctor_Audio_NullElementsFiltered()
        {
            Record record = CreateValidRecord(audio: [MakeAudio(AudioQuality.Medium), null!]);
            Assert.Single(record.Audio);
        }

        [Fact]
        public void Ctor_Audio_IsSortedByQuality()
        {
            AudioTrack a1 = MakeAudio(AudioQuality.Lossless);
            AudioTrack a2 = MakeAudio(AudioQuality.Low);
            AudioTrack a3 = MakeAudio(AudioQuality.Medium);

            Record record = CreateValidRecord(audio: [a1, a2, a3]);
            IReadOnlyCollection<AudioTrack> expected = [.. new[] { a1, a2, a3 }.OrderBy(x => x.Quality)];

            Assert.Equal(expected, record.Audio);
        }

        [Fact]
        public void Ctor_DuplicateVideoQuality_ThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
            {
                Record _ = new()
                {
                    SongId = Guid.NewGuid(),
                    Duration = TimeSpan.FromMinutes(3),
                    Audio = [MakeAudio(AudioQuality.Medium)],
                    Video =
                    [
                        MakeVideo(VideoQuality.FHD, "http://example.com/a.mp4"),
                        MakeVideo(VideoQuality.FHD, "http://example.com/b.mp4")
                    ]
                };
            });
        }

        [Fact]
        public void Ctor_Video_ExactDuplicateDeduped_NoThrow()
        {
            Record record = CreateValidRecord(video:
            [
                MakeVideo(VideoQuality.HD, "http://example.com/a.mp4"),
                MakeVideo(VideoQuality.HD, "http://example.com/a.mp4")
            ]);
            Assert.Single(record.Video);
        }

        [Fact]
        public void Ctor_Video_IsSortedByQuality()
        {
            VideoTrack v1 = MakeVideo(VideoQuality.FHD);
            VideoTrack v2 = MakeVideo(VideoQuality.MD);
            VideoTrack v3 = MakeVideo(VideoQuality.HD);

            Record record = CreateValidRecord(video: [v1, v2, v3]);
            IReadOnlyCollection<VideoTrack> expected = [.. new[] { v1, v2, v3 }.OrderBy(x => x.Quality)];

            Assert.Equal(expected, record.Video);
        }

        [Fact]
        public void Ctor_Video_NullElementsFiltered()
        {
            Record record = CreateValidRecord(video: [MakeVideo(VideoQuality.FHD), null!]);
            Assert.Single(record.Video);
        }

        [Fact]
        public void Ctor_Video_Null_BecomesEmpty()
        {
            Record record = new()
            {
                SongId = Guid.NewGuid(),
                Duration = TimeSpan.FromMinutes(3),
                Audio = [MakeAudio(AudioQuality.Medium)],
                Video = null!
            };

            Assert.Empty(record.Video);
        }

        [Fact]
        public void Ctor_Subtitle_Trimmed()
        {
            Assert.Equal("Remix 2020", CreateValidRecord(subtitle: "  Remix 2020  ").Subtitle);
        }

        [Fact]
        public void Ctor_Subtitle_Whitespace_BecomesNull()
        {
            Assert.Null(CreateValidRecord(subtitle: "   ").Subtitle);
        }

        [Fact]
        public void Ctor_Subtitle_Null_StaysNull()
        {
            Assert.Null(CreateValidRecord(subtitle: null).Subtitle);
        }

        [Fact]
        public void Ctor_CoverUrl_Trimmed()
        {
            Assert.Equal("cover.png", CreateValidRecord(coverUrl: "  cover.png  ").CoverUrl);
        }

        [Fact]
        public void Ctor_CoverUrl_Whitespace_BecomesNull()
        {
            Assert.Null(CreateValidRecord(coverUrl: "   ").CoverUrl);
        }

        [Fact]
        public void Ctor_Genres_Null_BecomesEmpty()
        {
            Record record = new()
            {
                SongId = Guid.NewGuid(),
                Duration = TimeSpan.FromMinutes(3),
                Audio = [MakeAudio(AudioQuality.Medium)],
                Genres = null!
            };

            Assert.Empty(record.Genres);
        }

        [Fact]
        public void Ctor_Genres_UnknownFiltered()
        {
            Record record = CreateValidRecord(genres: [new Genre("Rock"), Genre.Unknown]);
            Assert.Single(record.Genres);
            Assert.Contains(new Genre("rock"), record.Genres);
        }

        [Fact]
        public void Ctor_Genres_DuplicatesRemoved_CaseInsensitive()
        {
            // Genre.Equals — case-insensitive по Code.
            Record record = CreateValidRecord(genres: [new Genre("Rock"), new Genre("ROCK")]);
            Assert.Single(record.Genres);
        }

        [Fact]
        public void Ctor_MainArtistIds_Null_BecomesEmpty()
        {
            Record record = new()
            {
                SongId = Guid.NewGuid(),
                Duration = TimeSpan.FromMinutes(3),
                Audio = [MakeAudio(AudioQuality.Medium)],
                MainArtistIds = null!
            };

            Assert.Empty(record.MainArtistIds);
        }

        [Fact]
        public void Ctor_MainArtistIds_EmptyGuidsFiltered()
        {
            Guid id = Guid.NewGuid();
            Record record = CreateValidRecord(mainArtistIds: [id, Guid.Empty]);
            Assert.Single(record.MainArtistIds);
            Assert.Contains(id, record.MainArtistIds);
            Assert.DoesNotContain(Guid.Empty, record.MainArtistIds);
        }

        [Fact]
        public void Ctor_MainArtistIds_DuplicatesRemoved()
        {
            Guid id = Guid.NewGuid();
            Record record = CreateValidRecord(mainArtistIds: [id, id]);
            Assert.Single(record.MainArtistIds);
        }

        [Fact]
        public void Ctor_FeatArtistIds_Null_BecomesEmpty()
        {
            Record record = new()
            {
                SongId = Guid.NewGuid(),
                Duration = TimeSpan.FromMinutes(3),
                Audio = [MakeAudio(AudioQuality.Medium)],
                FeatArtistIds = null!
            };

            Assert.Empty(record.FeatArtistIds);
        }

        [Fact]
        public void Ctor_FeatArtistIds_EmptyGuidsFiltered()
        {
            Guid id = Guid.NewGuid();
            Record record = CreateValidRecord(featArtistIds: [id, Guid.Empty]);
            Assert.Single(record.FeatArtistIds);
            Assert.Contains(id, record.FeatArtistIds);
            Assert.DoesNotContain(Guid.Empty, record.FeatArtistIds);
        }

        [Fact]
        public void Ctor_FeatArtistIds_DuplicatesRemoved()
        {
            Guid id = Guid.NewGuid();
            Record record = CreateValidRecord(featArtistIds: [id, id]);
            Assert.Single(record.FeatArtistIds);
        }

        [Fact]
        public void FeatArtistIds_ExcludesMainArtistIds()
        {
            Guid main = Guid.NewGuid();
            Guid feat = Guid.NewGuid();

            Record record = CreateValidRecord(
                mainArtistIds: [main],
                featArtistIds: [main, feat]);

            Assert.Single(record.FeatArtistIds);
            Assert.Contains(feat, record.FeatArtistIds);
            Assert.DoesNotContain(main, record.FeatArtistIds);
        }

        [Fact]
        public void FeatArtistIds_ExcludesAllMainArtistIds_WhenMultiple()
        {
            Guid main1 = Guid.NewGuid();
            Guid main2 = Guid.NewGuid();
            Guid feat = Guid.NewGuid();

            Record record = CreateValidRecord(
                mainArtistIds: [main1, main2],
                featArtistIds: [main1, main2, feat]);

            Assert.Single(record.FeatArtistIds);
            Assert.Contains(feat, record.FeatArtistIds);
        }

        [Fact]
        public void FeatArtistIds_NoMainArtistIds_ReturnsAll()
        {
            Guid feat1 = Guid.NewGuid();
            Guid feat2 = Guid.NewGuid();

            Record record = CreateValidRecord(
                mainArtistIds: [],
                featArtistIds: [feat1, feat2]);

            Assert.Equal(2, record.FeatArtistIds.Count);
        }

        [Fact]
        public void FeatArtistIds_WithoutMainArtists_GetterReturnsSameFieldInstance()
        {
            // MainArtistIds пуст => getter возвращает field напрямую (та же ссылка).
            Record record = CreateValidRecord(featArtistIds: [Guid.NewGuid()]);

            IReadOnlyCollection<Guid> first = record.FeatArtistIds;
            IReadOnlyCollection<Guid> second = record.FeatArtistIds;

            Assert.Same(first, second);
        }

        [Fact]
        public void FeatArtistIds_WithMainArtists_GetterReturnsNewInstanceEachCall()
        {
            // MainArtistIds непуст => getter каждый раз строит новую коллекцию через Except.
            Record record = CreateValidRecord(
                mainArtistIds: [Guid.NewGuid()],
                featArtistIds: [Guid.NewGuid()]);

            IReadOnlyCollection<Guid> first = record.FeatArtistIds;
            IReadOnlyCollection<Guid> second = record.FeatArtistIds;

            Assert.NotSame(first, second);
            Assert.Equal(first, second);
        }

        [Fact]
        public void Lyrics_Set_Retrievable()
        {
            Lyrics lyrics = new(LyricsType.WordSynced, "http://example.com/kar");
            Record record = CreateValidRecord(lyrics: lyrics);

            Assert.Same(lyrics, record.Lyrics);
            Assert.Equal(LyricsType.WordSynced, record.Lyrics!.Type);
            Assert.Equal("http://example.com/kar", record.Lyrics.Url);
        }

        [Fact]
        public void Equals_SameId_True()
        {
            Guid id = Guid.NewGuid();
            Record a = CreateValidRecord(id: id);
            Record b = CreateValidRecord(id: id);

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentId_False()
        {
            Record a = CreateValidRecord();
            Record b = CreateValidRecord();

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_SameIdDifferentData_True()
        {
            // Equals сравнивает ТОЛЬКО Id
            Guid id = Guid.NewGuid();
            Record a = CreateValidRecord(id: id, subtitle: "Studio", duration: TimeSpan.FromMinutes(3));
            Record b = CreateValidRecord(id: id, subtitle: "Live", duration: TimeSpan.FromMinutes(9));

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_Null_False()
        {
            Assert.False(CreateValidRecord().Equals(null));
        }

        [Fact]
        public void Equals_SameReference_True()
        {
            Record a = CreateValidRecord();
            Assert.True(a.Equals(a));
        }

        [Fact]
        public void ObjectEquals_SameId_True()
        {
            Guid id = Guid.NewGuid();
            Record a = CreateValidRecord(id: id);
            Record b = CreateValidRecord(id: id);

            Assert.True(Equals(a, b));
            Assert.True(Equals(b, a));
        }

        [Fact]
        public void ObjectEquals_DifferentId_False()
        {
            Record a = CreateValidRecord();
            Record b = CreateValidRecord();

            Assert.False(Equals(a, b));
            Assert.False(Equals(b, a));
        }

        [Fact]
        public void ObjectEquals_SameIdDifferentData_True()
        {
            Guid id = Guid.NewGuid();
            Record a = CreateValidRecord(id: id, subtitle: "Studio");
            Record b = CreateValidRecord(id: id, subtitle: "Live");

            Assert.True(Equals(a, b));
            Assert.True(Equals(b, a));
        }

        [Fact]
        public void ObjectEquals_Null_False()
        {
            Record a = CreateValidRecord();

            Assert.False(Equals(a, null));
            Assert.False(Equals(null, a));
        }

        [Fact]
        public void ObjectEquals_SameReference_True()
        {
            Record a = CreateValidRecord();
            Assert.True(Equals(a, a));
        }

        [Fact]
        public void OperatorEq_MatchesEquals()
        {
            Guid id = Guid.NewGuid();
            Record a = CreateValidRecord(id: id);
            Record b = CreateValidRecord(id: id);

            Assert.True(a == b);
            Assert.False(a != b);
        }

        [Fact]
        public void OperatorEq_DifferentId_ReturnsFalse()
        {
            Record a = CreateValidRecord();
            Record b = CreateValidRecord();

            Assert.False(a == b);
            Assert.True(a != b);
        }

        [Fact]
        public void OperatorEq_BothNull_True()
        {
            Record? a = null;
            Record? b = null;

            Assert.True(a == b);
            Assert.False(a != b);
        }

        [Fact]
        public void GetHashCode_EqualId_SameHash()
        {
            Guid id = Guid.NewGuid();
            Record a = CreateValidRecord(id: id, subtitle: "Studio");
            Record b = CreateValidRecord(id: id, subtitle: "Live");

            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentId_DifferentHash()
        {
            Record a = CreateValidRecord(id: new Guid(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1));
            Record b = CreateValidRecord(id: new Guid(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2));

            Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_IsStable()
        {
            Record a = CreateValidRecord();

            Assert.Equal(a.GetHashCode(), a.GetHashCode());
        }

        [Fact]
        public void ToString_NoSubtitle_ReturnsType()
        {
            Record record = CreateValidRecord(type: new RecordType("studio"), subtitle: null);

            Assert.Equal("studio", record.ToString());
        }

        [Fact]
        public void ToString_WithSubtitle_IncludesSubtitle()
        {
            Record record = CreateValidRecord(type: new RecordType("studio"), subtitle: "Remix 2020");

            Assert.Equal("studio (Remix 2020)", record.ToString());
        }
    }
}
