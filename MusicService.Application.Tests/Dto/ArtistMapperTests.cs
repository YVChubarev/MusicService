using MusicService.Application.Dto;
using MusicService.Music.Domain;
using MusicService.SharedKernel;

namespace MusicService.Application.Tests.Dto
{
    public class ArtistMapperTests
    {
        private static ArtistRequestData MakeRequest(
            string name = "The Beatles",
            string type = "group",
            IReadOnlyCollection<string>? genres = null,
            string? description = null,
            string? country = null,
            string? beginDate = null,
            string? endDate = null)
            => new(name, type, genres, description, country, beginDate, endDate);

        private static Artist MakeArtist(
            IReadOnlyCollection<Genre>? genres = null,
            IReadOnlyCollection<Guid>? _ = null, // reserved
            string? name = null,
            ArtistType? type = null,
            string? description = null,
            CountryCode? country = null,
            PartialDate? beginDate = null,
            PartialDate? endDate = null) => new()
            {
                Name = name ?? "The Beatles",
                Type = type ?? new ArtistType("group"),
                Genres = genres ?? [],
                Description = description,
                Country = country,
                BeginDate = beginDate ?? PartialDate.Unknown,
                EndDate = endDate ?? PartialDate.Unknown,
            };

        // ---------- ToDto ----------

        [Fact]
        public void ToDto_MapsAllFields()
        {
            var artist = new Artist
            {
                Id = Guid.NewGuid(),
                Name = "The Beatles",
                Description = "British rock band",
                Type = new ArtistType("group"),
                Genres = [new Genre("rock"), new Genre("pop")],
                Country = new CountryCode("GB"),
                BeginDate = new PartialDate(1960),
                EndDate = new PartialDate(1970, 4, 10),
            };

            var dto = artist.ToDto();

            Assert.Equal(artist.Id, dto.Id);
            Assert.Equal("The Beatles", dto.Name);
            Assert.Equal("British rock band", dto.Description);
            Assert.Equal("group", dto.Type);
            Assert.Equal(["rock", "pop"], dto.Genres);
            Assert.Equal("GB", dto.Country);
            Assert.Equal("1960", dto.BeginDate);
            Assert.Equal("1970-04-10", dto.EndDate);
        }

        [Fact]
        public void ToDto_UnknownOptionalFields_ReturnDefaults()
        {
            var artist = MakeArtist();

            var dto = artist.ToDto();

            Assert.Null(dto.Description);
            Assert.Null(dto.Country);
            Assert.Null(dto.BeginDate);
            Assert.Null(dto.EndDate);
            Assert.Empty(dto.Genres);
        }

        [Fact]
        public void ToDto_UnknownType_ReturnsEmptyString()
        {
            var artist = MakeArtist(type: ArtistType.Unknown);

            Assert.Equal("", artist.ToDto().Type);
        }

        // ---------- ToDomain (create) ----------

        [Fact]
        public void ToDomain_MapsAllFields()
        {
            var request = MakeRequest(
                name: "The Beatles",
                type: "group",
                genres: ["rock", "pop"],
                description: "British rock band",
                country: "GB",
                beginDate: "1960",
                endDate: "1970-04-10");

            var artist = request.ToDomain();

            Assert.NotEqual(Guid.Empty, artist.Id);
            Assert.Equal("The Beatles", artist.Name);
            Assert.Equal("group", artist.Type.Code);
            Assert.Equal(2, artist.Genres.Count);
            Assert.Equal("British rock band", artist.Description);
            Assert.Equal(new CountryCode("GB"), artist.Country);
            Assert.Equal(new PartialDate(1960), artist.BeginDate);
            Assert.Equal(new PartialDate(1970, 4, 10), artist.EndDate);
        }

        [Fact]
        public void ToDomain_NullOptionals_UseDefaults()
        {
            var artist = MakeRequest().ToDomain();

            Assert.Null(artist.Description);
            Assert.Null(artist.Country);
            Assert.Equal(PartialDate.Unknown, artist.BeginDate);
            Assert.Equal(PartialDate.Unknown, artist.EndDate);
            Assert.Empty(artist.Genres);
        }

        [Fact]
        public void ToDomain_InvalidCountry_BecomesNull()
        {
            var artist = MakeRequest(country: "NOT_A_VALID_COUNTRY_XYZ").ToDomain();

            Assert.Null(artist.Country);
        }

        [Fact]
        public void ToDomain_UnknownGenre_FilteredByDomain()
        {
            var artist = MakeRequest(genres: ["rock", "unknown", "pop"]).ToDomain();

            Assert.Equal(2, artist.Genres.Count);
            Assert.All(artist.Genres, g => Assert.False(g.IsUnknown));
        }

        [Fact]
        public void ToDomain_BeginDateAfterEndDate_ThrowsFromDomain()
        {
            var request = MakeRequest(beginDate: "2000", endDate: "1990");

            Assert.Throws<ArgumentException>(() => request.ToDomain());
        }

        [Fact]
        public void ToDomain_WhitespaceName_ThrowsFromDomain()
        {
            var request = MakeRequest(name: "   ");

            Assert.Throws<ArgumentException>(() => request.ToDomain());
        }

        // ---------- ToDomain (update, with id) ----------

        [Fact]
        public void ToDomain_WithId_SetsId()
        {
            var id = Guid.NewGuid();
            var request = MakeRequest();

            var artist = request.ToDomain(id);

            Assert.Equal(id, artist.Id);
        }

        [Fact]
        public void ToDomain_WithEmptyId_ThrowsFromDomain()
        {
            var request = MakeRequest();

            Assert.Throws<ArgumentException>(() => request.ToDomain(Guid.Empty));
        }
    }
}