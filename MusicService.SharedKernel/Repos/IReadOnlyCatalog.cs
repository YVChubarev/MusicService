namespace MusicService.SharedKernel.Repos
{
    /// <summary>
    /// Каталог уникальных элементов.
    /// </summary>
    /// <typeparam name="T">Тип элементов.</typeparam>
    public interface IReadOnlyCatalog<T> : IAsyncEnumerable<T> where T : notnull
    {
        /// <summary>
        /// Компаратор для определения уникальности элементов.
        /// </summary>
        IEqualityComparer<T> Comparer { get; }

        /// <summary>
        /// Проверяет наличие элемента в каталоге.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>
        /// <see langword="true"/> если элемент был присутствует в каталоге;
        /// иначе <see langword="false"/>.
        /// </returns>
        Task<bool> ContainsAsync(T item, CancellationToken cancellationToken = default);

        /// <summary>
        /// Возвращает количество элементов в каталоге.
        /// </summary>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>
        /// Количество элементов.
        /// </returns>
        Task<long> CountAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Проверяет, существует ли хотя бы 1 элемент.
        /// </summary>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>
        /// <see langword="true"/> если есть хотя бы 1 элемент;
        /// иначе <see langword="false"/>.
        /// </returns>
        Task<bool> AnyAsync(CancellationToken cancellationToken = default);
    }
}
