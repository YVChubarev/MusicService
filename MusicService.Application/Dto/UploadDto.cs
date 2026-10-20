namespace MusicService.Application.Dto
{
    /// <summary>
    /// Возврат от загрузки файла.
    /// </summary>
    /// <param name="Id">Идентификатор.</param>
    /// <param name="FileName">Имя файла.</param>
    /// <param name="Length">Размер файла в дайтах.</param>
    public sealed record UploadDto(Guid Id, string FileName, long Length);
}
