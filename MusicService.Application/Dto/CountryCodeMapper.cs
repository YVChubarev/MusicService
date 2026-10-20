using MusicService.SharedKernel;

namespace MusicService.Application.Dto
{
    /// <summary>
    /// Единое преобразование <see cref="CountryCode"/> ↔ строковое представление в DTO.
    /// </summary>
    internal static class CountryCodeMapper
    {
        /// <summary>
        /// В DTO.
        /// </summary>
        public static string? ToDto(this CountryCode? value)
            => value?.Code;

        /// <summary>
        /// Из DTO.
        /// </summary>
        public static CountryCode? ToCountryCode(this string? value)
        {
            if (string.IsNullOrEmpty(value)) return null;
            try
            {
                return new(value);
            }
            catch (ArgumentException) { /* ignore */ }
            return null;
        }
    }
}
