using MusicService.Domain;

namespace MusicService.DomainTests.PartialDateTests
{
    public class IsBeforeOrEqualTests
    {
        // --- Unknown не накладывает ограничений ---

        [Fact]
        public void Unknown_Any_ReturnsTrue()
        {
            Assert.True(PartialDate.Unknown.IsBeforeOrEqual(PartialDate.Unknown));
            Assert.True(PartialDate.Unknown.IsBeforeOrEqual(new PartialDate(1999)));
            Assert.True(PartialDate.Unknown.IsBeforeOrEqual(new PartialDate(1999, 5)));
            Assert.True(PartialDate.Unknown.IsBeforeOrEqual(new PartialDate(1999, 5, 7)));
        }

        [Fact]
        public void Any_Unknown_ReturnsTrue()
        {
            Assert.True(new PartialDate(1999).IsBeforeOrEqual(PartialDate.Unknown));
            Assert.True(new PartialDate(1999, 5).IsBeforeOrEqual(PartialDate.Unknown));
            Assert.True(new PartialDate(1999, 5, 7).IsBeforeOrEqual(PartialDate.Unknown));
        }

        // --- Примеры из XML-doc ---

        [Fact]
        public void FullDate_WithinYearRange_True()
        {
            // 1999-01-05 и 1999 — совместимы (второе — весь 1999)
            var full = new PartialDate(1999, 1, 5);
            var year = new PartialDate(1999);

            Assert.True(full.IsBeforeOrEqual(year));
            Assert.True(year.IsBeforeOrEqual(full));
        }

        [Fact]
        public void MonthAfterYearEnd_False()
        {
            // 1999-06 и 1999-01 — несовместимы (июнь позже января)
            var june = new PartialDate(1999, 6);
            var january = new PartialDate(1999, 1);

            Assert.False(june.IsBeforeOrEqual(january));
        }

        [Fact]
        public void DifferentYears_False()
        {
            // 1999 и 1998 — несовместимы (1999 позже 1998)
            var y1999 = new PartialDate(1999);
            var y1998 = new PartialDate(1998);

            Assert.False(y1999.IsBeforeOrEqual(y1998));
        }

        // --- Границы периодов: Earliest(this) <= Latest(other) ---

        [Fact]
        public void SameDay_True()
        {
            var a = new PartialDate(1999, 5, 7);
            var b = new PartialDate(1999, 5, 7);

            Assert.True(a.IsBeforeOrEqual(b));
            Assert.True(b.IsBeforeOrEqual(a));
        }

        [Fact]
        public void EarlierDay_True()
        {
            var earlier = new PartialDate(1999, 5, 7);
            var later = new PartialDate(1999, 5, 8);

            Assert.True(earlier.IsBeforeOrEqual(later));
        }

        [Fact]
        public void LaterDay_False()
        {
            var earlier = new PartialDate(1999, 5, 7);
            var later = new PartialDate(1999, 5, 8);

            Assert.False(later.IsBeforeOrEqual(earlier));
        }

        [Fact]
        public void YearOnly_OverlapsAnyDateInYear_True()
        {
            // 1999-12-31 всё ещё в пределах периода 1999
            Assert.True(new PartialDate(1999, 12, 31).IsBeforeOrEqual(new PartialDate(1999)));
            Assert.True(new PartialDate(1999, 1, 1).IsBeforeOrEqual(new PartialDate(1999)));
        }

        [Fact]
        public void YearMonth_OverlapsAnyDateInMonth_True()
        {
            // 1999-05-31 всё ещё в пределах периода 1999-05
            Assert.True(new PartialDate(1999, 5, 31).IsBeforeOrEqual(new PartialDate(1999, 5)));
            Assert.True(new PartialDate(1999, 5, 1).IsBeforeOrEqual(new PartialDate(1999, 5)));
        }

        [Fact]
        public void YearOnly_BeforeLaterYear_False()
        {
            Assert.False(new PartialDate(1999).IsBeforeOrEqual(new PartialDate(1998)));
        }

        [Fact]
        public void YearOnly_EqualsSameYear_True()
        {
            var a = new PartialDate(1999);
            var b = new PartialDate(1999);

            Assert.True(a.IsBeforeOrEqual(b));
            Assert.True(b.IsBeforeOrEqual(a));
        }

        // --- Отличие от CompareTo: там порядок точности, здесь — пересечение периодов ---

        [Fact]
        public void YearOnly_IsBeforeOrEqual_FullDateInSameYear_True()
        {
            // CompareTo: 1999 < 1999-05-07 (год «меньше»)
            // IsBeforeOrEqual: 1999 как период [1999-01-01..1999-12-31] пересекается с 1999-05-07
            var year = new PartialDate(1999);
            var full = new PartialDate(1999, 5, 7);

            Assert.True(year.CompareTo(full) < 0);
            Assert.True(year.IsBeforeOrEqual(full));   // ← период
            Assert.True(full.IsBeforeOrEqual(year));   // ← период
        }

        [Fact]
        public void YearMonth_IsBeforeOrEqual_FullDateInSameMonth_True()
        {
            var yearMonth = new PartialDate(1999, 5);
            var full = new PartialDate(1999, 5, 31);

            Assert.True(yearMonth.CompareTo(full) < 0);
            Assert.True(yearMonth.IsBeforeOrEqual(full));
            Assert.True(full.IsBeforeOrEqual(yearMonth));
        }

        // --- Симметрия на непересекающихся периодах ---

        [Theory]
        [InlineData("1999", "1998", false)]        // 1999 позже 1998
        [InlineData("1999-06", "1999-01", false)]  // июнь позже января
        [InlineData("1999-05-07", "1999-05-08", true)]
        [InlineData("1999-05-08", "1999-05-07", false)]
        [InlineData("1999-05-07", "1999-05-07", true)]
        [InlineData("1999", "1999-12-31", true)]
        [InlineData("1999-12-31", "1999", true)]
        [InlineData("1999-12", "1999", true)]
        [InlineData("1999", "1999-12", true)]
        public void IsBeforeOrEqual_Table(string left, string right, bool expected)
        {
            var a = PartialDate.Parse(left);
            var b = PartialDate.Parse(right);

            Assert.Equal(expected, a.IsBeforeOrEqual(b));
        }

        [Fact]
        public void Unknown_InTable_AlwaysTrue()
        {
            foreach (var s in new[] { "unknown", "1999", "1999-05", "1999-05-07" })
            {
                var date = PartialDate.Parse(s);

                Assert.True(PartialDate.Unknown.IsBeforeOrEqual(date), $"Unknown <= {s}");
                Assert.True(date.IsBeforeOrEqual(PartialDate.Unknown), $"{s} <= Unknown");
            }
        }

        // --- CompareTo vs IsBeforeOrEqual — намеренное различие ---

        [Fact]
        public void CompareToAndIsBeforeOrEqual_AreIntentionallyDifferent()
        {
            var year = new PartialDate(1999);
            var full = new PartialDate(1999, 5, 7);

            // CompareTo: год «меньше» полной даты (пропущенный месяц = меньше любого)
            Assert.True(year.CompareTo(full) < 0);

            // IsBeforeOrEqual: трактует как периоды, они пересекаются в обе стороны
            Assert.True(year.IsBeforeOrEqual(full));
            Assert.True(full.IsBeforeOrEqual(year));
        }
    }
}
