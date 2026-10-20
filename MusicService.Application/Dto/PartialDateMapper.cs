using MusicService.Music.Domain;
using System.Globalization;

namespace MusicService.Application.Dto
{
    /// <summary>
    /// Единое преобразование <see cref="PartialDate"/> ↔ строковое представление в DTO.
    /// </summary>
    /// <remarks>
    /// Соглашение API: известная дата — строка <c>yyyy</c>, <c>yyyy-MM</c>, <c>yyyy-MM-dd</c>;
    /// неизвестная — <see langword="null"/>.
    /// </remarks>
    internal static class PartialDateMapper
    {
        /// <summary>
        /// В DTO: <see langword="null"/> для <see cref="PartialDate.Unknown"/>.
        /// </summary>
        public static string? ToDto(this PartialDate value)
            => value.HasYear ? value.ToString() : null;

        /// <summary>
        /// Из DTO: <see langword="null"/>/пустая строка/<c>white spaces</c> → <see cref="PartialDate.Unknown"/>.
        /// </summary>
        /// <exception cref="FormatException">Если строка не соответствует формату PartialDate.</exception>
        public static PartialDate ToPartialDate(this string? value)
        {
            try
            {
                return PartialDate.Parse(value.AsSpan(), CultureInfo.InvariantCulture);
            }
            catch (FormatException) { /* ignore */ }
            return PartialDate.Unknown;
        }
    }
}
