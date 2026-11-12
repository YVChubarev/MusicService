using MusicService.Domain;

namespace MusicService.DomainTests.GenreTests
{
    public class ToStringTests
    {
        [Theory]
        [InlineData("rock")]
        [InlineData("pop")]
        [InlineData("jazz")]
        public void ToString_ReturnsCode(string code)
        {
            Assert.Equal(code, new Genre(code).ToString());
        }

        [Theory]
        [InlineData("ROCK")]
        [InlineData(" Pop ")]
        [InlineData("jAzZ")]
        public void ToString_ReturnsNormalizedCode(string input)
        {
            var genre = new Genre(input);

            Assert.Equal(genre.Code, genre.ToString());
            Assert.True(genre.ToString().All(c => !char.IsUpper(c)));
        }

        [Fact]
        public void ToString_RoundTrip_ViaConstructor()
        {
            var original = new Genre("rock");
            var reparsed = new Genre(original.ToString());

            Assert.Equal(original, reparsed);
            Assert.Equal(original.Code, reparsed.Code);
        }
    }
}
