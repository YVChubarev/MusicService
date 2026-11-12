using MusicService.Domain;
using MusicService.DomainTests.RecordTests;
using Record = MusicService.Domain.Record;

namespace MusicService.DomainTests.SongTests
{
    public class ConstructionTests
    {
        // ------------------------------------------------------------------
        // Валидное создание
        // ------------------------------------------------------------------

        [Fact]
        public void Ctor_ValidMinimalData_CreatesSong()
        {
            var record = TestData.CreateMinimalRecord();
            var song = new Song
            {
                Title = "Bohemian Rhapsody",
                Records = [record]
            };

            Assert.NotEqual(Guid.Empty, song.Id);
            Assert.Equal("Bohemian Rhapsody", song.Title);
            Assert.Single(song.Records);
            Assert.Same(record, song.Records.First());
            Assert.Empty(song.MainArtists);
            Assert.Empty(song.Composers);
            Assert.Empty(song.Authors);
            Assert.Empty(song.Genres);
            Assert.Equal(PartialDate.Unknown, song.ReleaseDate);
        }

        // ------------------------------------------------------------------
        // Id
        // ------------------------------------------------------------------

        [Fact]
        public void Id_Default_GeneratesNewGuid()
        {
            var song = new Song { Title = "A", Records = [TestData.CreateMinimalRecord()] };
            Assert.NotEqual(Guid.Empty, song.Id);
        }

        [Fact]
        public void Id_CanBeSet()
        {
            var id = Guid.NewGuid();
            var song = new Song { Id = id, Title = "A", Records = [TestData.CreateMinimalRecord()] };
            Assert.Equal(id, song.Id);
        }

        [Fact]
        public void Id_Empty_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Song
            {
                Id = Guid.Empty,
                Title = "A",
                Records = [TestData.CreateMinimalRecord()]
            });
        }

        // ------------------------------------------------------------------
        // Title (required)
        // ------------------------------------------------------------------

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Title_EmptyOrWhitespace_ThrowsArgumentException(string? title)
        {
            Assert.Throws<ArgumentException>(() => new Song
            {
                Title = title!,
                Records = [TestData.CreateMinimalRecord()]
            });
        }

        [Fact]
        public void Title_TrimsValue()
        {
            var song = new Song
            {
                Title = "  Bohemian Rhapsody  ",
                Records = [TestData.CreateMinimalRecord()]
            };
            Assert.Equal("Bohemian Rhapsody", song.Title);
        }

        // ------------------------------------------------------------------
        // Records (required)
        // ------------------------------------------------------------------

        [Fact]
        public void Records_Null_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new Song { Title = "A", Records = null! });
        }

        [Fact]
        public void Records_Empty_ThrowsArgumentException()
        {
            var ex = Assert.Throws<ArgumentException>(() => new Song { Title = "A", Records = [] });
            Assert.Contains("Records collection can`t be empty", ex.Message);
        }

        [Fact]
        public void Records_ContainsNullAndDuplicates_IsFiltered()
        {
            var r1 = TestData.CreateMinimalRecord();
            // Создаем дубликат по Id
            var r1Dup = new Record { Id = r1.Id, Audio = [TestData.CreateTrack()] };
            var r2 = new Record { Audio = [TestData.CreateTrack()] };

            var song = new Song { Title = "A", Records = [r1, null!, r1Dup, r2] };

            Assert.Equal(2, song.Records.Count);
        }

        // ------------------------------------------------------------------
        // Коллекции артистов и жанров (Distinct, без null)
        // ------------------------------------------------------------------

        [Fact]
        public void Collections_RemoveNullsAndDuplicates()
        {
            var artist1 = TestData.CreateArtist("Artist 1");
            var artist1Dup = new Artist { Id = artist1.Id, Name = "Artist 1", Type = new ArtistType("person") };
            var artist2 = TestData.CreateArtist("Artist 2");

            var genre1 = TestData.CreateGenre("rock");
            var genre1Dup = TestData.CreateGenre("ROCK");
            var genre2 = TestData.CreateGenre("pop");

            var song = new Song
            {
                Title = "A",
                Records = [TestData.CreateMinimalRecord()],
                MainArtists = [artist1, null!, artist1Dup, artist2],
                Composers = [artist1, null!, artist1Dup],
                Authors = [artist2, null!, artist1Dup],
                Genres = [genre1, null!, genre1Dup, genre2]
            };

            Assert.Equal(2, song.MainArtists.Count);
            Assert.Single(song.Composers);
            Assert.Equal(2, song.Authors.Count); // artist2 и artist1Dup (который равен artist1)
            Assert.Equal(2, song.Genres.Count);
        }
    }
}
