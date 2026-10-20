using System.Globalization;

namespace MusicService.Music.Domain
{
    /// <summary>
    /// Сущность видеофайла.
    /// </summary>
    /// <param name="url"><inheritdoc cref="Url" path="/summary"/></param>
    /// <param name="quality"><inheritdoc cref="Quality" path="/summary"/></param>
    /// <param name="codec"><inheritdoc cref="Codec" path="/summary"/></param>
    /// <param name="bitrateKbps"><inheritdoc cref="BitrateKbps" path="/summary"/></param>
    /// <param name="width"><inheritdoc cref="Width" path="/summary"/></param>
    /// <param name="height"><inheritdoc cref="Height" path="/summary"/></param>
    /// <param name="frameRate"><inheritdoc cref="FrameRate" path="/summary"/></param>
    /// <exception cref="ArgumentException">Если <paramref name="url"/> или <paramref name="codec"/> пуст.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Если <paramref name="quality"/> не определено в перечислении,
    /// или любой из размеров/битрейт/частота не положительны.
    /// </exception>
    public sealed class VideoTrack(
        string url,
        VideoQuality quality,
        string codec,
        int bitrateKbps,
        int width,
        int height,
        double frameRate) : IEquatable<VideoTrack>
    {
        /// <summary>
        /// Путь к файлу.
        /// <br/>
        /// Не может быть <c>null</c>, <c>empty</c>, <c>white spaces</c>.
        /// </summary>
        public string Url { get; } = ValidateUrl(url);

        /// <summary>
        /// Качество воспроизведения.
        /// </summary>
        public VideoQuality Quality { get; } = ValidateQuality(quality, nameof(quality));

        /// <summary>
        /// Кодек видео в нижнем регистре (например, <c>"h264"</c>, <c>"h265"</c>,
        /// <c>"vp9"</c>, <c>"av1"</c>).
        /// <br/>
        /// Не может быть <see langword="null"/>, <c>empty</c>, <c>white spaces</c>.
        /// Значение приводится к нижнему регистру.
        /// </summary>
        public string Codec { get; } = ValidateCodec(codec, nameof(codec));

        /// <summary>
        /// Битрейт в кбит/с. Должен быть положительным.
        /// </summary>
        public int BitrateKbps { get; } = ValidateBitrate(bitrateKbps, nameof(bitrateKbps));

        /// <summary>
        /// Фактическая ширина кадра в пикселях. Должна быть положительной.
        /// </summary>
        /// <remarks>
        /// Хранится как факт о файле, а не выводится из <see cref="Quality"/>:
        /// letterbox-варианты (например, <c>1920×1038</c> вместо <c>1920×1080</c>)
        /// и PAL/NTSC-различия ломают таблицу «enum → размеры».
        /// </remarks>
        public int Width { get; } = ValidateDimension(width, nameof(width));

        /// <summary>
        /// Фактическая высота кадра в пикселях. Должна быть положительной.
        /// </summary>
        /// <remarks><inheritdoc cref="Width" path="/remarks"/></remarks>
        public int Height { get; } = ValidateDimension(height, nameof(height));

        /// <summary>
        /// Частота кадров (кадров в секунду). Должна быть положительной.
        /// </summary>
        /// <remarks>
        /// Для NTSC-семейства типичны <c>23.976</c>, <c>29.97</c>, <c>59.94</c> —
        /// поэтому тип <see cref="double"/>, а не <see cref="int"/>.
        /// </remarks>
        public double FrameRate { get; } = ValidateFrameRate(frameRate, nameof(frameRate));

        /// <inheritdoc/>
        public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Url}: {Quality} ({Codec}, {Width}x{Height}@{FrameRate:0.###}, {BitrateKbps} kbps)");

        /// <inheritdoc/>
        public bool Equals(VideoTrack? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            return string.Equals(Url, other.Url, StringComparison.Ordinal)
                && Quality == other.Quality
                && string.Equals(Codec, other.Codec, StringComparison.Ordinal)
                && BitrateKbps == other.BitrateKbps
                && Width == other.Width
                && Height == other.Height
                && FrameRate.Equals(other.FrameRate);
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is VideoTrack other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => HashCode.Combine(
            StringComparer.Ordinal.GetHashCode(Url),
            Quality.GetHashCode(),
            StringComparer.Ordinal.GetHashCode(Codec),
            BitrateKbps,
            Width,
            Height,
            FrameRate);

        /// <summary>
        /// Оператор равенства.
        /// </summary>
        public static bool operator ==(VideoTrack? left, VideoTrack? right) => Equals(left, right);

        /// <summary>
        /// Оператор неравенства.
        /// </summary>
        public static bool operator !=(VideoTrack? left, VideoTrack? right) => !(left == right);

        private static string ValidateUrl(string? value)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value, nameof(url));
            return value.Trim();
        }

        private static VideoQuality ValidateQuality(VideoQuality value, string name)
            => Enum.IsDefined(value)
            ? value
            : throw new ArgumentOutOfRangeException(name, value, "Unknown VideoQuality value.");

        private static string ValidateCodec(string? value, string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value, name);
            return value.Trim().ToLowerInvariant();
        }

        private static int ValidateBitrate(int value, string name)
            => value > 0
                ? value
                : throw new ArgumentOutOfRangeException(name, value, "Bitrate should be positive.");

        private static int ValidateDimension(int value, string name)
            => value > 0
                ? value
                : throw new ArgumentOutOfRangeException(name, value, "Dimension should be positive.");

        private static double ValidateFrameRate(double value, string name)
            => double.IsFinite(value) && value > 0
                ? value
                : throw new ArgumentOutOfRangeException(name, value, "Frame rate should be a positive finite number.");
    }
}