using MusicService.Domain;

namespace MusicService.DomainTests.ArtistTypeTests
{
    public class ToStringTests
    {
        [Theory]
        [InlineData("solo")]
        [InlineData("band")]
        [InlineData("group")]
        public void ToString_ReturnsCode(string code)
        {
            Assert.Equal(code, new ArtistType(code).ToString());
        }

        [Theory]
        [InlineData("SOLO")]
        [InlineData(" Solo ")]
        [InlineData("bAnD")]
        public void ToString_ReturnsNormalizedCode(string input)
        {
            var artistType = new ArtistType(input);

            Assert.Equal(artistType.Code, artistType.ToString());
            Assert.True(artistType.ToString().All(c => !char.IsUpper(c)));
        }

        [Fact]
        public void ToString_RoundTrip_ViaConstructor()
        {
            var original = new ArtistType("solo");
            var reparsed = new ArtistType(original.ToString());

            Assert.Equal(original, reparsed);
            Assert.Equal(original.Code, reparsed.Code);
        }
    }
}
