using MusicService.Domain;
using Record = MusicService.Domain.Record;

namespace MusicService.DomainTests.RecordTests
{
    public static class TestData
    {
        public static Quality CreateQuality(string code, int order = 10)
            => new(code, order);

        public static Track CreateTrack(string url = "https://example.com/track.mp3", string qualityCode = "high", int order = 10)
            => new(url, CreateQuality(qualityCode, order));

        public static Artist CreateArtist(string name, string typeCode = "person")
            => new()
            { Name = name, Type = new ArtistType(typeCode) };

        public static Genre CreateGenre(string code)
            => new(code);

        public static Record CreateMinimalRecord()
            => new()
            { Audio = [CreateTrack()] };
    }
}
