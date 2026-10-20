using MusicService.Music.Domain;

namespace MusicService.Application.Dto
{
    /// <summary>
    /// Единое преобразование <see cref="Genre"/> ↔ строковое представление в DTO.
    /// </summary>
    internal static class GenreMapper
    {
        /// <summary>
        /// В DTO.
        /// </summary>
        public static string ToDto(this Genre value) => value.Code;
        /// <summary>
        /// В DTO.
        /// </summary>
        public static string[] ToDto(this IEnumerable<Genre>? value) => [.. value?.Select(g => g.ToDto()) ?? []];

        /// <summary>
        /// Из DTO.
        /// </summary>
        public static Genre ToGenre(this string? value) => new(value);

        /// <summary>
        /// Из DTO.
        /// </summary>
        public static Genre[] ToGenreArray(this IEnumerable<string?>? value) => [.. value?.Select(s => s.ToGenre()) ?? []];
    }
}
