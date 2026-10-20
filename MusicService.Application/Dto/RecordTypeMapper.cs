using MusicService.Music.Domain;

namespace MusicService.Application.Dto
{
    /// <summary>
    /// Единое преобразование <see cref="RecordType"/> ↔ строковое представление в DTO.
    /// </summary>
    internal static class RecordTypeMapper
    {
        /// <summary>
        /// В DTO.
        /// </summary>
        public static string ToDto(this RecordType value) => value.Code;

        /// <summary>
        /// Из DTO.
        /// </summary>
        public static RecordType ToRecordType(this string? value) => new(value);
    }
}
