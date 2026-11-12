using MusicService.Domain;

namespace MusicService.DomainTests.QualityTests
{
    public class ConstructionTests
    {
        // ------------------------------------------------------------------
        // Валидные данные
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("low", 1)]
        [InlineData("high", 10)]
        [InlineData("lossless", 100)]
        public void Ctor_ValidData_SetsProperties(string code, int order)
        {
            var q = new Quality(code, order);

            Assert.Equal(code, q.Code);
            Assert.Equal(order, q.Order);
        }

        // ------------------------------------------------------------------
        // Нормализация Code
        // ------------------------------------------------------------------

        [Theory]
        [InlineData("LOW", 1, "low")]
        [InlineData(" High ", 10, "high")]
        [InlineData("\tLossLess\n", 100, "lossless")]
        public void Ctor_Normalizes_Code(string input, int order, string expected)
        {
            var q = new Quality(input, order);

            Assert.Equal(expected, q.Code);
        }

        // ------------------------------------------------------------------
        // Невалидный Code
        // ------------------------------------------------------------------

        [Fact]
        public void Ctor_NullCode_ThrowsArgumentException()
        {
            var ex = Assert.Throws<ArgumentException>(() => new Quality(null!, 1));
            Assert.Contains("Quality code cannot be empty", ex.Message);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        public void Ctor_EmptyOrWhitespaceCode_ThrowsArgumentException(string code)
        {
            Assert.Throws<ArgumentException>(() => new Quality(code, 1));
        }

        // ------------------------------------------------------------------
        // Order не валидируется (может быть любым)
        // ------------------------------------------------------------------

        [Theory]
        [InlineData(-100)]
        [InlineData(0)]
        [InlineData(int.MaxValue)]
        public void Ctor_AnyOrder_IsAccepted(int order)
        {
            var q = new Quality("code", order);
            Assert.Equal(order, q.Order);
        }
    }
}
