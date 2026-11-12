using MusicService.Domain;
using Record = MusicService.Domain.Record;

namespace MusicService.DomainTests.RecordTests
{
    public class EqualityTests
    {
        [Fact]
        public void Equals_SameId_True()
        {
            var id = Guid.NewGuid();
            var a = new Record { Id = id, Audio = [TestData.CreateTrack("url1")] };
            var b = new Record { Id = id, Audio = [TestData.CreateTrack("url2")] };

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_DifferentId_False()
        {
            var a = new Record { Audio = [TestData.CreateTrack()] };
            var b = new Record { Audio = [TestData.CreateTrack()] };

            Assert.False(a.Equals(b));
        }

        [Fact]
        public void Equals_Null_False()
        {
            var a = new Record { Audio = [TestData.CreateTrack()] };
            Assert.False(a.Equals((Record?)null));
        }

        [Fact]
        public void OperatorEq_MatchesEquals()
        {
            var id = Guid.NewGuid();
            var a = new Record { Id = id, Audio = [TestData.CreateTrack()] };
            var b = new Record { Id = id, Audio = [TestData.CreateTrack()] };

            Assert.True(a == b);
            Assert.False(a != b);
        }

        [Fact]
        public void GetHashCode_EqualObjects_SameHash()
        {
            var id = Guid.NewGuid();
            var a = new Record { Id = id, Audio = [TestData.CreateTrack()] };
            var b = new Record { Id = id, Audio = [TestData.CreateTrack()] };

            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }
    }
}
