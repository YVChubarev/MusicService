namespace MusicService.SharedKernel.Repos
{
    /// <summary>
    /// Каталог уникальных элементов.
    /// </summary>
    /// <typeparam name="T">Тип элементов.</typeparam>
    public interface ICatalog<T> : IReadOnlyCatalog<T> where T : notnull
    {

        /// <summary>
        /// Добавляет элемент в каталог.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <exception cref="ArgumentNullException">Возникает когда <paramref name="item"/> <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Возникает когда <paramref name="item"/> является недопустимым.</exception>
        /// <exception cref="InvalidOperationException">Возникает при добавлении <paramref name="item"/>, уже имеющийся в каталоге.</exception>
        /// <remarks>
        /// <paramref name="item"/> не может быть <see langword="null"/>.
        /// <br/>
        /// <paramref name="item"/> не может повторяться.
        /// </remarks>
        Task AddAsync(T item, CancellationToken cancellationToken = default);

        /// <summary>
        /// Добавляет элемент в каталог.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>
        /// <see langword="true"/> если элемент был добавлен в каталог;
        /// <see langword="false"/> если идентичный ему элемент уже есть, или при попытке передать <see langword="null"/> или недопустимый элемент.
        /// </returns>
        Task<bool> TryAddAsync(T item, CancellationToken cancellationToken = default);

        /// <summary>
        /// Заменяет элемент в каталоге.
        /// </summary>
        /// <param name="oldItem">Элемент, который необходимо заменить.</param>
        /// <param name="newItem">Новое значение.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <exception cref="ArgumentNullException">Возникает когда <paramref name="oldItem"/> или <paramref name="newItem"/> <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Возникает когда <paramref name="oldItem"/> или <paramref name="newItem"/> являются недопустимыми.</exception>
        /// <exception cref="InvalidOperationException">Возникает если в репозитории нет элемента с таким идентификатором,
        /// либо при попытке установить элемент который вызоват дублирование.</exception>
        /// <remarks>
        /// <paramref name="oldItem"/> не может быть <see langword="null"/>.
        /// <br/>
        /// <paramref name="oldItem"/> должен быть в каталоге.
        /// <br/>
        /// <paramref name="newItem"/> не может быть <see langword="null"/>.
        /// <br/>
        /// <paramref name="newItem"/> не может содержаться в списке.
        /// </remarks>
        Task UpdateAsync(T oldItem, T newItem, CancellationToken cancellationToken = default);

        /// <summary>
        /// Заменяет элемент в каталоге.
        /// </summary>
        /// <param name="oldItem">Элемент, который необходимо заменить.</param>
        /// <param name="newItem">Новое значение.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>
        /// <see langword="true"/> если элемент был заменён в каталоге;
        /// <see langword="false"/> если <paramref name="oldItem"/> не найден, при попытке задать <see langword="null"/> или недопустимый, а также при попытке задать уже имеющийся элемент.
        /// </returns>
        Task<bool> TryUpdateAsync(T oldItem, T newItem, CancellationToken cancellationToken = default);

        /// <summary>
        /// Удаляет элемент из каталога.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>
        /// <see langword="true"/> если элемент был удалён из каталога;
        /// <see langword="false"/> если <paramref name="item"/> не был найден.
        /// </returns>
        Task<bool> RemoveAsync(T item, CancellationToken cancellationToken = default);
    }
}
