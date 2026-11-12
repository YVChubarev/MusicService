using MusicService.Domain;

namespace MusicService.DomainTests.PartialDateTests
{
    public class ToStringTests
    {
        [Fact]
        public void Unknown_ReturnsUnknownLiteral()
        {
            Assert.Equal("unknown", PartialDate.Unknown.ToString());
            Assert.Equal("unknown", default(PartialDate).ToString());
        }

        [Theory]
        [InlineData(1)]
        [InlineData(999)]
        [InlineData(1999)]
        [InlineData(9999)]
        public void YearOnly_FormatsD4(int year)
        {
            Assert.Equal(year.ToString("d4"), new PartialDate(year).ToString());
        }

        [Theory]
        [InlineData(1999, 1, "1999-01")]
        [InlineData(1999, 5, "1999-05")]
        [InlineData(1999, 12, "1999-12")]
        public void YearMonth_FormatsD4D2(int year, int month, string expected)
        {
            Assert.Equal(expected, new PartialDate(year, month).ToString());
        }

        [Theory]
        [InlineData(1999, 5, 7, "1999-05-07")]
        [InlineData(1999, 1, 1, "1999-01-01")]
        [InlineData(9999, 12, 31, "9999-12-31")]
        public void FullDate_FormatsD4D2D2(int year, int month, int day, string expected)
        {
            Assert.Equal(expected, new PartialDate(year, month, day).ToString());
        }

        // --- Round-trip: ToString → Parse → Equals ---

        [Theory]
        [InlineData(1999)]
        [InlineData(9999)]
        public void RoundTrip_YearOnly(int year)
        {
            var original = new PartialDate(year);
            var parsed = PartialDate.Parse(original.ToString());

            Assert.Equal(original, parsed);
        }

        [Theory]
        [InlineData(1999, 1)]
        [InlineData(1999, 12)]
        public void RoundTrip_YearMonth(int year, int month)
        {
            var original = new PartialDate(year, month);
            var parsed = PartialDate.Parse(original.ToString());

            Assert.Equal(original, parsed);
        }

        [Theory]
        [InlineData(1999, 5, 7)]
        [InlineData(2000, 2, 29)]
        [InlineData(9999, 12, 31)]
        public void RoundTrip_FullDate(int year, int month, int day)
        {
            var original = new PartialDate(year, month, day);
            var parsed = PartialDate.Parse(original.ToString());

            Assert.Equal(original, parsed);
        }

        [Fact]
        public void RoundTrip_Unknown()
        {
            Assert.Equal(PartialDate.Unknown, PartialDate.Parse(PartialDate.Unknown.ToString()));
        }

        [Theory]
        [InlineData("1999")]
        [InlineData("1999-05")]
        [InlineData("1999-05-07")]
        [InlineData("unknown")]
        public void RoundTrip_ParseThenToString_ReturnsCanonical(string canonical)
        {
            var parsed = PartialDate.Parse(canonical);
            Assert.Equal(canonical, parsed.ToString());
        }

        [Fact]
        public void ToString_IsStable()
        {
            var d = new PartialDate(1999, 5, 7);
            Assert.Equal(d.ToString(), d.ToString());
        }
    }
}
