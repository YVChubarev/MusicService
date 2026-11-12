using MusicService.Domain;

namespace MusicService.Application.Abstractions
{
    /// <summary>
    /// Репозиторий записей.
    /// </summary>
    public interface IRecordRepository
    {
        /// <summary>
        /// Возвращает запись по идентификатору или <c>null</c>, если не найдена.
        /// </summary>
        /// <param name="id">Идентификатор.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        Task<Record?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
