namespace MusicService.Domain
{
    /// <summary>
    /// Качество дорожки.
    /// </summary>
    /// <param name="code"><inheritdoc cref="Code" path="/summary"/></param>
    /// <param name="order"><inheritdoc cref="Order" path="/summary"/></param>
    /// <exception cref="ArgumentException">Если <paramref name="code"/> пуст или состоит из пробелов.</exception>
    public sealed class Quality(string code, int order) : IEquatable<Quality>, IComparable<Quality>
    {
        /// <summary>
        /// Уникальный код качества. Хранится в нижнем регистре.
        /// <br/>
        /// Не может быть <c>null</c>, <c>empty</c>, <c>white spaces</c>.
        /// </summary>
        public string Code { get; } = !string.IsNullOrWhiteSpace(code)
                                    ? code.Trim().ToLowerInvariant()
                                    : throw new ArgumentException("Quality code cannot be empty", nameof(code));

        /// <summary>
        /// Порядок сортировки.
        /// </summary>
        public int Order { get; } = order;

        /// <inheritdoc/>
        public bool Equals(Quality? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            if (ReferenceEquals(Code, other.Code)) return true;
            return string.Equals(Code, other.Code, StringComparison.OrdinalIgnoreCase);
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is Quality other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Code);

        /// <inheritdoc/>
        public override string ToString() => Code;

        /// <inheritdoc/>
        public int CompareTo(Quality? other)
        {
            if (ReferenceEquals(this, other)) return 0;
            if (other is null) return 1;

            var orderComparison = Order.CompareTo(other.Order);
            if (orderComparison != 0) return orderComparison;

            return string.Compare(Code, other.Code, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Оператор равенства.
        /// </summary>
        public static bool operator ==(Quality? left, Quality? right) => Equals(left, right);

        /// <summary>
        /// Оператор неравенства.
        /// </summary>
        public static bool operator !=(Quality? left, Quality? right) =>  !(left == right);

        /// <summary>
        /// Оператор «меньше».
        /// </summary>
        public static bool operator <(Quality? left, Quality? right)
            => left is null ? right is not null : left.CompareTo(right) < 0;

        /// <summary>
        /// Оператор «меньше или равно».
        /// </summary>
        public static bool operator <=(Quality? left, Quality? right)
            => left is null || left.CompareTo(right) <= 0;

        /// <summary>
        /// Оператор «больше».
        /// </summary>
        public static bool operator >(Quality? left, Quality? right)
            => left is not null && left.CompareTo(right) > 0;

        /// <summary>
        /// Оператор «больше или равно».
        /// </summary>
        public static bool operator >=(Quality? left, Quality? right)
            => left is null ? right is null : left.CompareTo(right) >= 0;
    }
}
