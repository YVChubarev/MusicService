namespace MusicService.Domain
{
    /// <summary>
    /// Жанр.
    /// </summary>
    /// <param name="code"><inheritdoc cref="Code" path="/summary"/></param>
    /// <exception cref="ArgumentException">Если <paramref name="code"/> пуст или состоит из пробелов.</exception>
    public sealed class Genre(string code) : IEquatable<Genre>
    {
        /// <summary>
        /// Уникальный код жанра. Хранится в нижнем регистре.
        /// <br/>
        /// Не может быть <c>null</c>, <c>empty</c>, <c>white spaces</c>.
        /// </summary>
        public string Code { get; } = !string.IsNullOrWhiteSpace(code)
                                    ? code.Trim().ToLowerInvariant()
                                    : throw new ArgumentException("Genre code cannot be empty", nameof(code));

        /// <inheritdoc/>
        public bool Equals(Genre? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            if (ReferenceEquals(Code, other.Code)) return true;
            return string.Equals(Code, other.Code, StringComparison.OrdinalIgnoreCase);
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is Genre other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Code);

        /// <inheritdoc/>
        public override string ToString() => Code;

        /// <summary>
        /// Оператор равенства.
        /// </summary>
        public static bool operator ==(Genre? left, Genre? right) => Equals(left, right);

        /// <summary>
        /// Оператор неравенства.
        /// </summary>
        public static bool operator !=(Genre? left, Genre? right) => !(left == right);
    }
}
