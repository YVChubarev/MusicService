using MusicService.Domain;

namespace MusicService.DomainTests.LanguageCodeTests
{
    public class ToStringTests
    {
        [Theory]
        [InlineData("ru")]
        [InlineData("en")]
        [InlineData("de")]
        public void ToString_ReturnsCode(string code)
        {
            Assert.Equal(code, new LanguageCode(code).ToString());
        }

        [Theory]
        [InlineData("RU")]
        [InlineData(" Ru ")]
        [InlineData("eN")]
        public void ToString_ReturnsNormalizedCode(string input)
        {
            var lc = new LanguageCode(input);

            Assert.Equal(lc.Code, lc.ToString());
            Assert.Equal(2, lc.ToString().Length);
            Assert.True(lc.ToString().All(char.IsAsciiLetterLower));
        }

        [Fact]
        public void ToString_RoundTrip_ViaConstructor()
        {
            var original = new LanguageCode("ru");
            var reparsed = new LanguageCode(original.ToString());

            Assert.Equal(original, reparsed);
            Assert.Equal(original.Code, reparsed.Code);
        }
    }
}
