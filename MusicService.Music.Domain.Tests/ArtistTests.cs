namespace MusicService.Music.Domain.Tests
{
    public class ArtistTests
    {
        [Fact]
        public void Ctor_ValidParams_CreatesArtist()
        {
            Artist artist = new()
            {
                Id = new(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1),
                Name = "Freddie Mercury",
                SortName = "Mercury",
                Description = "Description",
                PhotoUrl = "photo.png",
                Type = new("person"),
                Genres = [new("Rock")],
                Country = new("us"),
                BeginDate = new(1999, 1, 10),
                EndDate = new(2010, 3, 20)
            };
            Assert.Equal(new(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1), artist.Id);
            Assert.Equal("Freddie Mercury", artist.Name);
            Assert.Equal("Mercury", artist.SortName);
            Assert.Equal("Description", artist.Description);
            Assert.Equal("photo.png", artist.PhotoUrl);
            Assert.Equal(new("person"), artist.Type);
            Assert.Equal([new("Rock")], artist.Genres);
            Assert.Equal(new("us"), artist.Country);
            Assert.Equal(new(1999, 1, 10), artist.BeginDate);
            Assert.Equal(new(2010, 3, 20), artist.EndDate);
        }

        [Fact]
        public void Ctor_WithoutId_CreateNoEmptyGuid()
        {
            Artist artist = new()
            {
                Name = "Freddie Mercury"
            };
            Assert.NotEqual(Guid.Empty, artist.Id);
        }

        [Fact]
        public void Ctor_EmptyGuid_ThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
            {
                Artist _ = new()
                {
                    Id = Guid.Empty,
                    Name = "Freddie Mercury"
                };
            });
        }

        [Fact]
        public void Ctor_EmptyName_ThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
            {
                Artist _ = new()
                {
                    Name = " "
                };
            });
        }

        [Fact]
        public void Ctor_BeginDateMoreThenEndDate_ThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(static () =>
            {
                _ = new Artist
                {
                    Name = "Freddie Mercury",
                    BeginDate = new(2010),
                    EndDate = new(2000),
                };
            });
        }

        [Fact]
        public void Ctor_EndDateLessThenBeginDate_ThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(static () =>
            {
                Artist _ = new()
                {
                    Name = "Freddie Mercury",
                    EndDate = new(2000),
                    BeginDate = new(2010),
                };
            });
        }

        [Fact]
        public void Equals_SameId_True()
        {
            var id = Guid.NewGuid();
            Artist a = new() { Id = id, Name = "Queen" };
            Artist b = new() { Id = id, Name = "Queen" };

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentId_False()
        {
            Artist a = new() { Name = "Queen" };
            Artist b = new() { Name = "Queen" };

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_SameIdDifferentData_True()
        {
            Guid id = Guid.NewGuid();
            Artist a = new() { Id = id, Name = "Queen" };
            Artist b = new() { Id = id, Name = "Freddie" };

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_Null_False()
        {
            Artist a = new() { Name = "Queen" };

            Assert.False(a.Equals(null));
        }

        [Fact]
        public void Equals_SameReference_True()
        {
            Artist a = new() { Name = "Queen" };

            Assert.True(a.Equals(a));
        }

        [Fact]
        public void ObjectEquals_SameId_True()
        {
            Guid id = Guid.NewGuid();
            Artist a = new() { Id = id, Name = "Queen" };
            Artist b = new() { Id = id, Name = "Queen" };

            Assert.True(Equals(a, b));
            Assert.True(Equals(b, a));
        }

        [Fact]
        public void ObjectEquals_DifferentId_False()
        {
            Artist a = new() { Name = "Queen" };
            Artist b = new() { Name = "Queen" };

            Assert.False(Equals(a, b));
            Assert.False(Equals(b, a));
        }

        [Fact]
        public void ObjectEquals_SameIdDifferentData_True()
        {
            Guid id = Guid.NewGuid();
            Artist a = new() { Id = id, Name = "Queen" };
            Artist b = new() { Id = id, Name = "Freddie" };

            Assert.True(Equals(a, b));
            Assert.True(Equals(b, a));
        }

        [Fact]
        public void ObjectEquals_Null_False()
        {
            Artist a = new() { Name = "Queen" };

            Assert.False(Equals(a, null));
            Assert.False(Equals(null, a));
        }

        [Fact]
        public void ObjectEquals_SameReference_True()
        {
            Artist a = new() { Name = "Queen" };

            Assert.True(Equals(a, a));
        }

        [Fact]
        public void OperatorEq_MatchesEquals()
        {
            Guid id = Guid.NewGuid();
            Artist a = new() { Id = id, Name = "Queen" };
            Artist b = new() { Id = id, Name = "Queen" };

            Assert.True(a == b);
            Assert.False(a != b);
        }

        [Fact]
        public void GetHashCode_EqualId_SameHash()
        {
            Guid id = Guid.NewGuid();
            Artist a = new() { Id = id, Name = "Queen" };
            Artist b = new() { Id = id, Name = "Freddie Mercury" };

            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentId_DifferentHash()
        {
            Artist a = new() { Name = "Queen" };
            Artist b = new() { Name = "Queen" };

            Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_IsStable()
        {
            Artist a = new() { Name = "Queen" };

            Assert.Equal(a.GetHashCode(), a.GetHashCode());
        }

        [Fact]
        public void ToString_ReturnName()
        {
            Artist artist = new() { Name = "Freddie Mercury" };

            Assert.Equal("Freddie Mercury", artist.ToString());
        }
    }
}
