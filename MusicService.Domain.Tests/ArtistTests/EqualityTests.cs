using MusicService.Domain;

namespace MusicService.DomainTests.ArtistTests
{
    public class EqualityTests
    {
        [Fact]
        public void Equals_SameId_True()
        {
            var id = Guid.NewGuid();
            var a = new Artist { Id = id, Name = "Queen", Type = new ArtistType("band") };
            var b = new Artist { Id = id, Name = "Queen", Type = new ArtistType("band") };

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentId_False()
        {
            var a = new Artist { Name = "Queen", Type = new ArtistType("band") };
            var b = new Artist { Name = "Queen", Type = new ArtistType("band") };

            Assert.False(a.Equals(b));
        }

        [Fact]
        public void Equals_SameIdDifferentData_True()
        {
            // Equals сравнивает ТОЛЬКО Id
            var id = Guid.NewGuid();
            var a = new Artist { Id = id, Name = "Queen", Type = new ArtistType("band") };
            var b = new Artist { Id = id, Name = "Freddie", Type = new ArtistType("person") };

            Assert.True(a.Equals(b));
        }

        [Fact]
        public void Equals_Null_False()
        {
            var a = new Artist { Name = "Queen", Type = new ArtistType("band") };
            Assert.False(a.Equals((Artist?)null));
        }

        [Fact]
        public void OperatorEq_MatchesEquals()
        {
            var id = Guid.NewGuid();
            var a = new Artist { Id = id, Name = "Queen", Type = new ArtistType("band") };
            var b = new Artist { Id = id, Name = "Queen", Type = new ArtistType("band") };

            Assert.True(a == b);
            Assert.False(a != b);
        }

        [Fact]
        public void GetHashCode_EqualObjects_SameHash()
        {
            var id = Guid.NewGuid();
            var a = new Artist { Id = id, Name = "Queen", Type = new ArtistType("band") };
            var b = new Artist { Id = id, Name = "Queen", Type = new ArtistType("band") };

            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }
    }
}
