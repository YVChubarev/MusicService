using MusicService.Domain;
using MusicService.DomainTests.RecordTests;

namespace MusicService.DomainTests.SongTests
{
    public class EqualityTests
    {
        [Fact]
        public void Equals_SameId_True()
        {
            var id = Guid.NewGuid();
            var a = new Song { Id = id, Title = "A", Records = [TestData.CreateMinimalRecord()] };
            var b = new Song { Id = id, Title = "B", Records = [TestData.CreateMinimalRecord()] };

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentId_False()
        {
            var a = new Song { Title = "A", Records = [TestData.CreateMinimalRecord()] };
            var b = new Song { Title = "A", Records = [TestData.CreateMinimalRecord()] };

            Assert.False(a.Equals(b));
        }

        [Fact]
        public void Equals_Null_False()
        {
            var a = new Song { Title = "A", Records = [TestData.CreateMinimalRecord()] };
            Assert.False(a.Equals((Song?)null));
        }

        [Fact]
        public void OperatorEq_MatchesEquals()
        {
            var id = Guid.NewGuid();
            var a = new Song { Id = id, Title = "A", Records = [TestData.CreateMinimalRecord()] };
            var b = new Song { Id = id, Title = "A", Records = [TestData.CreateMinimalRecord()] };

            Assert.True(a == b);
            Assert.False(a != b);
        }

        [Fact]
        public void GetHashCode_EqualObjects_SameHash()
        {
            var id = Guid.NewGuid();
            var a = new Song { Id = id, Title = "A", Records = [TestData.CreateMinimalRecord()] };
            var b = new Song { Id = id, Title = "A", Records = [TestData.CreateMinimalRecord()] };

            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }
    }
}
