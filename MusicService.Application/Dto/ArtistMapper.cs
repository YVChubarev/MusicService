using MusicService.Music.Domain;

namespace MusicService.Application.Dto
{
    internal static class ArtistMapper
    {
        public static ArtistDto ToDto(this Artist value) => new(
            value.Id,
            value.Name,
            value.Description,
            value.Type.ToDto(),
            value.Genres.ToDto(),
            value.Country.ToDto(),
            value.BeginDate.ToDto(),
            value.EndDate.ToDto());

        public static Artist ToDomain(this ArtistRequestData value) => new()
        {
            Name = value.Name,
            Description = value.Description,
            Type = new(value.Type),
            Genres = value.Genres.ToGenreArray(),
            Country = value.Country.ToCountryCode(),
            BeginDate = value.BeginDate.ToPartialDate(),
            EndDate = value.EndDate.ToPartialDate()
        };

        public static Artist ToDomain(this ArtistRequestData value, Guid id) => new()
        {
            Id = id,
            Name = value.Name,
            Description = value.Description,
            Type = value.Type.ToArtistType(),
            Genres = value.Genres.ToGenreArray(),
            Country = value.Country.ToCountryCode(),
            BeginDate = value.BeginDate.ToPartialDate(),
            EndDate = value.EndDate.ToPartialDate()
        };
    }
}
