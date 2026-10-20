namespace MusicService.SharedKernel.Repos
{
    /// <summary>
    /// Репозиторий объектов с уникальными идентификаторами.
    /// </summary>
    /// <typeparam name="T">Тип элементов репозитория.</typeparam>
    public interface IReadOnlyRepository<T> : IReadOnlyCatalog<T> where T : notnull, IHasGuid
    {

        /// <summary>
        /// Поток всех идентификаторов.
        /// </summary>
        IAsyncEnumerable<Guid> GetIdsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Проверка наличия элемента с таким идентификатором.
        /// </summary>
        /// <param name="id">Идентификатор.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>
        /// <see langword="true"/> если такой идентификатор есть в репозитории;
        /// иначе <see langword="false"/>.
        /// </returns>
        Task<bool> ContainsAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Возвращает элемент по идентификатору. Если ничего не найдено, то вызывается исключение.
        /// </summary>
        /// <param name="id">Идентификатор.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>Элемент с соответствующим идентификатором.</returns>
        /// <exception cref="KeyNotFoundException">Возникает если в репозитории нет элемента с таким идентификатором.</exception>
        Task<T> GetValueAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Возвращает все агрегаты с указанными идентификаторами.
        /// <br/>
        /// Возвращает только найденные; отсутствующие молча пропускаются.
        /// Для проверки полноты сравните количество с размером <paramref name="keys"/>.
        /// </summary>
        /// <param name="keys">Идентификаторы.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>Поток элементов с соответствующим идентификаторами.</returns>
        /// <exception cref="ArgumentNullException">Если <paramref name="keys"/> <c>null</c>.</exception>
        IAsyncEnumerable<T> GetValuesAsync(IReadOnlyCollection<Guid> keys, CancellationToken cancellationToken = default);

        /// <summary>
        /// Возвращает элемент по идентификатору. Если ничего не найдено, то вернёт <see langword="null"/>.
        /// </summary>
        /// <param name="key">Идентификатор.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>
        /// Элемент с соответствующим идентификатором;
        /// <see langword="null"/> если элемент не найден.
        /// </returns>
        Task<T?> TryGetValueAsync(Guid key, CancellationToken cancellationToken = default);
    }
}
