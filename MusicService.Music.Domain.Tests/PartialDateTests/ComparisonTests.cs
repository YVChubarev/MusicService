namespace MusicService.Music.Domain.Tests.PartialDateTests
{
    public class ComparisonTests
    {
        // --- Unknown — наименьшее значение ---

        [Fact]
        public void Unknown_CompareToUnknown_IsZero()
        {
            Assert.Equal(0, PartialDate.Unknown.CompareTo(PartialDate.Unknown));
            Assert.Equal(0, default(PartialDate).CompareTo(PartialDate.Unknown));
            Assert.Equal(0, PartialDate.Unknown.CompareTo(default));
        }

        [Fact]
        public void Unknown_LessThanYearOnly()
        {
            Assert.True(PartialDate.Unknown.CompareTo(new PartialDate(1999)) < 0);
            Assert.True(new PartialDate(1999).CompareTo(PartialDate.Unknown) > 0);
        }

        [Fact]
        public void Unknown_LessThanYearMonth()
        {
            Assert.True(PartialDate.Unknown.CompareTo(new PartialDate(1999, 5)) < 0);
            Assert.True(new PartialDate(1999, 5).CompareTo(PartialDate.Unknown) > 0);
        }

        [Fact]
        public void Unknown_LessThanFullDate()
        {
            Assert.True(PartialDate.Unknown.CompareTo(new PartialDate(1999, 5, 7)) < 0);
            Assert.True(new PartialDate(1999, 5, 7).CompareTo(PartialDate.Unknown) > 0);
        }

        // --- Порядок пропущенных компонентов (стабильная сортировка) ---

        [Fact]
        public void YearOnly_LessThan_YearMonth()
        {
            var yearOnly = new PartialDate(1999);
            var yearMonth = new PartialDate(1999, 1);

            Assert.True(yearOnly.CompareTo(yearMonth) < 0);
            Assert.True(yearMonth.CompareTo(yearOnly) > 0);
        }

        [Fact]
        public void YearMonth_LessThan_FullDateSameMonth()
        {
            var yearMonth = new PartialDate(1999, 5);
            var full = new PartialDate(1999, 5, 1);

            Assert.True(yearMonth.CompareTo(full) < 0);
            Assert.True(full.CompareTo(yearMonth) > 0);
        }

        [Fact]
        public void YearOnly_LessThan_FullDateSameYear()
        {
            Assert.True(new PartialDate(1999).CompareTo(new PartialDate(1999, 1, 1)) < 0);
        }

        [Fact]
        public void FullDate_Chain_OfPrecision_IsOrdered()
        {
            // 1999 < 1999-01 < 1999-01-01 < 1999-01-15 < 1999-02 < ...
            PartialDate[] ordered =
            [
                new PartialDate(1999),
            new PartialDate(1999, 1),
            new PartialDate(1999, 1, 1),
            new PartialDate(1999, 1, 15),
            new PartialDate(1999, 2),
            new PartialDate(1999, 2, 1),
            new PartialDate(2000),
        ];

            for (int i = 0; i < ordered.Length - 1; i++)
            {
                Assert.True(ordered[i].CompareTo(ordered[i + 1]) < 0,
                    $"{ordered[i]} should be < {ordered[i + 1]}");
                Assert.True(ordered[i + 1].CompareTo(ordered[i]) > 0,
                    $"{ordered[i + 1]} should be > {ordered[i]}");
            }
        }

        // --- Сравнение по году / месяцу / дню (оба известны, различаются) ---

        [Fact]
        public void DifferentYears_ComparedByYear()
        {
            Assert.True(new PartialDate(1999).CompareTo(new PartialDate(2000)) < 0);
            Assert.True(new PartialDate(2000).CompareTo(new PartialDate(1999)) > 0);
        }

        [Fact]
        public void DifferentMonths_ComparedByMonth()
        {
            Assert.True(new PartialDate(1999, 5).CompareTo(new PartialDate(1999, 6)) < 0);
            Assert.True(new PartialDate(1999, 6).CompareTo(new PartialDate(1999, 5)) > 0);
        }

        [Fact]
        public void DifferentDays_ComparedByDay()
        {
            Assert.True(new PartialDate(1999, 5, 7).CompareTo(new PartialDate(1999, 5, 8)) < 0);
            Assert.True(new PartialDate(1999, 5, 8).CompareTo(new PartialDate(1999, 5, 7)) > 0);
        }

        [Fact]
        public void SameFullDate_CompareTo_IsZero()
        {
            var a = new PartialDate(1999, 5, 7);
            var b = new PartialDate(1999, 5, 7);

            Assert.Equal(0, a.CompareTo(b));
            Assert.Equal(0, b.CompareTo(a));
        }

        // --- Антисимметричность ---

        [Theory]
        [InlineData("unknown", "unknown")]
        [InlineData("unknown", "1999")]
        [InlineData("1999", "1999-01")]
        [InlineData("1999-01", "1999-01-01")]
        [InlineData("1999-01-01", "1999-01-15")]
        [InlineData("1999-01-15", "1999-02")]
        [InlineData("1999-05-07", "2000-01-01")]
        [InlineData("1999-05-07", "1999-05-07")]
        public void CompareTo_IsAntisymmetric(string left, string right)
        {
            var a = PartialDate.Parse(left);
            var b = PartialDate.Parse(right);

            var ab = Math.Sign(a.CompareTo(b));
            var ba = Math.Sign(b.CompareTo(a));

            Assert.Equal(-ab, ba);
        }

        [Fact]
        public void CompareTo_IsTransitive()
        {
            var a = new PartialDate(1999);
            var b = new PartialDate(1999, 5);
            var c = new PartialDate(1999, 5, 7);

            Assert.True(a.CompareTo(b) < 0);
            Assert.True(b.CompareTo(c) < 0);
            Assert.True(a.CompareTo(c) < 0);
        }

        // --- Операторы <, >, <=, >= ---

        [Theory]
        [InlineData("unknown", "1999", true, false, true, false)]
        [InlineData("1999", "unknown", false, true, false, true)]
        [InlineData("1999", "1999-01", true, false, true, false)]
        [InlineData("1999-01", "1999-01", false, false, true, true)]
        [InlineData("1999-01-01", "1999-01-15", true, false, true, false)]
        [InlineData("1999-05-07", "2000-01-01", true, false, true, false)]
        [InlineData("2000-01-01", "1999-05-07", false, true, false, true)]
        public void ComparisonOperators_MatchCompareTo(
            string left, string right,
            bool expectedLess, bool expectedGreater,
            bool expectedLessOrEqual, bool expectedGreaterOrEqual)
        {
            var a = PartialDate.Parse(left);
            var b = PartialDate.Parse(right);

            Assert.Equal(expectedLess, a < b);
            Assert.Equal(expectedGreater, a > b);
            Assert.Equal(expectedLessOrEqual, a <= b);
            Assert.Equal(expectedGreaterOrEqual, a >= b);
        }

        [Fact]
        public void Operators_AreReflexive()
        {
            var a = new PartialDate(1999, 5, 7);

#pragma warning disable CS1718 // Выполнено сравнение с той же переменной
            Assert.False(a < a);
            Assert.False(a > a);
            Assert.True(a <= a);
            Assert.True(a >= a);
#pragma warning restore CS1718 // Выполнено сравнение с той же переменной
        }

        [Fact]
        public void Operators_UnknownVsUnknown()
        {
#pragma warning disable CS1718 // Выполнено сравнение с той же переменной
            Assert.False(PartialDate.Unknown < PartialDate.Unknown);
            Assert.False(PartialDate.Unknown > PartialDate.Unknown);
            Assert.True(PartialDate.Unknown <= PartialDate.Unknown);
            Assert.True(PartialDate.Unknown >= PartialDate.Unknown);
#pragma warning restore CS1718 // Выполнено сравнение с той же переменной
        }

        // --- Согласованность с Equals на полных датах ---

        [Fact]
        public void CompareTo_Zero_ImpliesEquals_ForSamePrecision()
        {
            var a = new PartialDate(1999, 5, 7);
            var b = new PartialDate(1999, 5, 7);

            Assert.Equal(0, a.CompareTo(b));
            Assert.True(a.Equals(b));
        }
    }
}
