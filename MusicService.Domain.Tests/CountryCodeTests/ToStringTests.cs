using MusicService.Domain;

namespace MusicService.DomainTests.CountryCodeTests
{
    public class ToStringTests
    {
        [Theory]
        [InlineData("GB")]
        [InlineData("US")]
        [InlineData("DE")]
        public void ToString_ReturnsCode(string code)
        {
            Assert.Equal(code, new CountryCode(code).ToString());
        }

        [Theory]
        [InlineData("gb")]
        [InlineData(" Us ")]
        [InlineData("dE")]
        public void ToString_ReturnsNormalizedCode(string input)
        {
            var cc = new CountryCode(input);

            Assert.Equal(cc.Code, cc.ToString());
            Assert.Equal(2, cc.ToString().Length);
            Assert.True(cc.ToString().All(char.IsAsciiLetterUpper));
        }

        [Fact]
        public void ToString_RoundTrip_ViaConstructor()
        {
            var original = new CountryCode("GB");
            var reparsed = new CountryCode(original.ToString());

            Assert.Equal(original, reparsed);
            Assert.Equal(original.Code, reparsed.Code);
        }
    }
}
