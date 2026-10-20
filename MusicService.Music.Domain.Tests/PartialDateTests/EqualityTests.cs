namespace MusicService.Music.Domain.Tests.PartialDateTests
{
    public class EqualityTests
    {
        // --- Equals(PartialDate) — Unknown ---

        [Fact]
        public void Unknown_EqualsUnknown()
        {
            Assert.True(PartialDate.Unknown.Equals(PartialDate.Unknown));
            Assert.True(default(PartialDate).Equals(PartialDate.Unknown));
            Assert.True(PartialDate.Unknown.Equals(default(PartialDate)));
        }

        [Fact]
        public void Unknown_NotEqualsYear()
        {
            Assert.False(PartialDate.Unknown.Equals(new PartialDate(1999)));
        }

        [Fact]
        public void Unknown_NotEqualsYearMonth()
        {
            Assert.False(PartialDate.Unknown.Equals(new PartialDate(1999, 5)));
        }

        [Fact]
        public void Unknown_NotEqualsFullDate()
        {
            Assert.False(PartialDate.Unknown.Equals(new PartialDate(1999, 5, 7)));
        }

        // --- Equals(PartialDate) — год ---

        [Fact]
        public void SameYearOnly_AreEqual()
        {
            var a = new PartialDate(1999);
            var b = new PartialDate(1999);

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void DifferentYearOnly_NotEqual()
        {
            Assert.False(new PartialDate(1999).Equals(new PartialDate(2000)));
        }

        [Fact]
        public void YearOnly_NotEqualsYearMonth()
        {
            // точность разная — не равны
            Assert.False(new PartialDate(1999).Equals(new PartialDate(1999, 1)));
        }

        // --- Equals(PartialDate) — месяц ---

        [Fact]
        public void SameYearMonth_AreEqual()
        {
            var a = new PartialDate(1999, 5);
            var b = new PartialDate(1999, 5);

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void DifferentMonth_NotEqual()
        {
            Assert.False(new PartialDate(1999, 5).Equals(new PartialDate(1999, 6)));
        }

        [Fact]
        public void YearMonth_NotEqualsFullDate()
        {
            // точность разная — не равны
            Assert.False(new PartialDate(1999, 5).Equals(new PartialDate(1999, 5, 1)));
        }

        // --- Equals(PartialDate) — день ---

        [Fact]
        public void SameFullDate_AreEqual()
        {
            var a = new PartialDate(1999, 5, 7);
            var b = new PartialDate(1999, 5, 7);

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void DifferentDay_NotEqual()
        {
            Assert.False(new PartialDate(1999, 5, 7).Equals(new PartialDate(1999, 5, 8)));
        }

        [Fact]
        public void DifferentYear_FullDates_NotEqual()
        {
            Assert.False(new PartialDate(1999, 5, 7).Equals(new PartialDate(2000, 5, 7)));
        }

        [Fact]
        public void DifferentMonth_FullDates_NotEqual()
        {
            Assert.False(new PartialDate(1999, 5, 7).Equals(new PartialDate(1999, 6, 7)));
        }

        // --- Equals — симметрия (антисимметричность равенства) ---

        [Theory]
        [InlineData("unknown", "unknown", true)]
        [InlineData("unknown", "1999", false)]
        [InlineData("1999", "1999", true)]
        [InlineData("1999", "1999-01", false)]
        [InlineData("1999-05", "1999-05", true)]
        [InlineData("1999-05", "1999-05-01", false)]
        [InlineData("1999-05-07", "1999-05-07", true)]
        [InlineData("1999-05-07", "1999-05-08", false)]
        public void Equals_IsSymmetric(string left, string right, bool expected)
        {
            var a = PartialDate.Parse(left);
            var b = PartialDate.Parse(right);

            Assert.Equal(expected, a.Equals(b));
            Assert.Equal(expected, b.Equals(a));
        }

        // --- Операторы == / != ---

        [Theory]
        [InlineData("unknown", "unknown", true)]
        [InlineData("unknown", "1999", false)]
        [InlineData("1999", "1999", true)]
        [InlineData("1999", "2000", false)]
        [InlineData("1999-05", "1999-05", true)]
        [InlineData("1999-05", "1999-06", false)]
        [InlineData("1999-05-07", "1999-05-07", true)]
        [InlineData("1999-05-07", "1999-05-08", false)]
        public void OperatorEq_MatchesEquals(string left, string right, bool expected)
        {
            var a = PartialDate.Parse(left);
            var b = PartialDate.Parse(right);

            Assert.Equal(expected, a == b);
            Assert.Equal(!expected, a != b);
        }

        [Fact]
        public void OperatorEq_IsReflexive()
        {
            var a = new PartialDate(1999, 5, 7);
#pragma warning disable CS1718 // Выполнено сравнение с той же переменной
            Assert.True(a == a);
            Assert.False(a != a);
#pragma warning restore CS1718 // Выполнено сравнение с той же переменной
        }

        // --- GetHashCode ---

        [Fact]
        public void GetHashCode_EqualObjects_SameHash()
        {
            var a = new PartialDate(1999, 5, 7);
            var b = new PartialDate(1999, 5, 7);

            Assert.True(a.Equals(b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_Unknown_IsStable()
        {
            Assert.Equal(PartialDate.Unknown.GetHashCode(), default(PartialDate).GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentPrecision_DifferentHash()
        {
            // 1999 (год) и 1999-01-01 (полная) не равны, хеши не обязаны
            // различаться, но для этих входов HashCode.Combine даёт разные значения.
            var yearOnly = new PartialDate(1999);
            var full = new PartialDate(1999, 1, 1);

            Assert.NotEqual(yearOnly, full);
            Assert.NotEqual(yearOnly.GetHashCode(), full.GetHashCode());
        }

        // --- Equals(object?) / бокс ---

        [Fact]
        public void ObjectEquals_WorksWithBoxing()
        {
            object boxed = new PartialDate(1999, 5, 7);
            var other = new PartialDate(1999, 5, 7);

            Assert.True(other.Equals(boxed));
            Assert.True(boxed.Equals(other));
        }

        [Fact]
        public void ObjectEquals_Null_ReturnsFalse()
        {
            Assert.False(new PartialDate(1999).Equals((object?)null));
        }

        [Fact]
        public void ObjectEquals_OtherType_ReturnsFalse()
        {
            Assert.False(new PartialDate(1999).Equals("1999"));
            Assert.False(new PartialDate(1999).Equals(1999));
        }

        [Fact]
        public void ObjectEquals_Unknown_WorksWithBoxing()
        {
            object boxed = PartialDate.Unknown;
            Assert.True(PartialDate.Unknown.Equals(boxed));
            Assert.True(default(PartialDate).Equals(boxed));
        }
    }
}
