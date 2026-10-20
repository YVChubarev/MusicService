namespace MusicService.Music.Domain
{
    /// <summary>
    /// Тип записи (например, studio, live, remix).
    /// </summary>
    /// <param name="code"><inheritdoc cref="Code" path="/summary"/></param>
    /// <remarks>
    /// Конкретный набор кодов определяется справочником в хранилище; домен перечисляет
    /// только форму: непустая строка в нижнем регистре. <c>null</c>, пустая строка,
    /// пробелы и <c>"unknown"</c> (в любом регистре) канонизируются в <see cref="Unknown"/>.
    /// </remarks>
    public readonly struct RecordType(string? code) : IEquatable<RecordType>
    {
        private const string UNKNOWN_CODE = "unknown";

        /// <summary>
        /// Неизвестный тип записи.
        /// </summary>
        public static readonly RecordType Unknown = default;

        /// <summary>
        /// Код типа записи.
        /// </summary>
        public string Code { get => field ?? string.Empty; } =
            string.IsNullOrWhiteSpace(code) ||
            string.Equals(code = code.Trim().ToLowerInvariant(), UNKNOWN_CODE, StringComparison.OrdinalIgnoreCase) ?
            string.Empty : code;

        /// <summary>
        /// <c>true</c>, если тип записи неизвестен.
        /// </summary>
        public bool IsUnknown => Code.Length == 0;

        /// <inheritdoc/>
        public bool Equals(RecordType other) => string.Equals(Code, other.Code, StringComparison.OrdinalIgnoreCase);

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is RecordType other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Code);

        /// <inheritdoc/>
        public override string ToString() => Code;
        
        /// <summary>
        /// Оператор равенства.
        /// </summary>
        public static bool operator ==(RecordType left, RecordType right) => left.Equals(right);

        /// <summary>
        /// Оператор неравенства.
        /// </summary>
        public static bool operator !=(RecordType left, RecordType right) => !left.Equals(right);
    }
}
