namespace MusicService.Domain
{
    /// <summary>
    /// Сущность файла.
    /// </summary>
    /// <param name="url"><inheritdoc cref="Url" path="/summary"/></param>
    /// <param name="quality"><inheritdoc cref="Quality" path="/summary"/></param>
    /// <exception cref="ArgumentException">Если <paramref name="url"/> пуст или состоит из пробелов.</exception>
    /// <exception cref="ArgumentNullException">Если <paramref name="quality"/> <c>null</c>.</exception>
    public sealed class Track(string url, Quality quality) : IEquatable<Track>
    {
        /// <summary>
        /// Путь к файлу.
        /// <br/>
        /// Не может быть <c>null</c>, <c>empty</c>, <c>white spaces</c>.
        /// </summary>
        public string Url { get; } = !string.IsNullOrWhiteSpace(url)
                                   ? url.Trim()
                                   : throw new ArgumentException("Url cannot be empty", nameof(url));

        /// <summary>
        /// Качество воспроизведения.
        /// </summary>
        public Quality Quality { get; } = quality ?? throw new ArgumentNullException(nameof(quality));

        /// <inheritdoc/>
        public override string ToString() => $"{Url}: {Quality}";

        /// <inheritdoc/>
        public bool Equals(Track? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            if (ReferenceEquals(Url, other.Url) && ReferenceEquals(Quality, other.Quality)) return true;
            return string.Equals(Url, other.Url, StringComparison.Ordinal) && Equals(Quality, other.Quality);
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is Track other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => HashCode.Combine(StringComparer.Ordinal.GetHashCode(Url), Quality.GetHashCode());

        /// <summary>
        /// Оператор равенства.
        /// </summary>
        public static bool operator ==(Track? left, Track? right) => Equals(left, right);

        /// <summary>
        /// Оператор неравенства.
        /// </summary>
        public static bool operator !=(Track? left, Track? right) => !(left == right);
    }
}
