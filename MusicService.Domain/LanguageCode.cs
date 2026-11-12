namespace MusicService.Domain
{
    /// <summary>
    /// <inheritdoc cref="Code" path="/summary"/>
    /// </summary>
    /// <param name="code"><inheritdoc cref="Code" path="/summary"/></param>
    /// <exception cref="ArgumentException">Если <paramref name="code"/> пуст, состоит из пробелов, состоит не из 2 латинских символов.</exception>
    /// <exception cref="ArgumentNullException"/>
    public sealed class LanguageCode(string code) : IEquatable<LanguageCode>
    {
        /// <summary>
        /// Код языка (ISO 639-1, например "ru", "en"). Хранится в нижнем регистре.
        /// <br/>
        /// Должен быть строго из 2 символов.
        /// </summary>
        public string Code { get; } = ValidateAndNormalize(code);

        /// <inheritdoc/>
        public bool Equals(LanguageCode? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            if (ReferenceEquals(Code, other.Code)) return true;
            return string.Equals(Code, other.Code, StringComparison.OrdinalIgnoreCase);
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is LanguageCode other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Code);

        /// <inheritdoc/>
        public override string ToString() => Code;

        /// <summary>
        /// Оператор равенства.
        /// </summary>
        public static bool operator ==(LanguageCode? left, LanguageCode? right) => Equals(left, right);

        /// <summary>
        /// Оператор неравенства.
        /// </summary>
        public static bool operator !=(LanguageCode? left, LanguageCode? right) => !(left == right);

        private static string ValidateAndNormalize(string code)
        {
            if (code is null) throw new ArgumentNullException(nameof(code));
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException($"{nameof(LanguageCode)} cannot be empty.", nameof(code));
            var trimmed = code.Trim().ToLowerInvariant();
            if (trimmed.Length != 2 || !trimmed.All(char.IsAsciiLetterLower))
                throw new ArgumentException($"{nameof(LanguageCode)} must be exactly 2 ISO 639-1 letters.", nameof(code));
            return trimmed;
        }
    }
}
