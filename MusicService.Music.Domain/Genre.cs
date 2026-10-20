namespace MusicService.Music.Domain
{
    /// <summary>
    /// Жанр.
    /// </summary>
    /// <param name="code"><inheritdoc cref="Code" path="/summary"/></param>
    /// <remarks>
    /// Конкретный набор кодов определяется справочником в хранилище; домен перечисляет
    /// только форму: непустая строка в нижнем регистре. <c>null</c>, пустая строка,
    /// пробелы и <c>"unknown"</c> (в любом регистре) канонизируются в <see cref="Unknown"/>.
    /// </remarks>
    public readonly struct Genre(string? code) : IEquatable<Genre>
    {
        private const string UNKNOWN_CODE = "unknown";

        /// <summary>
        /// Неизвестный жанр.
        /// </summary>
        public static readonly Genre Unknown = default;

        /// <summary>
        /// Код жанра.
        /// </summary>
        public string Code { get => field ?? string.Empty; } =
            string.IsNullOrWhiteSpace(code) ||
            string.Equals(code = code.Trim().ToLowerInvariant(), UNKNOWN_CODE, StringComparison.OrdinalIgnoreCase) ?
            string.Empty : code;

        /// <summary>
        /// <c>true</c>, если жанр неизвестен.
        /// </summary>
        public bool IsUnknown => Code.Length == 0;

        /// <inheritdoc/>
        public bool Equals(Genre other) => string.Equals(Code, other.Code, StringComparison.OrdinalIgnoreCase);

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is Genre other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Code);

        /// <inheritdoc/>
        public override string ToString() => Code;

        /// <summary>
        /// Оператор равенства.
        /// </summary>
        public static bool operator ==(Genre left, Genre right) => left.Equals(right);

        /// <summary>
        /// Оператор неравенства.
        /// </summary>
        public static bool operator !=(Genre left, Genre right) => !left.Equals(right);
    }
}
