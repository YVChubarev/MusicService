using MusicService.Domain;

namespace MusicService.DomainTests.PartialDateTests
{
    public class ConversionTests
    {
        // --- PartialDate → DateOnly (explicit) ---

        [Fact]
        public void ToDateOnly_FullDate_Works()
        {
            var partial = new PartialDate(1999, 5, 7);
            var date = (DateOnly)partial;

            Assert.Equal(new DateOnly(1999, 5, 7), date);
        }

        [Fact]
        public void ToDateOnly_YearOnly_Throws()
        {
            var partial = new PartialDate(1999);

            var ex = Assert.Throws<InvalidOperationException>(() => (DateOnly)partial);
            Assert.Contains("year, month or day is unknown", ex.Message);
        }

        [Fact]
        public void ToDateOnly_YearMonth_Throws()
        {
            var partial = new PartialDate(1999, 5);

            var ex = Assert.Throws<InvalidOperationException>(() => (DateOnly)partial);
            Assert.Contains("year, month or day is unknown", ex.Message);
        }

        [Fact]
        public void ToDateOnly_Unknown_Throws()
        {
            var ex = Assert.Throws<InvalidOperationException>(() => (DateOnly)PartialDate.Unknown);
            Assert.Contains("year, month or day is unknown", ex.Message);
        }

        // --- PartialDate → DateTime (explicit) ---

        [Fact]
        public void ToDateTime_FullDate_HasMidnight()
        {
            var partial = new PartialDate(1999, 5, 7);
            var dt = (DateTime)partial;

            Assert.Equal(new DateTime(1999, 5, 7, 0, 0, 0, DateTimeKind.Unspecified), dt);
            Assert.Equal(0, dt.Hour);
            Assert.Equal(0, dt.Minute);
            Assert.Equal(0, dt.Second);
            Assert.Equal(0, dt.Millisecond);
            Assert.Equal(DateTimeKind.Unspecified, dt.Kind);
        }

        [Fact]
        public void ToDateTime_YearOnly_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => (DateTime)new PartialDate(1999));
        }

        [Fact]
        public void ToDateTime_YearMonth_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => (DateTime)new PartialDate(1999, 5));
        }

        [Fact]
        public void ToDateTime_Unknown_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => (DateTime)PartialDate.Unknown);
        }

        // --- DateOnly / DateTime → PartialDate (explicit) ---

        [Fact]
        public void FromDateOnly_SetsAllComponents()
        {
            var partial = (PartialDate)new DateOnly(1999, 5, 7);

            Assert.Equal(new PartialDate(1999, 5, 7), partial);
            Assert.True(partial.HasYear);
            Assert.True(partial.HasMonth);
            Assert.True(partial.HasDay);
        }

        [Fact]
        public void FromDateTime_IgnoresTime()
        {
            var dt = new DateTime(1999, 5, 7, 23, 59, 58, 123);
            var partial = (PartialDate)dt;

            Assert.Equal(new PartialDate(1999, 5, 7), partial);
            Assert.Equal(1999, partial.Year);
            Assert.Equal(5, partial.Month);
            Assert.Equal(7, partial.Day);
        }

        // --- Круговые преобразования

        [Theory]
        [InlineData(1999, 5, 7)]
        [InlineData(2000, 2, 29)]
        [InlineData(9999, 12, 31)]
        public void RoundTrip_DateOnly(int y, int m, int d)
        {
            var date = new DateOnly(y, m, d);
            var partial = (PartialDate)date;
            var back = (DateOnly)partial;

            Assert.Equal(date, back);
        }

        [Theory]
        [InlineData(1999, 5, 7)]
        [InlineData(1, 1, 1)]
        public void RoundTrip_DateTime(int y, int m, int d)
        {
            var dt = new DateTime(y, m, d, 0, 0, 0, DateTimeKind.Unspecified);
            var partial = (PartialDate)dt;
            var back = (DateTime)partial;

            Assert.Equal(dt, back);
        }
    }
}
