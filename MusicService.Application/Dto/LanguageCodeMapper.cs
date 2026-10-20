using MusicService.SharedKernel;

namespace MusicService.Application.Dto
{
    /// <summary>
    /// Единое преобразование <see cref="LanguageCode"/> ↔ строковое представление в DTO.
    /// </summary>
    internal static class LanguageCodeMapper
    {
        /// <summary>
        /// В DTO.
        /// </summary>
        public static string? ToDto(this LanguageCode? value)
            => value?.Code;

        /// <summary>
        /// Из DTO.
        /// </summary>
        public static LanguageCode? ToLanguageCode(this string? value)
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
