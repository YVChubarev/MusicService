using MusicService.Music.Domain;

namespace MusicService.Application.Dto
{
    /// <summary>
    /// Артист для чтения (выдача API).
    /// </summary>
    /// <remarks>
    /// Даты представлены строками в формате <c>yyyy</c>, <c>yyyy-MM</c>, <c>yyyy-MM-dd</c>;
    /// <see langword="null"/> — дата неизвестна.
    /// </remarks>
    /// <param name="Id"><see cref="Artist.Id"/>.</param>
    /// <param name="Name"><see cref="Artist.Name"/>.</param>
    /// <param name="Description"><see cref="Artist.Description"/>.</param>
    /// <param name="Type">Строковое представление <see cref="Artist.Type"/>.</param>
    /// <param name="Genres">Строковое представление <see cref="Artist.Genres"/>.</param>
    /// <param name="Country">Строковое представление <see cref="Artist.Country"/>.</param>
    /// <param name="BeginDate">Строковое представление <see cref="Artist.BeginDate"/>.</param>
    /// <param name="EndDate">Строковое представление <see cref="Artist.EndDate"/>.</param>
    public sealed record ArtistDto(
        Guid Id,
        string Name,
        string? Description,
        string Type,
        IReadOnlyCollection<string> Genres,
        string? Country,
        string? BeginDate,
        string? EndDate);
}
