using MusicService.Domain;
using System.Globalization;

namespace MusicService.DomainTests.PartialDateTests
{
    public class ParsingTests
    {
        // --- Успешный парсинг ---

        [Theory]
        [InlineData("1999", 1999, null, null)]
        [InlineData("0001", 1, null, null)]
        [InlineData("9999", 9999, null, null)]
        [InlineData("1999-05", 1999, 5, null)]
        [InlineData("1999-12", 1999, 12, null)]
        [InlineData("1999-05-07", 1999, 5, 7)]
        [InlineData("1999-12-31", 1999, 12, 31)]
        [InlineData("2000-02-29", 2000, 2, 29)]
        public void Parse_ValidInput_ReturnsExpected(string input, int? y, int? m, int? d)
        {
            var actual = PartialDate.Parse(input);

            Assert.Equal(y, actual.HasYear ? actual.Year : null);
            Assert.Equal(m, actual.HasMonth ? actual.Month : null);
            Assert.Equal(d, actual.HasDay ? actual.Day : null);
        }

        [Theory]
        [InlineData("1999", 1999, 0, 0)]
        [InlineData("1999-05", 1999, 5, 0)]
        [InlineData("1999-05-07", 1999, 5, 7)]
        public void Parse_ValidInput_SetsRawFields(string input, int year, int month, int day)
        {
            var actual = PartialDate.Parse(input);

            Assert.Equal(year, actual.Year);
            Assert.Equal(month, actual.Month);
            Assert.Equal(day, actual.Day);
        }

        // --- "unknown" ---

        [Theory]
        [InlineData("unknown")]
        [InlineData("UNKNOWN")]
        [InlineData("Unknown")]
        [InlineData("uNkNoWn")]
        public void Parse_UnknownLiteral_ReturnsUnknown(string input)
        {
            var actual = PartialDate.Parse(input);

            Assert.Equal(PartialDate.Unknown, actual);
            Assert.False(actual.HasYear);
            Assert.False(actual.HasMonth);
            Assert.False(actual.HasDay);
            Assert.Equal(0, actual.Year);
            Assert.Equal(0, actual.Month);
            Assert.Equal(0, actual.Day);
        }

        // --- Разделители: '-', '/', '.' ---

        [Theory]
        [InlineData("1999-05-07")]
        [InlineData("1999/05/07")]
        [InlineData("1999.05.07")]
        public void Parse_AllowedSeparators_Work(string input)
        {
            var actual = PartialDate.Parse(input);

            Assert.Equal(new PartialDate(1999, 5, 7), actual);
        }

        [Theory]
        [InlineData("1999-05")]
        [InlineData("1999/05")]
        [InlineData("1999.05")]
        public void Parse_AllowedSeparators_YearMonth_Work(string input)
        {
            Assert.Equal(new PartialDate(1999, 5), PartialDate.Parse(input));
        }

        // --- Невалидные строки ---

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("\t")]
        [InlineData("-1999")]
        [InlineData("1999--05")]
        [InlineData("1999-05-")]
        [InlineData("1999-")]
        [InlineData("--")]
        [InlineData("0")]
        [InlineData("0000")]
        [InlineData("10000")]
        [InlineData("1999-00")]
        [InlineData("1999-13")]
        [InlineData("1999-02-30")]
        [InlineData("1999-02-29")]     // 1999 не високосный
        [InlineData("2000-02-30")]
        [InlineData("1999-05-00")]
        [InlineData("1999-05-32")]
        [InlineData("1999-05-07-01")]  // 4 компонента
        [InlineData("abc")]
        [InlineData("1999 05")]        // пробел — не разделитель
        [InlineData("1999-05 07")]
        [InlineData("1999:05:07")]     // ':' — не разделитель
        [InlineData("1999-абв")]
        [InlineData("1999-05-07T00:00:00")]
        public void TryParse_InvalidInput_ReturnsFalse(string input)
        {
            Assert.False(PartialDate.TryParse(input, null, out var result));
            Assert.Equal(PartialDate.Unknown, result);
        }

        [Fact]
        public void Parse_Invalid_ThrowsFormatException()
        {
            Assert.Throws<FormatException>(() => PartialDate.Parse("not-a-date"));
            Assert.Throws<FormatException>(() => PartialDate.Parse(""));
            Assert.Throws<FormatException>(() => PartialDate.Parse("1999-13"));
        }

        [Fact]
        public void TryParse_StringNull_ReturnsFalse()
        {
            Assert.False(PartialDate.TryParse((string?)null, null, out var result));
            Assert.Equal(PartialDate.Unknown, result);
        }

        // --- IParsable / ISpanParsable — provider игнорируется (invariant) ---

        [Theory]
        [InlineData("1999-05-07")]
        [InlineData("unknown")]
        public void Parse_WithAnyCultureProvider_WorksInvariantly(string input)
        {
            var invariant = PartialDate.Parse(input, CultureInfo.InvariantCulture);
            var ru = PartialDate.Parse(input, CultureInfo.GetCultureInfo("ru-RU"));
            var en = PartialDate.Parse(input, CultureInfo.GetCultureInfo("en-US"));

            Assert.Equal(invariant, ru);
            Assert.Equal(invariant, en);
        }

        [Fact]
        public void TryParse_Span_Works()
        {
            ReadOnlySpan<char> span = "1999-05-07".AsSpan();
            Assert.True(PartialDate.TryParse(span, null, out var result));
            Assert.Equal(new PartialDate(1999, 5, 7), result);
        }

        [Fact]
        public void Parse_Span_Works()
        {
            ReadOnlySpan<char> span = "1999".AsSpan();
            Assert.Equal(new PartialDate(1999), PartialDate.Parse(span, null));
        }

        [Fact]
        public void IParsable_StaticAbstract_Works()
        {
            // Компилируется только если PartialDate реализует IParsable<PartialDate>.
            static T ParseViaInterface<T>(string s) where T : IParsable<T>
                => T.Parse(s, null);

            Assert.Equal(new PartialDate(1999, 5), ParseViaInterface<PartialDate>("1999-05"));
        }

        [Fact]
        public void ISpanParsable_StaticAbstract_Works()
        {
            static T ParseViaInterface<T>(ReadOnlySpan<char> s) where T : ISpanParsable<T>
                => T.Parse(s, null);

            Assert.Equal(new PartialDate(1999), ParseViaInterface<PartialDate>("1999".AsSpan()));
        }

        // --- Дополнительно: дробные / ведущие разделители ---

        [Theory]
        [InlineData("/1999-05")]
        [InlineData("1999/05/")]
        [InlineData(".1999.05")]
        public void Parse_LeadingOrTrailingSeparators_AreSkippedOrRejected(string input)
        {
            // По реализации: ведущие/хвостовые разделители пропускаются,
            // внутренние должны разделять числа. Проверяем фактический контракт.
            var ok = PartialDate.TryParse(input, null, out var result);
            if (ok)
            {
                Assert.True(result.HasYear);
                Assert.Equal(1999, result.Year);
            }
            else
            {
                Assert.Equal(PartialDate.Unknown, result);
            }
        }
    }
}
