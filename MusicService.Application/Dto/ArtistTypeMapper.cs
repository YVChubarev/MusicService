using MusicService.Music.Domain;

namespace MusicService.Application.Dto
{
    /// <summary>
    /// Единое преобразование <see cref="ArtistType"/> ↔ строковое представление в DTO.
    /// </summary>
    internal static class ArtistTypeMapper
    {
        /// <summary>
        /// В DTO.
        /// </summary>
        public static string ToDto(this ArtistType value) => value.Code;

        /// <summary>
        /// Из DTO.
        /// </summary>
        public static ArtistType ToArtistType(this string? value) => new(value);
    }
}
