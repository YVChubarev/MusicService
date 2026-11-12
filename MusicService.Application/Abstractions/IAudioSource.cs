using MusicService.Domain;

namespace MusicService.Application.Abstractions
{
    /// <summary>
    /// Источник аудиоданных для записи.
    /// </summary>
    /// <remarks>
    /// Абстрагирует физическое хранилище байтов (память, файловая система, S3, ...).
    /// Принимает типизированное <see cref="Quality"/> — строковое сопоставление
    /// уже выполнено в <see cref="IQualityRegistry"/>.
    /// </remarks>
    public interface IAudioSource
    {
        /// <summary>
        /// Открывает аудиопоток для записи с указанным качеством.
        /// </summary>
        /// <param name="recordId">Идентификатор записи.</param>
        /// <param name="quality">Качество (типизированное).</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>
        /// Открытый поток с метаданными или <c>null</c>, если аудио для такой пары
        /// (запись, качество) отсутствует.
        /// </returns>
        Task<AudioStream?> OpenAsync(
            Guid recordId,
            Quality quality,
            CancellationToken cancellationToken = default);
    }
}
