using MusicService.Application.Dto;
using MusicService.Music.Domain;

namespace MusicService.Application.Tests.Dto
{
    public class ArtistTypeMapperTests
    {
        // ---------- ToDto ----------

        [Fact]
        public void ToDto_Valid_ReturnsCode()
            => Assert.Equal("person", new ArtistType("person").ToDto());

        [Fact]
        public void ToDto_NormalizesToLowercase()
            => Assert.Equal("group", new ArtistType("GROUP").ToDto());

        [Fact]
        public void ToDto_Unknown_ReturnsEmptyString()
            => Assert.Equal("", ArtistType.Unknown.ToDto());

        // ---------- ToArtistType ----------

        [Fact]
        public void ToArtistType_Null_ReturnsUnknown()
            => Assert.Equal(ArtistType.Unknown, ((string?)null).ToArtistType());

        [Fact]
        public void ToArtistType_Empty_ReturnsUnknown()
            => Assert.Equal(ArtistType.Unknown, "".ToArtistType());

        [Fact]
        public void ToArtistType_UnknownLiteral_ReturnsUnknown()
            => Assert.Equal(ArtistType.Unknown, "unknown".ToArtistType());

        [Fact]
        public void ToArtistType_Valid_NormalizesToLowercase()
            => Assert.Equal(new ArtistType("person"), "PERSON".ToArtistType());
    }
}