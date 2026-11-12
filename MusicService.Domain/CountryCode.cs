namespace MusicService.Domain
{
    /// <summary>
    /// <inheritdoc cref="Code" path="/summary"/>
    /// </summary>
    /// <param name="code"><inheritdoc cref="Code" path="/summary"/></param>
    /// <exception cref="ArgumentException">Если <paramref name="code"/> пуст, состоит из пробелов, состоит не из 2 латинских символов.</exception>
    /// <exception cref="ArgumentNullException"/>
    public sealed class CountryCode(string code) : IEquatable<CountryCode>
    {
        /// <summary>
        /// Код страны (ISO 3166-1 alpha-2, например "GB", "US"). Хранится в верхнем регистре.
        /// <br/>
        /// Должен быть строго из 2 символов.
        /// </summary>
        public string Code { get; } = ValidateAndNormalize(code);

        /// <inheritdoc/>
        public bool Equals(CountryCode? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            if (ReferenceEquals(Code, other.Code)) return true;
            return string.Equals(Code, other.Code, StringComparison.OrdinalIgnoreCase);
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is CountryCode other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Code);

        /// <inheritdoc/>
        public override string ToString() => Code;

        /// <summary>
        /// Оператор равенства.
        /// </summary>
        public static bool operator ==(CountryCode? left, CountryCode? right) => Equals(left, right);

        /// <summary>
        /// Оператор неравенства.
        /// </summary>
        public static bool operator !=(CountryCode? left, CountryCode? right) => !(left == right);

        private static string ValidateAndNormalize(string code)
        {
            if (code is null) throw new ArgumentNullException(nameof(code));
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException($"{nameof(CountryCode)} cannot be empty.", nameof(code));
            var trimmed = code.Trim().ToUpperInvariant();
            if (trimmed.Length != 2 || !trimmed.All(char.IsAsciiLetterUpper))
                throw new ArgumentException($"{nameof(CountryCode)} must be exactly 2 ISO 3166-1 alpha-2 letters.", nameof(code));
            return trimmed;
        }
    }
}
