namespace MusicService.Music.Domain.Tests
{
    public class AudioTrackTests
    {
        private const string Url = "https://example.com/track.mp3";
        private const string Codec = "mp3";
        private const int Bitrate = 320;

        // ---------- Успешное создание ----------

        [Theory]
        [InlineData(AudioQuality.Low)]
        [InlineData(AudioQuality.Medium)]
        [InlineData(AudioQuality.High)]
        [InlineData(AudioQuality.Lossless)]
        public void Ctor_ValidData_SetsAllProperties(AudioQuality quality)
        {
            AudioTrack track = new(Url, quality, Codec, Bitrate);

            Assert.Equal(Url, track.Url);
            Assert.Equal(quality, track.Quality);
            Assert.Equal(Codec, track.Codec);
            Assert.Equal(Bitrate, track.BitrateKbps);
        }

        // ---------- Нормализация Url ----------

        [Theory]
        [InlineData(" https://example.com/track.mp3 ", "https://example.com/track.mp3")]
        [InlineData("\thttps://example.com/track.mp3\n", "https://example.com/track.mp3")]
        [InlineData("  File:///C:/Track.MP3  ", "File:///C:/Track.MP3")] // регистр сохраняется
        public void Ctor_Url_NormalizesTrimOnly(string input, string expected)
        {
            AudioTrack track = new(input, AudioQuality.Low, Codec, Bitrate);

            Assert.Equal(expected, track.Url);
        }

        // ---------- Нормализация Codec ----------

        [Theory]
        [InlineData("AAC", "aac")]
        [InlineData("  MP3  ", "mp3")]
        [InlineData("FLAC", "flac")]
        [InlineData("Opus", "opus")]
        [InlineData("VORBIS", "vorbis")]
        public void Ctor_Codec_NormalizesTrimAndLowercase(string input, string expected)
        {
            AudioTrack track = new(Url, AudioQuality.High, input, Bitrate);

            Assert.Equal(expected, track.Codec);
        }

        // ---------- Валидация Url ----------

        [Fact]
        public void Ctor_NullUrl_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
            {
                AudioTrack _ = new(null!, AudioQuality.Low, Codec, Bitrate);
            });
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        [InlineData("\t")]
        [InlineData("\n")]
        public void Ctor_EmptyOrWhitespaceUrl_ThrowsArgumentException(string url)
        {
            Assert.Throws<ArgumentException>(() =>
            {
                AudioTrack _ = new(url, AudioQuality.Low, Codec, Bitrate);
            });
        }

        // ---------- Валидация Codec ----------

