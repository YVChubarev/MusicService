namespace MusicService.Music.Domain.Tests
{
    public class VideoTrackTests
    {
        private const string Url = "https://example.com/video.mp4";
        private const string Codec = "h264";
        private const int Bitrate = 5000;
        private const int Width = 1920;
        private const int Height = 1080;
        private const double FrameRate = 30;

        // ---------- Успешное создание ----------

        [Theory]
        [InlineData(VideoQuality.ULD)]
        [InlineData(VideoQuality.LD)]
        [InlineData(VideoQuality.MD)]
        [InlineData(VideoQuality.SD)]
        [InlineData(VideoQuality.HD)]
        [InlineData(VideoQuality.FHD)]
        [InlineData(VideoQuality.QHD)]
        [InlineData(VideoQuality.UHD)]
        [InlineData(VideoQuality.FUHD)]
        public void Ctor_ValidData_SetsAllProperties(VideoQuality quality)
        {
            VideoTrack track = new(Url, quality, Codec, Bitrate, Width, Height, FrameRate);

            Assert.Equal(Url, track.Url);
            Assert.Equal(quality, track.Quality);
            Assert.Equal(Codec, track.Codec);
            Assert.Equal(Bitrate, track.BitrateKbps);
            Assert.Equal(Width, track.Width);
            Assert.Equal(Height, track.Height);
            Assert.Equal(FrameRate, track.FrameRate);
        }

        // ---------- Нормализация Url ----------

        [Theory]
        [InlineData(" https://example.com/video.mp4 ", "https://example.com/video.mp4")]
        [InlineData("\thttps://example.com/video.mp4\n", "https://example.com/video.mp4")]
        [InlineData("  File:///C:/Video.MP4  ", "File:///C:/Video.MP4")] // регистр сохраняется
        public void Ctor_Url_NormalizesTrimOnly(string input, string expected)
        {
            VideoTrack track = new(input, VideoQuality.MD, Codec, Bitrate, Width, Height, FrameRate);

            Assert.Equal(expected, track.Url);
        }

        // ---------- Нормализация Codec ----------

        [Theory]
        [InlineData("H264", "h264")]
        [InlineData("  H264  ", "h264")]
        [InlineData("H265", "h265")]
        [InlineData("VP9", "vp9")]
        [InlineData("AV1", "av1")]
        public void Ctor_Codec_NormalizesTrimAndLowercase(string input, string expected)
        {
            VideoTrack track = new(Url, VideoQuality.HD, input, Bitrate, Width, Height, FrameRate);

            Assert.Equal(expected, track.Codec);
        }

        // ---------- Валидация Url ----------

        [Fact]
        public void Ctor_NullUrl_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
            {
                VideoTrack _ = new(null!, VideoQuality.MD, Codec, Bitrate, Width, Height, FrameRate);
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
                VideoTrack _ = new(url, VideoQuality.MD, Codec, Bitrate, Width, Height, FrameRate);
            });
        }

        // ---------- Валидация Codec ----------

        [Fact]
        public void Ctor_NullCodec_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
            {
                VideoTrack _ = new(Url, VideoQuality.MD, null!, Bitrate, Width, Height, FrameRate);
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
                VideoTrack _ = new(Url, VideoQuality.MD, codec, Bitrate, Width, Height, FrameRate);
            });
        }

        // ---------- Валидация Quality ----------

        [Fact]
        public void Ctor_InvalidQuality_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                VideoTrack _ = new(Url, (VideoQuality)99, Codec, Bitrate, Width, Height, FrameRate);
            });
        }

        // ---------- Валидация BitrateKbps ----------

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-5000)]
        [InlineData(int.MinValue)]
        public void Ctor_NonPositiveBitrate_ThrowsArgumentOutOfRangeException(int bitrate)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                VideoTrack _ = new(Url, VideoQuality.HD, Codec, bitrate, Width, Height, FrameRate);
            });
        }

        // ---------- Валидация Width ----------

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-1920)]
        [InlineData(int.MinValue)]
        public void Ctor_NonPositiveWidth_ThrowsArgumentOutOfRangeException(int width)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                VideoTrack _ = new(Url, VideoQuality.HD, Codec, Bitrate, width, Height, FrameRate);
            });
        }

        // ---------- Валидация Height ----------

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-1080)]
        [InlineData(int.MinValue)]
        public void Ctor_NonPositiveHeight_ThrowsArgumentOutOfRangeException(int height)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                VideoTrack _ = new(Url, VideoQuality.HD, Codec, Bitrate, Width, height, FrameRate);
            });
        }

        // ---------- Валидация FrameRate ----------

        [Theory]
        [InlineData(0d)]
        [InlineData(-1d)]
        [InlineData(-30d)]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        [InlineData(double.NegativeInfinity)]
        public void Ctor_InvalidFrameRate_ThrowsArgumentOutOfRangeException(double frameRate)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                VideoTrack _ = new(Url, VideoQuality.HD, Codec, Bitrate, Width, Height, frameRate);
            });
        }

        [Theory]
        [InlineData(23.976)]
        [InlineData(29.97)]
        [InlineData(59.94)]
        [InlineData(24)]
        [InlineData(60)]
        public void Ctor_ValidFrameRate_SetsProperty(double frameRate)
        {
            VideoTrack track = new(Url, VideoQuality.FHD, Codec, Bitrate, Width, Height, frameRate);

            Assert.Equal(frameRate, track.FrameRate);
        }

        // ---------- Equals: позитивные сценарии ----------

        [Fact]
        public void Equals_AllFieldsSame_True()
        {
            VideoTrack a = new(Url, VideoQuality.HD, Codec, Bitrate, Width, Height, FrameRate);
            VideoTrack b = new(Url, VideoQuality.HD, Codec, Bitrate, Width, Height, FrameRate);

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
        }

        [Fact]
        public void Equals_SameReference_True()
        {
            VideoTrack a = new(Url, VideoQuality.HD, Codec, Bitrate, Width, Height, FrameRate);

            Assert.True(a.Equals(a));
        }

        [Fact]
        public void Equals_CodecCaseInsensitive_True_BecauseNormalized()
        {
            VideoTrack a = new(Url, VideoQuality.HD, "H264", Bitrate, Width, Height, FrameRate);
            VideoTrack b = new(Url, VideoQuality.HD, "h264", Bitrate, Width, Height, FrameRate);

            Assert.True(a.Equals(b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        // ---------- Equals: негативные сценарии ----------

        [Fact]
        public void Equals_DifferentUrl_False()
        {
            VideoTrack a = new("https://example.com/a.mp4", VideoQuality.HD, Codec, Bitrate, Width, Height, FrameRate);
            VideoTrack b = new("https://example.com/b.mp4", VideoQuality.HD, Codec, Bitrate, Width, Height, FrameRate);

            Assert.False(a.Equals(b));
            Assert.False(b.Equals(a));
        }

        [Fact]
        public void Equals_UrlCaseSensitive_False()
        {
            VideoTrack a = new("URL", VideoQuality.HD, Codec, Bitrate, Width, Height, FrameRate);
            VideoTrack b = new("url", VideoQuality.HD, Codec, Bitrate, Width, Height, FrameRate);

            Assert.False(a.Equals(b));
        }

        [Fact]
        public void Equals_DifferentQuality_False()
        {
            VideoTrack a = new(Url, VideoQuality.HD, Codec, Bitrate, Width, Height, FrameRate);
            VideoTrack b = new(Url, VideoQuality.FHD, Codec, Bitrate, Width, Height, FrameRate);

            Assert.False(a.Equals(b));
        }

        [Fact]
        public void Equals_DifferentCodec_False()
        {
            VideoTrack a = new(Url, VideoQuality.HD, "h264", Bitrate, Width, Height, FrameRate);
            VideoTrack b = new(Url, VideoQuality.HD, "h265", Bitrate, Width, Height, FrameRate);

            Assert.False(a.Equals(b));
        }

        [Fact]
        public void Equals_DifferentBitrate_False()
        {
            VideoTrack a = new(Url, VideoQuality.HD, Codec, 5000, Width, Height, FrameRate);
            VideoTrack b = new(Url, VideoQuality.HD, Codec, 8000, Width, Height, FrameRate);

            Assert.False(a.Equals(b));
        }

        [Fact]
        public void Equals_DifferentWidth_False()
        {
            VideoTrack a = new(Url, VideoQuality.HD, Codec, Bitrate, 1280, Height, FrameRate);
            VideoTrack b = new(Url, VideoQuality.HD, Codec, Bitrate, 1920, Height, FrameRate);

            Assert.False(a.Equals(b));
        }

        [Fact]
        public void Equals_DifferentHeight_False()
        {
            VideoTrack a = new(Url, VideoQuality.HD, Codec, Bitrate, Width, 720, FrameRate);
            VideoTrack b = new(Url, VideoQuality.HD, Codec, Bitrate, Width, 1080, FrameRate);

            Assert.False(a.Equals(b));
        }

        [Fact]
        public void Equals_DifferentFrameRate_False()
        {
            VideoTrack a = new(Url, VideoQuality.HD, Codec, Bitrate, Width, Height, 30);
            VideoTrack b = new(Url, VideoQuality.HD, Codec, Bitrate, Width, Height, 60);

            Assert.False(a.Equals(b));
        }

        [Fact]
        public void Equals_Null_False()
        {
            VideoTrack a = new(Url, VideoQuality.HD, Codec, Bitrate, Width, Height, FrameRate);

            Assert.False(a.Equals(null));
        }

        // ---------- object.Equals ----------

        [Fact]
        public void ObjectEquals_BoxedTrack_True()
        {
            object boxed = new VideoTrack(Url, VideoQuality.MD, Codec, Bitrate, Width, Height, FrameRate);
            VideoTrack other = new(Url, VideoQuality.MD, Codec, Bitrate, Width, Height, FrameRate);

            Assert.True(other.Equals(boxed));
            Assert.True(boxed.Equals(other));
        }

        [Fact]
        public void ObjectEquals_Null_False()
        {
            VideoTrack a = new(Url, VideoQuality.HD, Codec, Bitrate, Width, Height, FrameRate);

            Assert.False(a.Equals((object?)null));
        }

        [Fact]
        public void ObjectEquals_OtherType_False()
        {
            VideoTrack a = new(Url, VideoQuality.HD, Codec, Bitrate, Width, Height, FrameRate);

            Assert.False(a.Equals(a.Url));
            Assert.False(a.Equals(a.Quality));
            Assert.False(a.Equals(a.GetHashCode()));
        }

        // ---------- Операторы == и != ----------

        [Fact]
        public void OperatorEq_MatchesEquals()
        {
            VideoTrack a = new(Url, VideoQuality.MD, Codec, Bitrate, Width, Height, FrameRate);
            VideoTrack b = new(Url, VideoQuality.MD, Codec, Bitrate, Width, Height, FrameRate);
            VideoTrack c = new("https://example.com/other.mp4", VideoQuality.MD, Codec, Bitrate, Width, Height, FrameRate);

            Assert.True(a == b);
            Assert.False(a != b);
            Assert.False(a == c);
            Assert.True(a != c);
        }

        [Fact]
        public void OperatorEq_NullVsNull_True()
        {
            VideoTrack? a = null;
            VideoTrack? b = null;

            Assert.True(a == b);
            Assert.False(a != b);
        }

        [Fact]
        public void OperatorEq_NullVsInstance_False()
        {
            VideoTrack? a = null;
            VideoTrack b = new(Url, VideoQuality.MD, Codec, Bitrate, Width, Height, FrameRate);

            Assert.False(a == b);
            Assert.False(b == a);
            Assert.True(a != b);
            Assert.True(b != a);
        }

        // ---------- GetHashCode ----------

        [Fact]
        public void GetHashCode_EqualObjects_SameHash()
        {
            VideoTrack a = new(Url, VideoQuality.FHD, Codec, Bitrate, Width, Height, FrameRate);
            VideoTrack b = new(Url, VideoQuality.FHD, Codec, Bitrate, Width, Height, FrameRate);

            Assert.True(a.Equals(b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_UrlCaseSensitive_DifferentHash()
        {
            VideoTrack a = new("url", VideoQuality.FHD, Codec, Bitrate, Width, Height, FrameRate);
            VideoTrack b = new("URL", VideoQuality.FHD, Codec, Bitrate, Width, Height, FrameRate);

            Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void GetHashCode_DifferentWidth_DifferentHash()
        {
            VideoTrack a = new(Url, VideoQuality.HD, Codec, Bitrate, 1280, Height, FrameRate);
            VideoTrack b = new(Url, VideoQuality.HD, Codec, Bitrate, 1920, Height, FrameRate);

            Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
        }

        // ---------- ToString ----------

        [Fact]
        public void ToString_ReturnsUrlQualityCodecResolutionFrameRateAndBitrate()
        {
            VideoTrack track = new("https://example.com/video.mp4", VideoQuality.FHD, "h264", 8000, 1920, 1080, 30);

            Assert.Equal(
                "https://example.com/video.mp4: FHD (h264, 1920x1080@30, 8000 kbps)",
                track.ToString());
        }

        [Fact]
        public void ToString_FractionalFrameRate_FormattedToThreeDecimals()
        {
            VideoTrack track = new(Url, VideoQuality.FHD, "h264", 8000, 1920, 1080, 23.976);

            Assert.Equal(
                "https://example.com/video.mp4: FHD (h264, 1920x1080@23.976, 8000 kbps)",
                track.ToString());
        }
    }
}
