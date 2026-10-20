using MusicService.Application.Dto;
using MusicService.Music.Domain;

namespace MusicService.Application.Tests.Dto
{
    public class PartialDateMapperTests
    {
        // ---------- ToDto ----------

        [Fact]
        public void ToDto_Unknown_ReturnsNull()
            => Assert.Null(PartialDate.Unknown.ToDto());

        [Fact]
        public void ToDto_Default_ReturnsNull()
            => Assert.Null(default(PartialDate).ToDto());

        [Fact]
        public void ToDto_YearOnly_ReturnsYear()
            => Assert.Equal("2020", new PartialDate(2020).ToDto());

        [Fact]
        public void ToDto_YearMonth_ReturnsYearMonth()
            => Assert.Equal("2020-05", new PartialDate(2020, 5).ToDto());

        [Fact]
        public void ToDto_FullDate_ReturnsIsoDate()
            => Assert.Equal("2020-05-15", new PartialDate(2020, 5, 15).ToDto());

        // ---------- ToPartialDate ----------

        [Fact]
        public void ToPartialDate_Null_ReturnsUnknown()
            => Assert.Equal(PartialDate.Unknown, ((string?)null).ToPartialDate());

        [Fact]
        public void ToPartialDate_Empty_ReturnsUnknown()
            => Assert.Equal(PartialDate.Unknown, "".ToPartialDate());

        [Theory]
        [InlineData(" ")]
        [InlineData("   ")]
        [InlineData("\t")]
        [InlineData("\n")]
        public void ToPartialDate_Whitespace_ReturnsUnknown(string input)
            => Assert.Equal(PartialDate.Unknown, input.ToPartialDate());

        [Theory]
        [InlineData("unknown")]
        [InlineData("UNKNOWN")]
        [InlineData("Unknown")]
        public void ToPartialDate_UnknownLiteral_ReturnsUnknown(string input)
            => Assert.Equal(PartialDate.Unknown, input.ToPartialDate());

        [Fact]
        public void ToPartialDate_Year_ReturnsYear()
            => Assert.Equal(new PartialDate(2020), "2020".ToPartialDate());

        [Fact]
        public void ToPartialDate_YearMonth_ReturnsYearMonth()
            => Assert.Equal(new PartialDate(2020, 5), "2020-05".ToPartialDate());

        [Fact]
        public void ToPartialDate_FullDate_ReturnsFullDate()
            => Assert.Equal(new PartialDate(2020, 5, 15), "2020-05-15".ToPartialDate());

        [Theory]
        [InlineData("not a date")]
        [InlineData("2020-13")]           // month 13
        [InlineData("2020-01-32")]        // day 32 in January
        [InlineData("2020-02-30")]        // February 30th
        [InlineData("2020--05")]
        [InlineData("2020-05-")]
        public void ToPartialDate_Invalid_ReturnsUnknown(string input)
            => Assert.Equal(PartialDate.Unknown, input.ToPartialDate());
    }
}
