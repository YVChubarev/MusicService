namespace MusicService.Application.Records.StreamRecord
{
    /// <summary>
    /// Запрос на потоковое воспроизведение записи.
    /// </summary>
    /// <param name="RecordId">Идентификатор записи.</param>
    /// <param name="QualityCode">
    /// Сырой код качества от клиента (например, <c>"high"</c>).
    /// <c>null</c> — выбрать лучшее доступное у записи.
    /// Неизвестный код не является ошибкой: handler выберет лучшее доступное.
    /// </param>
    /// <param name="RangeStart">
    /// Начало запрошенного диапазона (включительно), если Range запрошен.
    /// </param>
    /// <param name="RangeEnd">
    /// Конец запрошенного диапазона (включительно), если Range запрошен.
    /// </param>
    public sealed record StreamRecordQuery(
        Guid RecordId,
        string? QualityCode,
        long? RangeStart,
        long? RangeEnd);
}
