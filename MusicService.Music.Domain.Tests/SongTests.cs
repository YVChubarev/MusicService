namespace MusicService.Music.Domain.Tests
{
    public class SongTests
    {
        private static Song CreateValidSong(
            Guid? id = null,
            string title = "Bohemian Rhapsody",
            IReadOnlyCollection<Guid>? mainArtistIds = null,
            IReadOnlyCollection<Guid>? composerIds = null,
            IReadOnlyCollection<Guid>? authorIds = null,
            IReadOnlyCollection<Genre>? genres = null,
            PartialDate? releaseDate = null)
        {
            return new()
            {
                Id = id ?? Guid.NewGuid(),
                Title = title,
                MainArtistIds = mainArtistIds ?? [],
                ComposerIds = composerIds ?? [],
                AuthorIds = authorIds ?? [],
                Genres = genres ?? [],
                ReleaseDate = releaseDate ?? PartialDate.Unknown
            };
        }

        [Fact]
        public void Ctor_ValidParams_CreatesSong()
        {
            var id = new Guid(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1);
            var mainArtist = Guid.NewGuid();
            var composer = Guid.NewGuid();
            var author = Guid.NewGuid();

            Song song = new()
            {
                Id = id,
                Title = "Bohemian Rhapsody",
                MainArtistIds = [mainArtist],
                ComposerIds = [composer],
                AuthorIds = [author],
                Genres = [new Genre("Rock")],
                ReleaseDate = new PartialDate(1975, 10, 31)
            };

            Assert.Equal(id, song.Id);
            Assert.Equal("Bohemian Rhapsody", song.Title);
            Assert.Contains(mainArtist, song.MainArtistIds);
            Assert.Contains(composer, song.ComposerIds);
            Assert.Contains(author, song.AuthorIds);
            Assert.Equal([new Genre("Rock")], song.Genres);
            Assert.Equal(new PartialDate(1975, 10, 31), song.ReleaseDate);
        }

        [Fact]
        public void Ctor_WithoutId_CreateNoEmptyGuid()
        {
            Song song = CreateValidSong();
            Assert.NotEqual(Guid.Empty, song.Id);
        }

        [Fact]
        public void Ctor_DefaultReleaseDate_IsUnknown()
        {
            Assert.Equal(PartialDate.Unknown, CreateValidSong().ReleaseDate);
        }

        [Fact]
        public void Ctor_DefaultCollections_AreEmpty()
        {
            Song song = new() { Title = "Bohemian Rhapsody" };

            Assert.Empty(song.MainArtistIds);
            Assert.Empty(song.ComposerIds);
            Assert.Empty(song.AuthorIds);
            Assert.Empty(song.Genres);
        }

        [Fact]
        public void Ctor_EmptyGuid_ThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
            {
                Song _ = new()
                {
                    Id = Guid.Empty,
                    Title = "Bohemian Rhapsody"
                };
            });
        }

        [Fact]
        public void Ctor_EmptyTitle_ThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
            {
                Song _ = new() { Title = "" };
            });
        }

        [Fact]
        public void Ctor_WhitespaceTitle_ThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
            {
                Song _ = new() { Title = "   " };
            });
        }

        [Fact]
        public void Ctor_NullTitle_ThrowArgumentException()
        {
            // string.IsNullOrWhiteSpace(null) == true -> ArgumentException (не NRE).
            Assert.Throws<ArgumentException>(() =>
            {
                Song _ = new() { Title = null! };
            });
        }

        [Fact]
        public void Ctor_Title_Trimmed()
        {
            var song = new Song { Title = "  Bohemian Rhapsody  " };
            Assert.Equal("Bohemian Rhapsody", song.Title);
        }

        public static TheoryData<string> GuidCollectionNames =>
        [
            nameof(Song.MainArtistIds),
            nameof(Song.ComposerIds),
            nameof(Song.AuthorIds)
        ];

        private static IReadOnlyCollection<Guid> GetGuidCollection(Song song, string propertyName) => propertyName switch
        {
            nameof(Song.MainArtistIds) => song.MainArtistIds,
            nameof(Song.ComposerIds) => song.ComposerIds,
            nameof(Song.AuthorIds) => song.AuthorIds,
            _ => throw new ArgumentOutOfRangeException(nameof(propertyName))
        };

        private static Song SetGuidCollection(Song song, string propertyName, IReadOnlyCollection<Guid>? value)
            => propertyName switch
            {
                nameof(Song.MainArtistIds) => new Song
                {
                    Id = song.Id,
                    Title = song.Title,
                    MainArtistIds = value!,
                    ComposerIds = song.ComposerIds,
                    AuthorIds = song.AuthorIds,
                    Genres = song.Genres,
                    ReleaseDate = song.ReleaseDate
                },
                nameof(Song.ComposerIds) => new Song
                {
                    Id = song.Id,
                    Title = song.Title,
                    MainArtistIds = song.MainArtistIds,
                    ComposerIds = value!,
                    AuthorIds = song.AuthorIds,
                    Genres = song.Genres,
                    ReleaseDate = song.ReleaseDate
                },
                nameof(Song.AuthorIds) => new Song
                {
                    Id = song.Id,
                    Title = song.Title,
                    MainArtistIds = song.MainArtistIds,
                    ComposerIds = song.ComposerIds,
                    AuthorIds = value!,
                    Genres = song.Genres,
                    ReleaseDate = song.ReleaseDate
                },
                _ => throw new ArgumentOutOfRangeException(nameof(propertyName))
            };

        [Theory]
        [MemberData(nameof(GuidCollectionNames))]
        public void Ctor_GuidCollection_Null_BecomesEmpty(string propertyName)
        {
            var song = SetGuidCollection(CreateValidSong(), propertyName, null);
            Assert.Empty(GetGuidCollection(song, propertyName));
        }

        [Theory]
        [MemberData(nameof(GuidCollectionNames))]
        public void Ctor_GuidCollection_EmptyGuidsFiltered(string propertyName)
        {
            var id = Guid.NewGuid();
            var song = SetGuidCollection(CreateValidSong(), propertyName, [id, Guid.Empty]);

            var collection = GetGuidCollection(song, propertyName);
            Assert.Single(collection);
            Assert.Contains(id, collection);
            Assert.DoesNotContain(Guid.Empty, collection);
        }

        [Theory]
        [MemberData(nameof(GuidCollectionNames))]
        public void Ctor_GuidCollection_DuplicatesRemoved(string propertyName)
        {
            var id = Guid.NewGuid();
            var song = SetGuidCollection(CreateValidSong(), propertyName, [id, id, id]);

            Assert.Single(GetGuidCollection(song, propertyName));
        }

        [Theory]
        [MemberData(nameof(GuidCollectionNames))]
        public void Ctor_GuidCollection_AllEmpty_BecomesEmpty(string propertyName)
        {
            var song = SetGuidCollection(CreateValidSong(), propertyName, [Guid.Empty, Guid.Empty]);
            Assert.Empty(GetGuidCollection(song, propertyName));
        }

        [Fact]
        public void Ctor_Genres_Null_BecomesEmpty()
        {
            var song = new Song
            {
                Title = "Bohemian Rhapsody",
                Genres = null!
            };

            Assert.Empty(song.Genres);
        }

        [Fact]
        public void Ctor_Genres_UnknownFiltered()
        {
            var song = CreateValidSong(genres: [new Genre("Rock"), Genre.Unknown]);
            Assert.Single(song.Genres);
            Assert.Contains(new Genre("rock"), song.Genres);
        }

        [Fact]
        public void Ctor_Genres_DuplicatesRemoved_CaseInsensitive()
        {
            // Genre.Equals — case-insensitive по Code.
            var song = CreateValidSong(genres: [new Genre("Rock"), new Genre("ROCK")]);
            Assert.Single(song.Genres);
        }

        [Fact]
        public void Ctor_Genres_OnlyUnknown_BecomesEmpty()
        {
            var song = CreateValidSong(genres: [Genre.Unknown]);
            Assert.Empty(song.Genres);
        }

        [Fact]
        public void ReleaseDate_FullDate_Stored()
        {
            var song = CreateValidSong(releaseDate: new PartialDate(1975, 10, 31));
            Assert.Equal(new PartialDate(1975, 10, 31), song.ReleaseDate);
        }

        [Fact]
        public void ReleaseDate_YearOnly_Stored()
        {
            var song = CreateValidSong(releaseDate: new PartialDate(1975));
            Assert.Equal(new PartialDate(1975), song.ReleaseDate);
            Assert.False(song.ReleaseDate.HasMonth);
            Assert.False(song.ReleaseDate.HasDay);
        }

        [Fact]
        public void Equals_SameId_True()
        {
            var id = Guid.NewGuid();
            var a = CreateValidSong(id: id);
            var b = CreateValidSong(id: id);

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentId_False()
        {
            var a = CreateValidSong();
            var b = CreateValidSong();

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_SameIdDifferentData_True()
        {
            // Equals сравнивает ТОЛЬКО Id
            var id = Guid.NewGuid();
            var a = CreateValidSong(id: id, title: "Bohemian Rhapsody");
            var b = CreateValidSong(id: id, title: "Killer Queen");

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_Null_False()
        {
            Assert.False(CreateValidSong().Equals(null));
        }

        [Fact]
        public void Equals_SameReference_True()
        {
            var a = CreateValidSong();
            Assert.True(a.Equals(a));
        }

        [Fact]
        public void ObjectEquals_SameId_True()
        {
            var id = Guid.NewGuid();
            var a = CreateValidSong(id: id);
            var b = CreateValidSong(id: id);

            Assert.True(Equals(a, b));
            Assert.True(Equals(b, a));
        }

        [Fact]
        public void ObjectEquals_DifferentId_False()
        {
            var a = CreateValidSong();
            var b = CreateValidSong();

            Assert.False(Equals(a, b));
            Assert.False(Equals(b, a));
        }

        [Fact]
        public void ObjectEquals_SameIdDifferentData_True()
        {
            var id = Guid.NewGuid();
            var a = CreateValidSong(id: id, title: "Bohemian Rhapsody");
            var b = CreateValidSong(id: id, title: "Killer Queen");

            Assert.True(Equals(a, b));
            Assert.True(Equals(b, a));
        }

        [Fact]
        public void ObjectEquals_Null_False()
        {
            var a = CreateValidSong();

            Assert.False(Equals(a, null));
            Assert.False(Equals(null, a));
        }

        [Fact]
        public void ObjectEquals_SameReference_True()
        {
            var a = CreateValidSong();
            Assert.True(Equals(a, a));
        }

        [Fact]
        public void ObjectEquals_DifferentType_False()
        {
            // Song vs не-Song — false, без исключения.
            var song = CreateValidSong();
            Assert.False(song.Equals("Bohemian Rhapsody"));
            Assert.False(song.Equals(42));
        }

        [Fact]
        public void OperatorEq_MatchesEquals()
        {
            var id = Guid.NewGuid();
            var a = CreateValidSong(id: id);
            var b = CreateValidSong(id: id);

            Assert.True(a == b);
            Assert.False(a != b);
        }

        [Fact]
        public void OperatorEq_DifferentId_ReturnsFalse()
        {
            var a = CreateValidSong();
            var b = CreateValidSong();

            Assert.False(a == b);
            Assert.True(a != b);
        }

        [Fact]
        public void OperatorEq_BothNull_True()
        {
            Song? a = null;
            Song? b = null;

            Assert.True(a == b);
            Assert.False(a != b);
        }

        [Fact]
        public void OperatorEq_OneNull_False()
        {
            var a = CreateValidSong();
            Song? b = null;

            Assert.False(a == b);
            Assert.False(b == a);
            Assert.True(a != b);
            Assert.True(b != a);
        }

        [Fact]
        public void GetHashCode_EqualId_SameHash()
        {
            var id = Guid.NewGuid();
            var a = CreateValidSong(id: id, title: "Bohemian Rhapsody");
            var b = CreateValidSong(id: id, title: "Killer Queen");

            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentId_DifferentHash()
        {
            var a = CreateValidSong(id: new Guid(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1));
            var b = CreateValidSong(id: new Guid(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2));

            Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_IsStable()
        {
            var a = CreateValidSong();
            Assert.Equal(a.GetHashCode(), a.GetHashCode());
        }

        [Fact]
        public void ToString_ReturnsTitle()
        {
            var song = CreateValidSong(title: "Bohemian Rhapsody");
            Assert.Equal("Bohemian Rhapsody", song.ToString());
        }
    }
}
