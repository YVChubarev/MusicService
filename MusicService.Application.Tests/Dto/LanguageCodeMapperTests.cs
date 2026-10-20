using MusicService.Application.Dto;
using MusicService.SharedKernel;

namespace MusicService.Application.Tests.Dto
{
    public class LanguageCodeMapperTests
    {
        [Fact]
        public void ToDto_Null_ReturnsNull()
            => Assert.Null(((LanguageCode?)null).ToDto());

        [Fact]
        public void ToDto_Valid_ReturnsCode()
            => Assert.Equal("en", ((LanguageCode?)new LanguageCode("en")).ToDto());

        [Fact]
        public void ToLanguageCode_Null_ReturnsNull()
            => Assert.Null(((string?)null).ToLanguageCode());

        [Fact]
        public void ToLanguageCode_Empty_ReturnsNull()
            => Assert.Null("".ToLanguageCode());

        [Fact]
        public void ToLanguageCode_Valid_ReturnsLanguageCode()
            => Assert.Equal(new LanguageCode("en"), "en".ToLanguageCode());

        [Fact]
        public void ToLanguageCode_Invalid_ReturnsNull()
            => Assert.Null("NOT_A_VALID_LANGUAGE_CODE_XYZ".ToLanguageCode());
    }
}