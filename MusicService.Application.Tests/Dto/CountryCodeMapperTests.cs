using MusicService.Application.Dto;
using MusicService.SharedKernel;

namespace MusicService.Application.Tests.Dto
{
    public class CountryCodeMapperTests
    {
        [Fact]
        public void ToDto_Null_ReturnsNull()
            => Assert.Null(((CountryCode?)null).ToDto());

        [Fact]
        public void ToDto_Valid_ReturnsCode()
            => Assert.Equal("US", ((CountryCode?)new CountryCode("US")).ToDto());

        [Fact]
        public void ToCountryCode_Null_ReturnsNull()
            => Assert.Null(((string?)null).ToCountryCode());

        [Fact]
        public void ToCountryCode_Empty_ReturnsNull()
            => Assert.Null("".ToCountryCode());

        [Fact]
        public void ToCountryCode_Valid_ReturnsCountryCode()
            => Assert.Equal(new CountryCode("US"), "US".ToCountryCode());

        [Fact]
        public void ToCountryCode_Invalid_ReturnsNull()
        {
            // Значение заведомо невалидное (слишком длинное / с мусорными символами).
            // Если CountryCode принимает любую непустую строку — тест придётся адаптировать.
            Assert.Null("NOT_A_VALID_COUNTRY_CODE_XYZ".ToCountryCode());
        }
    }
}