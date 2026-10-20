namespace MusicService.SharedKernel.Repos
{
    /// <summary>
    /// Временное хранилище загруженных исходников.
    /// Файл живёт до момента создания основного объекта, после — удаляется.
    /// </summary>
    public interface IUploadStorage
    {
        /// <summary>
        /// Сохраняет поток.
        /// </summary>
        /// <param name="content">Поток для сохранения.</param>
        /// <param name="fileName">Имя файла.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>
        /// Возвращает присвоенный идентификатор.
        /// </returns>
        Task<Guid> SaveAsync(Stream content, string fileName, CancellationToken cancellationToken = default);

        /// <summary>
        /// Возвращает путь к файлу по идентификатору, либо <see langword="null"/>.
        /// </summary>
        /// <param name="id">Идентификатор.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>
        /// Возвращает путь к файлу.
        /// </returns>
        Task<string?> GetPathAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Удаляет файл по идентификатору (no-op, если не существует).
        /// </summary>
        /// <param name="id">Идентификатор.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
