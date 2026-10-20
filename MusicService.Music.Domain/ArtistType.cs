namespace MusicService.Music.Domain
{
    /// <summary>
    /// Тип исполнителя (человек, группа и т.д.).
    /// </summary>
    /// <param name="code"><inheritdoc cref="Code" path="/summary"/></param>
    /// <remarks>
    /// Конкретный набор кодов определяется справочником в хранилище; домен перечисляет
    /// только форму: непустая строка в нижнем регистре. <c>null</c>, пустая строка,
    /// пробелы и <c>"unknown"</c> (в любом регистре) канонизируются в <see cref="Unknown"/>.
    /// </remarks>
    public readonly struct ArtistType(string? code) : IEquatable<ArtistType>
    {
        private const string UNKNOWN_CODE = "unknown";

        /// <summary>
        /// Неизвестный тип исполнителя.
        /// </summary>
        public static readonly ArtistType Unknown = default;

        /// <summary>
        /// Код типа исполнителя.
        /// </summary>
        public string Code { get => field ?? string.Empty; } =
            string.IsNullOrWhiteSpace(code) ||
            string.Equals(code = code.Trim().ToLowerInvariant(), UNKNOWN_CODE, StringComparison.OrdinalIgnoreCase) ?
            string.Empty : code;

        /// <summary>
        /// <c>true</c>, если тип неизвестен.
        /// </summary>
        public bool IsUnknown => Code.Length == 0;

        /// <inheritdoc/>
        public bool Equals(ArtistType other) => string.Equals(Code, other.Code, StringComparison.OrdinalIgnoreCase);

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is ArtistType other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Code);

        /// <summary>
        /// Для <see cref="Unknown"/> — <c>"unknown"</c>, иначе код.
        /// </summary>
        /// <returns><see cref="Code"/>, для <see cref="Unknown"/> — <c>"unknown"</c></returns>
        public override string ToString() => IsUnknown ? UNKNOWN_CODE : Code;

        /// <summary>
        /// Оператор равенства.
        /// </summary>
        public static bool operator ==(ArtistType left, ArtistType right) => left.Equals(right);

        /// <summary>
        /// Оператор неравенства.
        /// </summary>
        public static bool operator !=(ArtistType left, ArtistType right) => !left.Equals(right);
    }
}
