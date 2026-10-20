using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace MusicService.Music.Domain
{
    /// <summary>
    /// Дата с поддержкой частичной точности.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Дата может быть известна полностью (год, месяц, день), частично
    /// (только год или год и месяц) или быть неизвестной.
    /// Точность кодируется комбинацией заполненных полей:
    /// <see cref="Year"/> / <see cref="Month"/> / <see cref="Day"/>.
    /// </para>
    /// <para>
    /// <b>Инвариант:</b> <c>Day != 0 ⇒ Month != 0 ⇒ Year != 0</c>.
    /// Обратное неверно: год может быть известен без месяца, месяц — без дня.
    /// Невозможные комбинации (например, день без года) не создаются:
    /// конструкторы и фабрики это исключают.
    /// </para>
    /// <para>
    /// Неизвестная дата представляется значением <see cref="Unknown"/>
    /// (синоним <c>default(PartialDate)</c>) и сериализуется как строка <c>"unknown"</c>.
    /// </para>
    /// </remarks>
    public readonly struct PartialDate : IParsable<PartialDate>, ISpanParsable<PartialDate>, IEquatable<PartialDate>, IComparable<PartialDate>
    {
        private const int MIN_YEAR = 1;
        private const int MAX_YEAR = 9999;
        private const int MIN_MONTH = 1;
        private const int MAX_MONTH = 12;
        private const string UNKNOWN_STRING = "unknown";

        /// <summary>
        /// Неизвестная дата (синоним <c>default(PartialDate)</c>).
        /// </summary>
        /// 
        public static readonly PartialDate Unknown = default;

        /// <summary>
        /// Год, если известен, иначе 0.
        /// </summary>
        public int Year{ get; }

        /// <summary>
        /// Месяц, если известен, иначе 0.
        /// </summary>
        public int Month { get; }

        /// <summary>
        /// День, если известен, иначе 0.
        /// </summary>
        public int Day { get; }

        /// <summary>
        /// Известен ли год.
        /// </summary>
        public bool HasYear => ValidateYear(Year);

        /// <summary>
        /// Известен ли месяц.
        /// </summary>
        public bool HasMonth => HasYear && ValidateMonth(Month);

        /// <summary>
        /// Известен ли день.
        /// </summary>
        public bool HasDay => HasMonth && ValidateDay(Year, Month, Day);

        /// <summary>
        /// Самая ранняя возможная дата периода.
        /// </summary>
        /// <remarks>
        /// Для частичных дат — начало периода:
        /// <c>1999</c> → <c>1999-01-01</c>, <c>1999-05</c> → <c>1999-05-01</c>.
        /// <br/>
        /// Это <b>не то же самое</b>, что <see cref="CompareTo"/>:
        /// <see cref="CompareTo"/> трактует пропущенные компоненты как «меньше любого значения»
        /// (для стабильной сортировки), а <see cref="Earliest"/> — как «начало диапазона»
        /// (для проверки пересечения периодов).
        /// </remarks>
        /// <returns><see cref="DateOnly.MinValue"/>, если дата неизвестна.</returns>
        public DateOnly Earliest
            => HasYear ? new(Year, HasMonth ? Month : MIN_MONTH, HasDay ? Day : 1) : DateOnly.MinValue;

        /// <summary>
        /// Самая поздняя возможная дата периода.
        /// </summary>
        /// <remarks>
        /// Для частичных дат — конец периода:
        /// <c>1999</c> → <c>1999-12-31</c>, <c>1999-05</c> → <c>1999-05-31</c>.
        /// </remarks>
        /// <returns><see cref="DateOnly.MaxValue"/>, если дата неизвестна.</returns>
        public DateOnly Latest
        {
            get
            {
                if (!HasYear) return DateOnly.MaxValue;
                var month = HasMonth ? Month : MAX_MONTH;
                var day = HasDay ? Day : DateTime.DaysInMonth(Year, month);
                return new DateOnly(Year, month, day);
            }
        }

        ///<inheritdoc cref="PartialDate(int, int, int)"/>
        public PartialDate() { }

        ///<inheritdoc cref="PartialDate(int, int, int)"/>
        public PartialDate(int year)
        {
            Year = ValidateYear(year) ? year
                 : throw new ArgumentOutOfRangeException(nameof(year), $"{nameof(Year)} must be between {MIN_YEAR} and {MAX_YEAR}.");
        }

        ///<inheritdoc cref="PartialDate(int, int, int)"/>
        public PartialDate(int year, int month) : this(year)
        {
            Month = ValidateMonth(month) ? month
                  : throw new ArgumentOutOfRangeException(nameof(month), $"{nameof(Month)} must be between {MIN_MONTH} and {MAX_MONTH}.");
        }

        /// <inheritdoc cref="PartialDate"/>
        /// <param name="year">
        /// <inheritdoc cref="Year" path="/summary"/>
        /// Допустимый диапазон [1 - 9999].
        /// При выходе за пределы диапазона будет вызвано <see cref="ArgumentOutOfRangeException"/>.
        /// </param>
        /// <param name="month">
        /// <inheritdoc cref="Month" path="/summary"/>
        /// Допустимый диапазон [1 - 12].
        /// При выходе за пределы диапазона будет вызвано <see cref="ArgumentOutOfRangeException"/>.
        /// <br/>
        /// Нельзя устанавливать значение, если не установлено значение для <paramref name="year"/>.
        /// В противном случае будет вызвано <see cref="ArgumentException"/>.
        /// </param>
        /// <param name="day">
        /// <inheritdoc cref="Day" path="/summary"/>
        /// Число должно быть положительным, но не превышать количество дней в выбранном месяце.
        /// При выходе за пределы диапазона будет вызвано <see cref="ArgumentOutOfRangeException"/>.
        /// <br/>
        /// Нельзя устанавливать значение, если не установлено значение для <paramref name="year"/> или <paramref name="month"/>.
        /// В противном случае будет вызвано <see cref="ArgumentException"/>.
        /// </param>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public PartialDate(int year, int month, int day) : this(year, month)
        {
            Day = ValidateDay(year, month, day) ? day
                : throw new ArgumentOutOfRangeException(nameof(day), $"Day must be between 1 and {DateTime.DaysInMonth(year, month)} for {year}-{month:D2}.");
        }

        /// <summary>
        /// Создаёт полную дату (год, месяц, день) из <see cref="DateOnly"/>.
        /// </summary>
        /// <param name="date">Дата.</param>
        public PartialDate(DateOnly date) : this(date.Year, date.Month, date.Day) { }

        /// <summary>
        /// Создаёт полную дату (год, месяц, день) из <see cref="DateTime"/>.
        /// Время игнорируется.
        /// </summary>
        /// <param name="dateTime">Дата и время.</param>
        public PartialDate(DateTime dateTime) : this(dateTime.Year, dateTime.Month, dateTime.Day) { }

        /// <summary>
        /// Проверяет, что текущая дата не позже <paramref name="other"/> с учётом частичной точности.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Частичные даты трактуются как периоды. Сравнение идёт по границам:
        /// <c>Earliest(this) &lt;= Latest(other)</c>.
        /// </para>
        /// <para>
        /// Если хотя бы одна из дат неизвестна (<see cref="Unknown"/>), ограничение не накладывается
        /// и метод возвращает <c>true</c>.
        /// </para>
        /// <para>
        /// Примеры:
        /// <list type="bullet">
        ///   <item><c>1999-01-05</c> и <c>1999</c> — совместимы (второе — весь 1999).</item>
        ///   <item><c>1999-06</c> и <c>1999-01</c> — несовместимы (июнь позже января).</item>
        ///   <item><c>1999</c> и <c>1998</c> — несовместимы (1999 позже 1998).</item>
        /// </list>
        /// </para>
        /// </remarks>
        public bool IsBeforeOrEqual(PartialDate other) => Earliest <= other.Latest;

        /// <inheritdoc/>
        public bool Equals(PartialDate other)
        {
            if (!HasYear && !other.HasYear) return true;
            if (Year != other.Year) return false;
            if (!HasMonth && !other.HasMonth) return true;
            if (Month != other.Month) return false;
            if (!HasDay && !other.HasDay) return true;
            return Day == other.Day;
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is PartialDate other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode()
            => HashCode.Combine(HasYear ? Year : 0, HasMonth ? Month : 0, HasDay ? Day : 0);

        /// <summary>
        /// Сравнивает текущую дату с другой.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Неизвестная дата (<see cref="Unknown"/>) считается меньше любой известной даты.
        /// Две неизвестные даты равны.
        /// </para>
        /// <para>
        /// Известные даты сравниваются по году, затем по месяцу, затем по дню.
        /// Пропущенные компоненты считаются меньшими любого значения (для стабильной сортировки):
        /// <c>1999 &lt; 1999-01 &lt; 1999-01-01 &lt; 1999-01-15 &lt; 1999-02 &lt; ...</c>.
        /// </para>
        /// <para>
        /// Для проверки совместимости двух частичных дат (например, начала и конца периода)
        /// используйте <see cref="IsBeforeOrEqual"/>, где частичные даты трактуются как диапазоны.
        /// </para>
        /// </remarks>
        public int CompareTo(PartialDate other)
        {
            if (!HasYear && !other.HasYear) return 0; // у обоих неизвестен год - равны.
            var yearComparison = Year.CompareTo(other.Year);
            if (yearComparison != 0) return yearComparison; // различаются по году - не равны.

            if (!HasMonth && !other.HasMonth) return 0; // у обоих неизвестен месяц - равны.
            var monthComparison = Month.CompareTo(other.Month);
            if (monthComparison != 0) return monthComparison; // различаются по месяцу - не равны.

            if (!HasDay && !other.HasDay) return 0; // у обоих неизвестен день - равны.
            return Day.CompareTo(other.Day);
        }

        /// <summary>
        /// Разбирает <c>yyyy</c>, <c>yyyy-MM</c>, <c>yyyy-MM-dd</c> или <c>"unknown"</c>, если дата неизвестна.
        /// Разделителем может быть только <c>'-'</c>, <c>'/'</c> или <c>'.'</c>; текстовые месяцы не поддерживаются.
        /// </summary>
        /// <exception cref="FormatException">Если строка не может быть разобрана.</exception>
        public static PartialDate Parse(ReadOnlySpan<char> s, IFormatProvider? provider = null)
            => TryParse(s, provider, out var r)
             ? r
             : throw new FormatException($"Cannot parse '{s}' as {nameof(PartialDate)}.");

        /// <inheritdoc cref="Parse(ReadOnlySpan{char}, IFormatProvider?)"/>
        /// <remarks>
        /// При возврате <c>false</c> значение <paramref name="result"/> равно <see cref="Unknown"/>.
        /// Пустая строка невалидна — используйте <c>"unknown"</c> для неизвестной даты.
        /// </remarks>
        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out PartialDate result)
        {
            result = Unknown;

            if (s.IsEmpty)
                return false;

            // "unknown" (без учёта регистра) — неизвестная дата.
            if (s.Equals(UNKNOWN_STRING, StringComparison.OrdinalIgnoreCase))
                return true;

            int year = 0, month = 0, day = 0;
            int count = 0;          // сколько компонентов уже разобрано
            int digitStart = -1;    // начало текущего числа (-1 — числа ещё нет)

            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];

                if (char.IsDigit(c))
                {
                    // Накапливаем число: запоминаем только начало.
                    if (digitStart < 0)
                        digitStart = i;
                    continue;
                }

                if (IsSeparator(c))
                {
                    // Разделитель, когда числа ещё нет — ошибка.
                    // Это покрывает: ведущий разделитель ("-1999"),
                    // несколько подряд ("1999--05") и хвостовой ("1999-").
                    if (digitStart < 0)
                        return false;

                    // Разбираем накопленное число.
                    if (!int.TryParse(s[digitStart..i], NumberStyles.None, CultureInfo.InvariantCulture, out var n))
                        return false;

                    switch (count)
                    {
                        case 0: year = n; break;
                        case 1: month = n; break;
                        case 2: day = n; break;
                        default: return false; // 4-й компонент недопустим
                    }
                    count++;

                    if (count == 3)
                        return false; // после дня разделитель уже недопустим

                    digitStart = -1; // сбрасываем, ждём следующее число
                    continue;
                }

                return false;
            }

            // Если digitStart < 0 — строка закончилась разделителем ("1999-") — ошибка.
            if (digitStart < 0)
                return false;

            if (!int.TryParse(s[digitStart..], NumberStyles.None, CultureInfo.InvariantCulture, out var last))
                return false;

            switch (count)
            {
                case 0: year = last; break;
                case 1: month = last; break;
                case 2: day = last; break;
                default: return false;
            }
            count++;

            if (count == 0)
                return false;

            if (!ValidateYear(year))
                return false;

            if (count >= 2 && !ValidateMonth(month))
                return false;

            if (count == 3 && !ValidateDay(year, month, day))
                return false;

            result = count switch
            {
                1 => new PartialDate(year),
                2 => new PartialDate(year, month),
                3 => new PartialDate(year, month, day),
                _ => Unknown
            };

            return true;
        }

        /// <inheritdoc cref="Parse(ReadOnlySpan{char}, IFormatProvider?)"/>
        public static PartialDate Parse(string s, IFormatProvider? provider = null)
            => Parse(s.AsSpan(), provider);

        /// <inheritdoc cref="TryParse(ReadOnlySpan{char}, IFormatProvider?, out PartialDate)"/>
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out PartialDate result)
        {
            if (s is null) { result = Unknown; return false; }
            return TryParse(s.AsSpan(), provider, out result);
        }

        /// <summary>
        /// Возвращает yyyy, yyyy-MM, yyyy-MM-dd или <c>"unknown"</c>, если дата неизвестна.
        /// </summary>
        public override string ToString()
        {
            if (!HasYear) return UNKNOWN_STRING;
            if (!HasMonth) return $"{Year:d4}";
            if (!HasDay) return $"{Year:d4}-{Month:d2}";
            return $"{Year:d4}-{Month:d2}-{Day:d2}";
        }

        /// <summary>
        /// Преобразует <see cref="DateOnly"/> в полную <see cref="PartialDate"/>.
        /// </summary>
        public static explicit operator PartialDate(DateOnly date) => new(date);

        /// <summary>
        /// Преобразует <see cref="DateTime"/> в полную <see cref="PartialDate"/>.
        /// Время игнорируется.
        /// </summary>
        public static explicit operator PartialDate(DateTime dateTime) => new(dateTime);

        /// <summary>
        /// Преобразует <see cref="PartialDate"/> в <see cref="DateOnly"/>.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Если дата неполная (не известны месяц или день) или неизвестна (<see cref="Unknown"/>).
        /// </exception>
        public static explicit operator DateOnly(PartialDate date)
        {
            if (!(date.HasYear && date.HasMonth && date.HasDay))
                throw new InvalidOperationException(
                    $"Cannot convert partial date '{date}' to {nameof(DateOnly)}: year, month or day is unknown.");
            return new DateOnly(date.Year, date.Month, date.Day);
        }

        /// <summary>
        /// Преобразует <see cref="PartialDate"/> в <see cref="DateTime"/> со временем 00:00:00.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Если дата неполная (не известны месяц или день) или неизвестна (<see cref="Unknown"/>).
        /// </exception>
        public static explicit operator DateTime(PartialDate date)
        {
            if (!(date.HasYear && date.HasMonth && date.HasDay))
                throw new InvalidOperationException(
                    $"Cannot convert partial date '{date}' to {nameof(DateTime)}: year, month or day is unknown.");
            return new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, DateTimeKind.Unspecified);
        }

        /// <summary>
        /// Оператор равенства.
        /// </summary>
        public static bool operator ==(PartialDate left, PartialDate right) => left.Equals(right);

        /// <summary>
        /// Оператор неравенства.
        /// </summary>
        public static bool operator !=(PartialDate left, PartialDate right) => !(left == right);

        /// <summary>
        /// Оператор «меньше».
        /// </summary>
        public static bool operator <(PartialDate left, PartialDate right) => left.CompareTo(right) < 0;

        /// <summary>
        /// Оператор «больше».
        /// </summary>
        public static bool operator >(PartialDate left, PartialDate right) => left.CompareTo(right) > 0;

        /// <summary>
        /// Оператор «меньше или равно».
        /// </summary>
        public static bool operator <=(PartialDate left, PartialDate right) => left.CompareTo(right) <= 0;

        /// <summary>
        /// Оператор «больше или равно».
        /// </summary>
        public static bool operator >=(PartialDate left, PartialDate right) => left.CompareTo(right) >= 0;

        private static bool IsSeparator(char c) => c is '-' or '/' or '.';

        private static bool ValidateYear(int value) => value >= MIN_YEAR && value <= MAX_YEAR;

        private static bool ValidateMonth(int value) => value >= MIN_MONTH && value <= MAX_MONTH;

        private static bool ValidateDay(int year, int month, int day) => day > 0 && day <= DateTime.DaysInMonth(year, month);

    }
}
