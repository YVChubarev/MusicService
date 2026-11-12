using MusicService.Domain;

namespace MusicService.DomainTests.RecordTypeTests
{
    public class ToStringTests
    {
        [Theory]
        [InlineData("studio")]
        [InlineData("live")]
        [InlineData("compilation")]
        public void ToString_ReturnsCode(string code)
        {
            Assert.Equal(code, new RecordType(code).ToString());
        }

        [Theory]
        [InlineData("STUDIO")]
        [InlineData(" Live ")]
        [InlineData("cOmPiLaTiOn")]
        public void ToString_ReturnsNormalizedCode(string input)
        {
            var recordType = new RecordType(input);

            Assert.Equal(recordType.Code, recordType.ToString());
            Assert.True(recordType.ToString().All(c => !char.IsUpper(c)));
        }

        [Fact]
        public void ToString_RoundTrip_ViaConstructor()
        {
            var original = new RecordType("studio");
            var reparsed = new RecordType(original.ToString());

            Assert.Equal(original, reparsed);
            Assert.Equal(original.Code, reparsed.Code);
        }
    }
}
