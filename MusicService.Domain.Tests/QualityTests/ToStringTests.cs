using MusicService.Domain;

namespace MusicService.DomainTests.QualityTests
{
    public class ToStringTests
    {
        [Theory]
        [InlineData("high")]
        [InlineData("low")]
        public void ToString_ReturnsCode(string code)
        {
            Assert.Equal(code, new Quality(code, 1).ToString());
        }

        [Theory]
        [InlineData("HIGH")]
        [InlineData(" High ")]
        public void ToString_ReturnsNormalizedCode(string input)
        {
            var q = new Quality(input, 1);
            Assert.Equal(q.Code, q.ToString());
        }
    }
}
