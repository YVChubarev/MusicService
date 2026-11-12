namespace MusicService.Domain
{
    /// <summary>
    /// Тип записи (например, studio, live, remix).
    /// </summary>
    /// <param name="code"><inheritdoc cref="Code" path="/summary"/></param>
    /// <exception cref="ArgumentException">Если <paramref name="code"/> пуст или состоит из пробелов.</exception>
    public sealed class RecordType(string code) : IEquatable<RecordType>
    {
        /// <summary>
        /// Уникальный код типа записи. Хранится в нижнем регистре.
        /// <br/>
        /// Не может быть <c>null</c>, <c>empty</c>, <c>white spaces</c>.
        /// </summary>
        public string Code { get; } = !string.IsNullOrWhiteSpace(code)
                                    ? code.Trim().ToLowerInvariant()
                                    : throw new ArgumentException("RecordType code cannot be empty", nameof(code));

        /// <inheritdoc/>
        public bool Equals(RecordType? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            if (ReferenceEquals(Code, other.Code)) return true;
            return string.Equals(Code, other.Code, StringComparison.OrdinalIgnoreCase);
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is RecordType other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Code);

        /// <inheritdoc/>
        public override string ToString() => Code;

        /// <summary>
        /// Оператор равенства.
        /// </summary>
        public static bool operator ==(RecordType? left, RecordType? right) => Equals(left, right);

        /// <summary>
        /// Оператор неравенства.
        /// </summary>
        public static bool operator !=(RecordType? left, RecordType? right) => !(left == right);
    }
}
