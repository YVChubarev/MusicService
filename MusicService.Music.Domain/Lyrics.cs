namespace MusicService.Music.Domain
{
    /// <summary>
    /// Текст песни (ссылка на него) с указанием формата.
    /// </summary>
    /// <param name="type"><inheritdoc cref="Type" path="/summary"/></param>
    /// <param name="url"><inheritdoc cref="Url" path="/summary"/></param>
    /// <exception cref="ArgumentException">Если <paramref name="url"/> пуст или состоит из пробелов.</exception>
    public sealed class Lyrics(LyricsType type, string url) : IEquatable<Lyrics>
    {
        /// <summary>
        /// Формат текста.
        /// </summary>
        public LyricsType Type { get; }
            = Enum.IsDefined(type)
            ? type
            : throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown LyricsType value.");

        /// <summary>
        /// Ссылка на файл с текстом.
        /// <br/>
        /// Не может быть <c>null</c>, <c>empty</c>, <c>white spaces</c>.
        /// </summary>
        public string Url { get; } = !string.IsNullOrWhiteSpace(url)
            ? url.Trim()
            : throw new ArgumentException("Url cannot be empty", nameof(url));

        /// <inheritdoc/>
        public bool Equals(Lyrics? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            return Type == other.Type
                && string.Equals(Url, other.Url, StringComparison.Ordinal);
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is Lyrics other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => HashCode.Combine(Type, StringComparer.Ordinal.GetHashCode(Url));

        /// <inheritdoc/>
        public override string ToString() => $"{Type}: {Url}";

        /// <summary>
        /// Оператор равенства.
        /// </summary>
        public static bool operator ==(Lyrics? left, Lyrics? right) => Equals(left, right);

        /// <summary>
        /// Оператор неравенства.
        /// </summary>
        public static bool operator !=(Lyrics? left, Lyrics? right) => !(left == right);
    }
}
