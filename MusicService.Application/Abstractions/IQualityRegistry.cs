using MusicService.Domain;

namespace MusicService.Application.Abstractions
{
    /// <summary>
    /// Глобальный справочник качеств.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Единственное место в системе, где сырой строковый код от клиента
    /// сопоставляется с доменным <see cref="Quality"/>. Наружу (в handler,
    /// в <see cref="IAudioSource"/>) качество уходит уже типизированным.
    /// </para>
    /// <para>
    /// Реализация может быть синхронной (InMemory) или асинхронной (Database);
    /// контракт намеренно асинхронный, чтобы смена реализации не ломала сигнатуры.
    /// </para>
    /// </remarks>
    public interface IQualityRegistry
    {
        /// <summary>
        /// Возвращает все известные качества, упорядоченные по возрастанию <see cref="Quality.Order"/>.
        /// </summary>
        Task<IReadOnlyList<Quality>> GetAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Находит качество по коду (без учёта регистра и пробелов по краям).
        /// </summary>
        /// <returns><c>null</c>, если код неизвестен.</returns>
        Task<Quality?> FindAsync(string code, CancellationToken cancellationToken = default);

        /// <summary>
        /// Возвращает качество с максимальным <see cref="Quality.Order"/>.
        /// </summary>
        /// <remarks>
        /// Используется как fallback при неизвестном коде и при выборе по умолчанию.
        /// Если справочник пуст — то вернет <c>null</c>.
        /// </remarks>
        Task<Quality?> GetMaxAsync(CancellationToken cancellationToken = default);
    }
}
