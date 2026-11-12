namespace MusicService.Domain
{
    /// <summary>
    /// Тип исполнителя (человек, группа и т.д.).
    /// </summary>
    /// <param name="code"><inheritdoc cref="Code" path="/summary"/></param>
    /// <exception cref="ArgumentException">Если <paramref name="code"/> пуст или состоит из пробелов.</exception>
    public sealed class ArtistType(string code) : IEquatable<ArtistType>
    {
        /// <summary>
        /// Уникальный код жанра. Хранится в нижнем регистре.
        /// <br/>
        /// Не может быть <c>null</c>, <c>empty</c>, <c>white spaces</c>.
        /// </summary>
        public string Code { get; } = !string.IsNullOrWhiteSpace(code)
                                    ? code.Trim().ToLowerInvariant()
                                    : throw new ArgumentException("ArtistType code cannot be empty", nameof(code));

        /// <inheritdoc/>
        public bool Equals(ArtistType? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            if (ReferenceEquals(Code, other.Code)) return true;
            return string.Equals(Code, other.Code, StringComparison.OrdinalIgnoreCase);
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is ArtistType other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Code);

        /// <inheritdoc/>
        public override string ToString() => Code;

        /// <summary>
        /// Оператор равенства.
        /// </summary>
        public static bool operator ==(ArtistType? left, ArtistType? right) => Equals(left, right);

        /// <summary>
        /// Оператор неравенства.
        /// </summary>
        public static bool operator !=(ArtistType? left, ArtistType? right) => !(left == right);
    }
}
