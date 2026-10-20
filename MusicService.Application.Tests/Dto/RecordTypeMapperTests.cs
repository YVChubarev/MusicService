using MusicService.Application.Dto;
using MusicService.Music.Domain;

namespace MusicService.Application.Tests.Dto
{
    public class RecordTypeMapperTests
    {
        [Fact]
        public void ToDto_Valid_ReturnsCode()
            => Assert.Equal("studio", new RecordType("studio").ToDto());

        [Fact]
        public void ToDto_NormalizesToLowercase()
            => Assert.Equal("live", new RecordType("LIVE").ToDto());

        [Fact]
        public void ToDto_Unknown_ReturnsEmptyString()
            => Assert.Equal("", RecordType.Unknown.ToDto());

        [Fact]
        public void ToRecordType_Null_ReturnsUnknown()
            => Assert.Equal(RecordType.Unknown, ((string?)null).ToRecordType());

        [Fact]
        public void ToRecordType_Empty_ReturnsUnknown()
            => Assert.Equal(RecordType.Unknown, "".ToRecordType());

        [Fact]
        public void ToRecordType_UnknownLiteral_ReturnsUnknown()
            => Assert.Equal(RecordType.Unknown, "unknown".ToRecordType());

        [Fact]
        public void ToRecordType_Valid_NormalizesToLowercase()
            => Assert.Equal(new RecordType("remix"), "REMIX".ToRecordType());
    }
}