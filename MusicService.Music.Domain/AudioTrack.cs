namespace MusicService.Music.Domain
{
    /// <summary>
    /// Сущность аудиофайла.
    /// </summary>
    /// <param name="url"><inheritdoc cref="Url" path="/summary"/></param>
    /// <param name="quality"><inheritdoc cref="Quality" path="/summary"/></param>
    /// <param name="codec"><inheritdoc cref="Codec" path="/summary"/></param>
    /// <param name="bitrateKbps"><inheritdoc cref="BitrateKbps" path="/summary"/></param>
    /// <exception cref="ArgumentException">Если <paramref name="url"/> пуст, или <paramref name="codec"/> пуст.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Если <paramref name="quality"/> не определено в перечислении,
    /// или <paramref name="bitrateKbps"/> не положителен.
    /// </exception>
    public sealed class AudioTrack(
        string url,
        AudioQuality quality,
        string codec,
        int bitrateKbps) : IEquatable<AudioTrack>
    {
        /// <summary>
        /// Путь к файлу.
        /// <br/>
        /// Не может быть <see langword="null"/>, <c>empty</c>, <c>white spaces</c>.
        /// </summary>
        public string Url { get; } = ValidateUrl(url);

        /// <summary>
        /// Качество воспроизведения.
        /// </summary>
        public AudioQuality Quality { get; } = ValidateQuality(quality, nameof(quality));

        /// <summary>
        /// Кодек аудио в нижнем регистре (например, <c>"aac"</c>, <c>"mp3"</c>,
        /// <c>"flac"</c>, <c>"opus"</c>, <c>"vorbis"</c>).
        /// <br/>
        /// Не может быть <see langword="null"/>, <c>empty</c>, <c>white spaces</c>.
        /// Значение приводится к нижнему регистру.
        /// </summary>
        /// <remarks>
        /// Строка не ограничивается фиксированным списком — набор кодеков
        /// определяется возможностями кодировщика на этапе загрузки.
        /// </remarks>
        public string Codec { get; } = ValidateCodec(codec);


        /// <summary>
        /// Битрейт в кбит/с.
        /// <br/>
        /// Должен быть положительным.
        /// </summary>
        /// <remarks>
        /// Для lossless-форматов (FLAC, WAV) это <i>средний</i> битрейт,
        /// который сообщает кодировщик.
        /// </remarks>
        public int BitrateKbps { get; } = ValidateBitrate(bitrateKbps, nameof(bitrateKbps));

        /// <inheritdoc/>
        public override string ToString() => $"{Url}: {Quality} ({Codec}, {BitrateKbps} kbps)";

        /// <inheritdoc/>
        public bool Equals(AudioTrack? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            return string.Equals(Url, other.Url, StringComparison.Ordinal) && Quality == other.Quality
                && Quality == other.Quality
                && string.Equals(Codec, other.Codec, StringComparison.Ordinal)
                && BitrateKbps == other.BitrateKbps;
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is AudioTrack other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => HashCode.Combine(
            StringComparer.Ordinal.GetHashCode(Url),
            Quality.GetHashCode(),
            StringComparer.Ordinal.GetHashCode(Codec),
            BitrateKbps);

        /// <summary>
        /// Оператор равенства.
        /// </summary>
        public static bool operator ==(AudioTrack? left, AudioTrack? right) => Equals(left, right);

        /// <summary>
        /// Оператор неравенства.
        /// </summary>
        public static bool operator !=(AudioTrack? left, AudioTrack? right) => !(left == right);

        private static string ValidateUrl(string? value)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value, nameof(url));
            return value.Trim();
        }

        private static AudioQuality ValidateQuality(AudioQuality value, string name)
            => Enum.IsDefined(value)
            ? value
            : throw new ArgumentOutOfRangeException(name, value, "Unknown AudioQuality value.");

        private static string ValidateCodec(string? value)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value, nameof(codec));
            return value.Trim().ToLowerInvariant();
        }

        private static int ValidateBitrate(int value, string name)
            => value > 0 ? value : throw new ArgumentOutOfRangeException(name, value, "Bitrate should be positive.");
    }
}