        [Fact]
        public void Ctor_NullCodec_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
            {
                AudioTrack _ = new(Url, AudioQuality.Low, null!, Bitrate);
            });
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        [InlineData("\t")]
        [InlineData("\n")]
        public void Ctor_EmptyOrWhitespaceCodec_ThrowsArgumentException(string codec)
        {
            Assert.Throws<ArgumentException>(() =>
            {
                AudioTrack _ = new(Url, AudioQuality.Low, codec, Bitrate);
            });
        }

        // ---------- Валидация Quality ----------

        [Fact]
        public void Ctor_InvalidQuality_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                AudioTrack _ = new(Url, (AudioQuality)99, Codec, Bitrate);
            });
        }

        // ---------- Валидация BitrateKbps ----------

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-320)]
        [InlineData(int.MinValue)]
        public void Ctor_NonPositiveBitrate_ThrowsArgumentOutOfRangeException(int bitrate)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                AudioTrack _ = new(Url, AudioQuality.High, Codec, bitrate);
            });
        }

        // ---------- Equals: позитивные сценарии ----------

        [Fact]
        public void Equals_AllFieldsSame_True()
        {
            AudioTrack a = new(Url, AudioQuality.High, Codec, Bitrate);
            AudioTrack b = new(Url, AudioQuality.High, Codec, Bitrate);

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_SameReference_True()
        {
            AudioTrack a = new(Url, AudioQuality.High, Codec, Bitrate);

            Assert.True(a.Equals(a));
        }

        [Fact]
        public void Equals_CodecCaseInsensitive_True_BecauseNormalized()
        {
            // Оба значения нормализуются в ToLowerInvariant — равны.
            AudioTrack a = new(Url, AudioQuality.High, "MP3", Bitrate);
            AudioTrack b = new(Url, AudioQuality.High, "mp3", Bitrate);

            Assert.True(a.Equals(b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        // ---------- Equals: негативные сценарии ----------

        [Fact]
        public void Equals_DifferentUrl_False()
        {
            AudioTrack a = new("https://example.com/a.mp3", AudioQuality.High, Codec, Bitrate);
            AudioTrack b = new("https://example.com/b.mp3", AudioQuality.High, Codec, Bitrate);

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_UrlCaseSensitive_False()
        {
            AudioTrack a = new("URL", AudioQuality.High, Codec, Bitrate);
            AudioTrack b = new("url", AudioQuality.High, Codec, Bitrate);

            Assert.False(a.Equals(b));
        }

        [Fact]
        public void Equals_DifferentQuality_False()
        {
            AudioTrack a = new(Url, AudioQuality.Low, Codec, Bitrate);
            AudioTrack b = new(Url, AudioQuality.High, Codec, Bitrate);

            Assert.False(a.Equals(b));
        }

        [Fact]
        public void Equals_DifferentCodec_False()
        {
            AudioTrack a = new(Url, AudioQuality.High, "mp3", Bitrate);
            AudioTrack b = new(Url, AudioQuality.High, "aac", Bitrate);

            Assert.False(a.Equals(b));
        }

        [Fact]
        public void Equals_DifferentBitrate_False()
        {
            AudioTrack a = new(Url, AudioQuality.High, Codec, 320);
            AudioTrack b = new(Url, AudioQuality.High, Codec, 128);

            Assert.False(a.Equals(b));
        }

        [Fact]
        public void Equals_Null_False()
        {
            AudioTrack a = new(Url, AudioQuality.High, Codec, Bitrate);

            Assert.False(a.Equals(null));
        }

        // ---------- object.Equals ----------

        [Fact]
        public void ObjectEquals_BoxedTrack_True()
        {
            object boxed = new AudioTrack(Url, AudioQuality.Medium, Codec, Bitrate);
            AudioTrack other = new(Url, AudioQuality.Medium, Codec, Bitrate);

            Assert.True(other.Equals(boxed));
            Assert.True(boxed.Equals(other));
        }

        [Fact]
        public void ObjectEquals_Null_False()
        {
            AudioTrack a = new(Url, AudioQuality.Medium, Codec, Bitrate);

            Assert.False(a.Equals((object?)null));
        }

        [Fact]
        public void ObjectEquals_OtherType_False()
        {
            AudioTrack a = new(Url, AudioQuality.High, Codec, Bitrate);

            Assert.False(a.Equals(a.Url));
            Assert.False(a.Equals(a.Quality));
            Assert.False(a.Equals(a.GetHashCode()));
        }

        // ---------- Операторы == и != ----------

        [Fact]
        public void OperatorEq_MatchesEquals()
        {
            AudioTrack a = new(Url, AudioQuality.Medium, Codec, Bitrate);
            AudioTrack b = new(Url, AudioQuality.Medium, Codec, Bitrate);
            AudioTrack c = new("https://example.com/other.mp3", AudioQuality.Medium, Codec, Bitrate);

            Assert.True(a == b);
            Assert.False(a != b);
            Assert.False(a == c);
            Assert.True(a != c);
        }

        [Fact]
        public void OperatorEq_NullVsNull_True()
        {
            AudioTrack? a = null;
            AudioTrack? b = null;

            Assert.True(a == b);
            Assert.False(a != b);
        }

        [Fact]
        public void OperatorEq_NullVsInstance_False()
        {
            AudioTrack? a = null;
            AudioTrack b = new(Url, AudioQuality.Medium, Codec, Bitrate);

            Assert.False(a == b);
            Assert.False(b == a);
            Assert.True(a != b);
            Assert.True(b != a);
        }

        // ---------- GetHashCode ----------

        [Fact]
        public void GetHashCode_EqualObjects_SameHash()
        {
            AudioTrack a = new(Url, AudioQuality.Lossless, "flac", 1411);
            AudioTrack b = new(Url, AudioQuality.Lossless, "flac", 1411);

            Assert.True(a.Equals(b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_UrlCaseSensitive_DifferentHash()
        {
            AudioTrack a = new("url", AudioQuality.Lossless, Codec, Bitrate);
            AudioTrack b = new("URL", AudioQuality.Lossless, Codec, Bitrate);

            Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentBitrate_DifferentHash()
        {
            AudioTrack a = new(Url, AudioQuality.High, Codec, 320);
            AudioTrack b = new(Url, AudioQuality.High, Codec, 128);

            Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
        }

        // ---------- ToString ----------

        [Fact]
        public void ToString_ReturnsUrlQualityCodecAndBitrate()
        {
            AudioTrack track = new("https://example.com/track.mp3", AudioQuality.High, "mp3", 320);

            Assert.Equal("https://example.com/track.mp3: High (mp3, 320 kbps)", track.ToString());
        }
    }
}
