using MusicService.Domain;

namespace MusicService.DomainTests.ArtistTests
{
    public class ConstructionTests
    {
        // ------------------------------------------------------------------
        // Валидное создание
        // ------------------------------------------------------------------

        [Fact]
        public void Ctor_ValidMinimalData_CreatesArtist()
        {
            var artist = new Artist
            {
                Name = "Freddie Mercury",
                Type = new ArtistType("person")
            };

            Assert.NotEqual(Guid.Empty, artist.Id);
            Assert.Equal("Freddie Mercury", artist.Name);
            Assert.Equal("Freddie Mercury", artist.SortName); // fallback на Name
            Assert.Equal("person", artist.Type.Code);
            Assert.Null(artist.Description);
            Assert.Null(artist.PhotoUrl);
            Assert.Empty(artist.Genres);
            Assert.Null(artist.Country);
            Assert.Equal(PartialDate.Unknown, artist.BeginDate);
            Assert.Equal(PartialDate.Unknown, artist.EndDate);
        }

        // ------------------------------------------------------------------
        // Id
        // ------------------------------------------------------------------

        [Fact]
        public void Id_Default_GeneratesNewGuid()
        {
            var artist = new Artist { Name = "A", Type = new ArtistType("person") };
            Assert.NotEqual(Guid.Empty, artist.Id);
        }

        [Fact]
        public void Id_CanBeSet()
        {
            var id = Guid.NewGuid();
            var artist = new Artist { Id = id, Name = "A", Type = new ArtistType("person") };
            Assert.Equal(id, artist.Id);
        }

        [Fact]
        public void Id_Empty_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Artist
            {
                Id = Guid.Empty,
                Name = "A",
                Type = new ArtistType("person")
            });
        }

        // ------------------------------------------------------------------
        // Name (required)
        // ------------------------------------------------------------------

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Name_EmptyOrWhitespace_ThrowsArgumentException(string? name)
        {
            Assert.Throws<ArgumentException>(() => new Artist
            {
                Name = name!,
                Type = new ArtistType("person")
            });
        }

        [Fact]
        public void Name_TrimsValue()
        {
            var artist = new Artist { Name = "  Queen  ", Type = new ArtistType("band") };
            Assert.Equal("Queen", artist.Name);
        }

        // ------------------------------------------------------------------
        // Type (required)
        // ------------------------------------------------------------------

        [Fact]
        public void Type_Null_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new Artist
            {
                Name = "Queen",
                Type = null!
            });
        }

        // ------------------------------------------------------------------
        // SortName (fallback на Name)
        // ------------------------------------------------------------------

        [Fact]
        public void SortName_DefaultsToName()
        {
            var artist = new Artist { Name = "Queen", Type = new ArtistType("band") };
            Assert.Equal("Queen", artist.SortName);
        }

        [Fact]
        public void SortName_CanBeSet()
        {
            var artist = new Artist
            {
                Name = "The Beatles",
                SortName = "Beatles, The",
                Type = new ArtistType("band")
            };
            Assert.Equal("Beatles, The", artist.SortName);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void SortName_EmptyOrWhitespace_BecomesNullFallbackToName(string? sortName)
        {
            var artist = new Artist
            {
                Name = "Queen",
                SortName = sortName!,
                Type = new ArtistType("band")
            };

            // Если SortName пуст, геттер возвращает Name
            Assert.Equal("Queen", artist.SortName);
        }

        [Fact]
        public void SortName_TrimsValue()
        {
            var artist = new Artist
            {
                Name = "Queen",
                SortName = "  Queen  ",
                Type = new ArtistType("band")
            };
            Assert.Equal("Queen", artist.SortName);
        }

        // ------------------------------------------------------------------
        // Description / PhotoUrl (Trim или null)
        // ------------------------------------------------------------------

        [Theory]
        [InlineData(" Bio ", "Bio")]
        [InlineData("Bio", "Bio")]
        public void Description_TrimsValue(string input, string expected)
        {
            var artist = new Artist
            {
                Name = "A",
                Type = new ArtistType("person"),
                Description = input
            };
            Assert.Equal(expected, artist.Description);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Description_EmptyOrWhitespace_BecomesNull(string? input)
        {
            var artist = new Artist
            {
                Name = "A",
                Type = new ArtistType("person"),
                Description = input
            };
            Assert.Null(artist.Description);
        }

        [Theory]
        [InlineData(" url ", "url")]
        public void PhotoUrl_TrimsValue(string input, string expected)
        {
            var artist = new Artist
            {
                Name = "A",
                Type = new ArtistType("person"),
                PhotoUrl = input
            };
            Assert.Equal(expected, artist.PhotoUrl);
        }

        // ------------------------------------------------------------------
        // Genres (Distinct, без null)
        // ------------------------------------------------------------------

        [Fact]
        public void Genres_RemovesNullsAndDuplicates()
        {
            var rock = new Genre("rock");
            var rock2 = new Genre("ROCK");
            var pop = new Genre("pop");

            var artist = new Artist
            {
                Name = "A",
                Type = new ArtistType("person"),
                Genres = [rock, null!, rock2, pop]
            };

            Assert.Equal(2, artist.Genres.Count);
            Assert.Contains(artist.Genres, g => g.Code == "rock");
            Assert.Contains(artist.Genres, g => g.Code == "pop");
        }

        // ------------------------------------------------------------------
        // BeginDate / EndDate (валидация взаимного порядка)
        // ------------------------------------------------------------------

        [Fact]
        public void BeginDate_AfterEndDate_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Artist
            {
                Name = "A",
                Type = new ArtistType("person"),
                BeginDate = new PartialDate(2000),
                EndDate = new PartialDate(1990)
            });
        }

        [Fact]
        public void EndDate_BeforeBeginDate_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Artist
            {
                Name = "A",
                Type = new ArtistType("person"),
                BeginDate = new PartialDate(2000),
                EndDate = new PartialDate(1990)
            });
        }

        [Fact]
        public void BeginDate_And_EndDate_ValidRange_SetsValues()
        {
            var artist = new Artist
            {
                Name = "A",
                Type = new ArtistType("person"),
                BeginDate = new PartialDate(1950),
                EndDate = new PartialDate(2000)
            };

            Assert.Equal(new PartialDate(1950), artist.BeginDate);
            Assert.Equal(new PartialDate(2000), artist.EndDate);
        }
    }
}
