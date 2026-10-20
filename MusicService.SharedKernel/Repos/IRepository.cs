namespace MusicService.SharedKernel.Repos
{
    /// <summary>
    /// Предоставляет операции для добавления, замены и удаления элементов в репозитории.
    /// </summary>
    /// <typeparam name="T">Тип элементов репозитория.</typeparam>
    public interface IRepository<T> : IReadOnlyRepository<T> where T : notnull, IHasGuid
    {
        /// <summary>
        /// Добавляет элемент в репозиторий. Если элемент с таким идентификатором уже есть, то вызывается исключение.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <exception cref="ArgumentNullException">Возникает когда <paramref name="item"/> <c>null</c>.</exception>
        /// <exception cref="ArgumentException">Возникает когда <paramref name="item"/> имеет недопустимый идентификатор.</exception>
        /// <exception cref="InvalidOperationException">Возникает когда <paramref name="item"/> уже существует в репозитории.</exception>
        Task AddAsync(T item, CancellationToken cancellationToken = default);

        /// <summary>
        /// Добавляет элемент в репозиторий. Ошибок не вызывает.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns><see langword="true"/> если элемент был добавлен в репозиторий; <see langword="false"/> если <paramref name="item"/> уже существует в репозитории.</returns>
        Task<bool> TryAddAsync(T item, CancellationToken cancellationToken = default);

        /// <summary>
        /// Заменяет элемент с таким же идентификатором в репозитории. Если такого элемента нет, то вызывается исключение.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <exception cref="ArgumentNullException">Возникает когда <paramref name="item"/> <c>null</c>.</exception>
        /// <exception cref="KeyNotFoundException">Возникает если в репозитории нет элемента с таким идентификатором.</exception>
        /// <remarks>
        /// <para>
        /// <paramref name="item"/> не может быть <see langword="null"/>.
        /// <br/>
        /// <paramref name="item"/> не может иметь <see cref="IHasGuid.Id"/>, отсутствующий в репозитории.
        /// </para>
        /// </remarks>
        Task UpdateAsync(T item, CancellationToken cancellationToken = default);

        /// <summary>
        /// Исключает элемент с указанным идентификатором из репозитория.
        /// </summary>
        /// <param name="id">Идентификатор.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>
        /// <see langword="true"/> если элемент был удалён из каталога;
        /// <see langword="false"/> если <paramref name="id"/> не был найден.
        /// </returns>
        Task<bool> RemoveAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
