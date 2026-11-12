using MusicService.Domain;

namespace MusicService.DomainTests.PartialDateTests
{
    public class ConstructionTests
    {
        // --- PartialDate() ---

        [Fact]
        public void DefaultCtor_InitializesFieldsToZero_AndHasFlagsFalse()
        {
            // Arrange & Act
            PartialDate item = new();

            // Assert — контракт: поля именно 0
            Assert.Equal(0, item.Year);
            Assert.Equal(0, item.Month);
            Assert.Equal(0, item.Day);

            // И как следствие — все Has* ложны
            Assert.False(item.HasYear);
            Assert.False(item.HasMonth);
            Assert.False(item.HasDay);
        }

        // --- PartialDate(year) ---

        [Theory]
        [InlineData(1)]
        [InlineData(2007)]
        [InlineData(9999)]
        public void YearCtor_Valid_SetsYearOnly(int year)
        {
            // Arrange & Act
            PartialDate item = new(year);
             
            // Assert — контракт: Year задан, остальные поля именно 0
            Assert.Equal(year, item.Year);
            Assert.Equal(0, item.Month);
            Assert.Equal(0, item.Day);

            // И как следствие — Has* соответственно
            Assert.True(item.HasYear);
            Assert.False(item.HasMonth);
            Assert.False(item.HasDay);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(10000)]
        [InlineData(-1)]
        [InlineData(100000)]
        public void YearCtor_Invalid_ThrowsArgumentOutOfRangeException(int year)
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = new PartialDate(year));
        }

        // --- PartialDate(year, month) ---

        [Theory]
        [InlineData(1, 1)]
        [InlineData(2007, 1)]
        [InlineData(9999, 1)]
        [InlineData(1, 12)]
        [InlineData(2007, 12)]
        [InlineData(9999, 12)]
        [InlineData(1, 7)]
        [InlineData(2007, 7)]
        [InlineData(9999, 7)]
        public void YearMonthCtor_Valid_SetsYearMonthOnly(int year, int month)
        {
            // Arrange & Act
            PartialDate item = new(year, month);

            // Assert — контракт: Year и Month задан, Day именно 0
            Assert.Equal(year, item.Year);
            Assert.Equal(month, item.Month);
            Assert.Equal(0, item.Day);

            // И как следствие — Has* соответственно
            Assert.True(item.HasYear);
            Assert.True(item.HasMonth);
            Assert.False(item.HasDay);
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(10000, 0)]
        [InlineData(-1, 0)]
        [InlineData(100000, 0)]
        [InlineData(2007, 0)]
        [InlineData(0, 13)]
        [InlineData(10000, 13)]
        [InlineData(-1, 13)]
        [InlineData(100000, 13)]
        [InlineData(2007, 13)]
        [InlineData(0, -1)]
        [InlineData(10000, -1)]
        [InlineData(-1, -1)]
        [InlineData(100000, -1)]
        [InlineData(2007, -1)]
        [InlineData(0, 100)]
        [InlineData(10000, 100)]
        [InlineData(-1, 100)]
        [InlineData(100000, 100)]
        [InlineData(2007, 100)]
        [InlineData(0, 7)]
        [InlineData(10000, 7)]
        [InlineData(-1, 7)]
        [InlineData(100000, 7)]
        public void YearMonthCtor_Invalid_ThrowsArgumentOutOfRangeException(int year, int month)
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = new PartialDate(year, month));
        }

        // --- PartialDate(year, month, day) ---

        [Theory]
        [InlineData(1, 1, 1)]
        [InlineData(2007, 1, 1)]
        [InlineData(9999, 1, 1)]
        [InlineData(1, 12, 1)]
        [InlineData(2007, 12, 1)]
        [InlineData(9999, 12, 1)]
        [InlineData(1, 7, 1)]
        [InlineData(2007, 7, 1)]
        [InlineData(9999, 7, 1)]

        [InlineData(1, 1, 31)]
        [InlineData(2007, 1, 31)]
        [InlineData(9999, 1, 31)]
        [InlineData(1, 12, 31)]
        [InlineData(2007, 12, 31)]
        [InlineData(9999, 12, 31)]
        [InlineData(1, 7, 31)]
        [InlineData(2007, 7, 31)]
        [InlineData(9999, 7, 31)]

        [InlineData(1, 1, 10)]
        [InlineData(2007, 1, 10)]
        [InlineData(9999, 1, 10)]
        [InlineData(1, 12, 10)]
        [InlineData(2007, 12, 10)]
        [InlineData(9999, 12, 10)]
        [InlineData(1, 7, 10)]
        [InlineData(2007, 7, 10)]
        [InlineData(9999, 7, 10)]

        [InlineData(2000, 7, 29)] // 29 февраля в высокосный год
        public void YearMonthDayCtor_Valid_SetsYearMonthDay(int year, int month, int day)
        {
            // Arrange & Act
            PartialDate item = new(year, month, day);

            // Assert — контракт: Year, Month и Day задан
            Assert.Equal(year, item.Year);
            Assert.Equal(month, item.Month);
            Assert.Equal(day, item.Day);

            // И как следствие — Has* соответственно
            Assert.True(item.HasYear);
            Assert.True(item.HasMonth);
            Assert.True(item.HasDay);
        }

        [Theory]
        [InlineData(0, 0, 0)]
        [InlineData(10000, 0, 0)]
        [InlineData(-1, 0, 0)]
        [InlineData(100000, 0, 0)]
        [InlineData(2007, 0, 0)]
        [InlineData(0, 13, 0)]
        [InlineData(10000, 13, 0)]
        [InlineData(-1, 13, 0)]
        [InlineData(100000, 13, 0)]
        [InlineData(2007, 13, 0)]
        [InlineData(0, -1, 0)]
        [InlineData(10000, -1, 0)]
        [InlineData(-1, -1, 0)]
        [InlineData(100000, -1, 0)]
        [InlineData(2007, -1, 0)]
        [InlineData(0, 100, 0)]
        [InlineData(10000, 100, 0)]
        [InlineData(-1, 100, 0)]
        [InlineData(100000, 100, 0)]
        [InlineData(2007, 100, 0)]
        [InlineData(0, 7, 0)]
        [InlineData(10000, 7, 0)]
        [InlineData(-1, 7, 0)]
        [InlineData(100000, 7, 0)]
        [InlineData(2007, 7, 0)]

        [InlineData(0, 0, -1)]
        [InlineData(10000, 0, -1)]
        [InlineData(-1, 0, -1)]
        [InlineData(100000, 0, -1)]
        [InlineData(2007, 0, -1)]
        [InlineData(0, 13, -1)]
        [InlineData(10000, 13, -1)]
        [InlineData(-1, 13, -1)]
        [InlineData(100000, 13, -1)]
        [InlineData(2007, 13, -1)]
        [InlineData(0, -1, -1)]
        [InlineData(10000, -1, -1)]
        [InlineData(-1, -1, -1)]
        [InlineData(100000, -1, -1)]
        [InlineData(2007, -1, -1)]
        [InlineData(0, 100, -1)]
        [InlineData(10000, 100, -1)]
        [InlineData(-1, 100, -1)]
        [InlineData(100000, 100, -1)]
        [InlineData(2007, 100, -1)]
        [InlineData(0, 7, -1)]
        [InlineData(10000, 7, -1)]
        [InlineData(-1, 7, -1)]
        [InlineData(100000, 7, -1)]
        [InlineData(2007, 7, -1)]

        [InlineData(0, 0, 32)]
        [InlineData(10000, 0, 32)]
        [InlineData(-1, 0, 32)]
        [InlineData(100000, 0, 32)]
        [InlineData(2007, 0, 32)]
        [InlineData(0, 13, 32)]
        [InlineData(10000, 13, 32)]
        [InlineData(-1, 13, 32)]
        [InlineData(100000, 13, 32)]
        [InlineData(2007, 13, 32)]
        [InlineData(0, -1, 32)]
        [InlineData(10000, -1, 32)]
        [InlineData(-1, -1, 32)]
        [InlineData(100000, -1, 32)]
        [InlineData(2007, -1, 32)]
        [InlineData(0, 100, 32)]
        [InlineData(10000, 100, 32)]
        [InlineData(-1, 100, 32)]
        [InlineData(100000, 100, 32)]
        [InlineData(2007, 100, 32)]
        [InlineData(0, 7, 32)]
        [InlineData(10000, 7, 32)]
        [InlineData(-1, 7, 32)]
        [InlineData(100000, 7, 32)]
        [InlineData(2007, 7, 32)]

        [InlineData(0, 0, 100)]
        [InlineData(10000, 0, 100)]
        [InlineData(-1, 0, 100)]
        [InlineData(100000, 0, 100)]
        [InlineData(2007, 0, 100)]
        [InlineData(0, 13, 100)]
        [InlineData(10000, 13, 100)]
        [InlineData(-1, 13, 100)]
        [InlineData(100000, 13, 100)]
        [InlineData(2007, 13, 100)]
        [InlineData(0, -1, 100)]
        [InlineData(10000, -1, 100)]
        [InlineData(-1, -1, 100)]
        [InlineData(100000, -1, 100)]
        [InlineData(2007, -1, 100)]
        [InlineData(0, 100, 100)]
        [InlineData(10000, 100, 100)]
        [InlineData(-1, 100, 100)]
        [InlineData(100000, 100, 100)]
        [InlineData(2007, 100, 100)]
        [InlineData(0, 7, 100)]
        [InlineData(10000, 7, 100)]
        [InlineData(-1, 7, 100)]
        [InlineData(100000, 7, 100)]
        [InlineData(2007, 7, 100)]

        [InlineData(2007, 2, 29)] // 29 февраля в невысокосный год
        [InlineData(2007, 9, 31)] // 31 сентября
        public void YearMonthDayCtor_Invalid_ThrowsArgumentOutOfRangeException(int year, int month, int day)
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = new PartialDate(year, month, day));
        }

        // --- PartialDate(DateOnly) ---

        [Theory]
        [InlineData(2007, 7, 10)]
        public void DateOnlyCtor_SetsYearMonthDay(int year, int month, int day)
        {
            // Arrange
            var date = new DateOnly(year, month, day);

            // Act
            PartialDate item = new(date);

            // Assert — контракт: Year, Month и Day задан
            Assert.Equal(year, item.Year);
            Assert.Equal(month, item.Month);
            Assert.Equal(day, item.Day);

            // И как следствие — Has* соответственно
            Assert.True(item.HasYear);
            Assert.True(item.HasMonth);
            Assert.True(item.HasDay);
        }

        [Fact]
        public void DateOnlyCtor_FromMinValue_SetsYearMonthDay()
        {
            // Arrange & Act
            var partial = new PartialDate(DateOnly.MinValue);

            // Assert
            Assert.Equal(1, partial.Year);
            Assert.Equal(1, partial.Month);
            Assert.Equal(1, partial.Day);
            Assert.True(partial.HasYear);
            Assert.True(partial.HasMonth);
            Assert.True(partial.HasDay);
        }

        [Fact]
        public void DateOnlyCtor_FromMaxValue_SetsYearMonthDay()
        {
            // Arrange & Act
            var partial = new PartialDate(DateOnly.MaxValue);

            // Assert
            Assert.Equal(9999, partial.Year);
            Assert.Equal(12, partial.Month);
            Assert.Equal(31, partial.Day);
            Assert.True(partial.HasYear);
            Assert.True(partial.HasMonth);
            Assert.True(partial.HasDay);
        }

        // --- PartialDate(DateTime) ---

        [Theory]
        [InlineData(2007, 7, 10)]
        public void DateTimeCtor_SetsYearMonthDay(int year, int month, int day)
        {
            // Arrange
            var date = new DateTime(year, month, day);

            // Act
            PartialDate item = new(date);

            // Assert — контракт: Year, Month и Day задан
            Assert.Equal(year, item.Year);
            Assert.Equal(month, item.Month);
            Assert.Equal(day, item.Day);

            // И как следствие — Has* соответственно
            Assert.True(item.HasYear);
            Assert.True(item.HasMonth);
            Assert.True(item.HasDay);
        }

        [Fact]
        public void DateTimeCtor_FromMinValue_SetsYearMonthDay()
        {
            // Arrange & Act
            var partial = new PartialDate(DateTime.MinValue);

            // Assert
            Assert.Equal(1, partial.Year);
            Assert.Equal(1, partial.Month);
            Assert.Equal(1, partial.Day);
            Assert.True(partial.HasYear);
            Assert.True(partial.HasMonth);
            Assert.True(partial.HasDay);
        }

        [Fact]
        public void DateTimeCtor_FromMaxValue_SetsYearMonthDay()
        {
            // Arrange & Act
            var partial = new PartialDate(DateTime.MaxValue);

            // Assert
            Assert.Equal(9999, partial.Year);
            Assert.Equal(12, partial.Month);
            Assert.Equal(31, partial.Day);
            Assert.True(partial.HasYear);
            Assert.True(partial.HasMonth);
            Assert.True(partial.HasDay);
        }
    }
}
