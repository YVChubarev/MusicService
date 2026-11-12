using MusicService.Domain;

namespace MusicService.DomainTests.PartialDateTests
{
    public class PropertiesTests
    {

        // --- Unknown ---

        [Fact]
        public void Unknown_InitializesFieldsToZero_AndHasFlagsFalse()
        {
            // Arrange & Act
            PartialDate item = PartialDate.Unknown;

            // Assert — контракт: поля именно 0
            Assert.Equal(0, item.Year);
            Assert.Equal(0, item.Month);
            Assert.Equal(0, item.Day);

            // И как следствие — все Has* ложны
            Assert.False(item.HasYear);
            Assert.False(item.HasMonth);
            Assert.False(item.HasDay);
        }

        [Fact]
        public void Unknown_Equals_DefaultCtor()
        {
            // Arrange
            PartialDate ctor = new();
            PartialDate unknown = PartialDate.Unknown;

            // Act & Assert — контракт: unknown is default
            Assert.Equal(ctor, unknown);
        }

        // --- Earliest ---

        [Fact]
        public void Earliest_Unknown_IsMinValue()
        {
            // Arrange
            var partial = PartialDate.Unknown;

            // Act
            var earliest = partial.Earliest;

            // Assert
            Assert.Equal(DateOnly.MinValue, earliest);
        }

        [Fact]
        public void Earliest_YearOnly_IsJan1()
        {
            // Arrange
            PartialDate partial = new(2007);

            // Act
            var earliest = partial.Earliest;

            // Assert
            Assert.Equal(new(2007, 1, 1), earliest);
        }

        [Fact]
        public void Earliest_YearMonth_IsFirstDay()
        {
            // Arrange
            PartialDate partial = new(2007, 5);

            // Act
            var earliest = partial.Earliest;

            // Assert
            Assert.Equal(new(2007, 5, 1), earliest);
        }

        [Fact]
        public void Earliest_FullDate_IsSameDay()
        {
            // Arrange
            PartialDate partial = new(2007, 5, 3);

            // Act
            var earliest = partial.Earliest;

            // Assert
            Assert.Equal(new(2007, 5, 3), earliest);
        }

        // --- Latest ---

        [Fact]
        public void Latest_Unknown_IsMaxValue()
        {
            // Arrange
            var partial = PartialDate.Unknown;

            // Act
            var latest = partial.Latest;

            // Assert
            Assert.Equal(DateOnly.MaxValue, latest);
        }

        [Fact] public void Latest_YearOnly_IsDec31()
        {
            // Arrange
            PartialDate partial = new(2007);

            // Act
            var latest = partial.Latest;

            // Assert
            Assert.Equal(new(2007, 12, 31), latest);
        }

        [Fact] public void Latest_YearMonth_IsLastDayOfMonth()
        {
            // Arrange
            PartialDate partial = new(2007, 4);

            // Act
            var latest = partial.Latest;

            // Assert
            Assert.Equal(new(2007, 4, 30), latest);
        }

        [Fact]
        public void Latest_FullDate_IsSameDay()
        {
            // Arrange
            PartialDate partial = new(2007, 4, 13);

            // Act
            var latest = partial.Latest;

            // Assert
            Assert.Equal(new(2007, 4, 13), latest);
        }

        // --- Инвариант границ: Earliest <= Latest ---

        [Theory]
        [InlineData("unknown")]
        [InlineData("1999")]
        [InlineData("1999-01")]
        [InlineData("1999-12")]
        [InlineData("1999-01-01")]
        [InlineData("1999-12-31")]
        [InlineData("2000-02-29")]
        [InlineData("9999-12-31")]
        public void AnyKnownDate_EarliestNotAfterLatest(string s)
        {
            var d = PartialDate.Parse(s);

            Assert.True(d.Earliest <= d.Latest,
                $"Earliest ({d.Earliest}) must be <= Latest ({d.Latest}) for {s}");
        }

        [Fact]
        public void Unknown_EarliestIsMin_LatestIsMax()
        {
            Assert.Equal(DateOnly.MinValue, PartialDate.Unknown.Earliest);
            Assert.Equal(DateOnly.MaxValue, PartialDate.Unknown.Latest);
        }
    }
}
