using MusicService.SharedKernel;
using MusicService.SharedKernel.Repos;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace MusicService.Music.Infrastructure.File
{
    /// <summary>
    /// JSON-репозиторий сущностей <see cref="IHasGuid"/> поверх <see cref="FileCatalog{T}"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Формат файла — как у <see cref="FileCatalog{T}"/> (заголовок + length-prefixed записи),
    /// но каждый элемент сериализуется в JSON через <see cref="JsonSerializer"/>.
    /// Файл целиком в память не читается: <see cref="FileCatalog{T}"/> читает записи
    /// по требованию и кэширует распарсенные элементы в LRU.
    /// </para>
    /// <para>
    /// <b>Операции по значению</b> (<see cref="ContainsAsync(T, CancellationToken)"/>,
    /// <see cref="UpdateAsync(T, T, CancellationToken)"/>, <see cref="RemoveAsync(T, CancellationToken)"/>)
    /// делегируются в <see cref="FileCatalog{T}"/> и работают через <see cref="Comparer"/>.
    /// Для <c>Artist</c>/<c>Song</c>/<c>Record</c> он сравнивает по <see cref="IHasGuid.Id"/>.
    /// </para>
    /// <para>
    /// <b>Операции по <see cref="Guid"/></b> (<see cref="GetValueAsync"/>, <see cref="RemoveAsync(Guid, CancellationToken)"/>
    /// и т.д.) реализованы перечислением файла: O(n) на файл, но без загрузки всего содержимого
    /// в память (элементы материализуются по одному и попадают в LRU).
    /// Для справочников в десятки-сотни записей — приемлемо; при росте — переезд на БД.
    /// </para>
    /// </remarks>
    internal sealed class JsonMusicRepository<T> : IRepository<T>, IAsyncDisposable where T : notnull, IHasGuid
    {
        private class IHasGuidEqualityComparer : IEqualityComparer<T>
        {
            public static readonly IHasGuidEqualityComparer Instance = new();
            public bool Equals(T? x, T? y) => x?.Id == y?.Id;
            public int GetHashCode(T obj) => obj.Id.GetHashCode();
        }

        private readonly SemaphoreSlim _lock = new(1, 1);
        private readonly FileCatalog<T> _inner;

        /// <inheritdoc cref="JsonMusicRepository{T}"/>
        /// <param name="filePath">Путь к JSON-файлу.</param>
        /// <param name="options">Опции сериализации (см. <see cref="JsonOptions.Default"/>).</param>
        /// <exception cref="ArgumentNullException">Если <paramref name="options"/> <c>null</c>.</exception>
        /// <exception cref="FileNotFoundException">Если <paramref name="filePath"/> не существует.</exception>
        /// <exception cref="ArgumentException">Если <paramref name="filePath"/> <c>null</c> или пуст.</exception>
        public JsonMusicRepository(string filePath, JsonSerializerOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);
            _inner = new(
            filePath,
            bytes => JsonSerializer.Deserialize<T>(bytes, options) ?? throw new FileStorageException($"JSON for '{typeof(T).Name}' deserialized to null."),
            item => JsonSerializer.SerializeToUtf8Bytes(item, options),
            IHasGuidEqualityComparer.Instance);
        }

        /// <inheritdoc/>
        public IEqualityComparer<T> Comparer => _inner.Comparer;

        /// <inheritdoc/>
        public async ValueTask DisposeAsync()
        {
            await _inner.DisposeAsync().ConfigureAwait(false);
            _lock.Dispose();
        }

        /// <inheritdoc/>
        public async Task AddAsync(T item, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(item);
            await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                await _inner.AddAsync(item, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                _lock.Release();
            }
        }

        /// <inheritdoc/>
        public async Task<bool> AnyAsync(CancellationToken cancellationToken)
        {
            return await _inner.AnyAsync(cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public async Task<bool> ContainsAsync(Guid id, CancellationToken cancellationToken)
        {
            await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                return (await FindByIdAsync(id, cancellationToken).ConfigureAwait(false)).IsFind;
            }
            finally
            {
                _lock.Release();
            }
        }

        /// <inheritdoc/>
        public async Task<bool> ContainsAsync(T item, CancellationToken cancellationToken)
        {
            if (item is null) return false;
            return await _inner.ContainsAsync(item, cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public async Task<long> CountAsync(CancellationToken cancellationToken)
        {
            return await _inner.CountAsync(cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken)
        {
            return _inner.GetAsyncEnumerator(cancellationToken);
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<Guid> GetIdsAsync([EnumeratorCancellation] CancellationToken cancellationToken)
        {
            await foreach (var item in _inner.WithCancellation(cancellationToken).ConfigureAwait(false))
            {
                yield return item.Id;
            }
        }

        /// <inheritdoc/>
        public async Task<T> GetValueAsync(Guid id, CancellationToken cancellationToken)
        {
            await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                var (isFind, item) = await FindByIdAsync(id, cancellationToken).ConfigureAwait(false);
                if (!isFind || item is null) throw new KeyNotFoundException($"Item with id '{id}' not found in repository.");
                return item;
            }
            finally
            {
                _lock.Release();
            }
        }

        /// <inheritdoc/>
        public async IAsyncEnumerable<T> GetValuesAsync(IReadOnlyCollection<Guid> keys, [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(keys);
            var keySet = keys.ToHashSet();
            await foreach (var item in _inner.WithCancellation(cancellationToken).ConfigureAwait(false))
            {
                if (keySet.Contains(item.Id)) yield return item;
            }
        }

        /// <inheritdoc/>
        public async Task<bool> RemoveAsync(Guid id, CancellationToken cancellationToken)
        {
            await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                var (isFind, item) = await FindByIdAsync(id, cancellationToken).ConfigureAwait(false);
                if (!isFind || item is null) return false;
                return await _inner.RemoveAsync(item, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                _lock.Release();
            }
        }

        /// <inheritdoc/>
        public async Task<bool> TryAddAsync(T item, CancellationToken cancellationToken)
        {
            if (item is null) return false;
            await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                return await _inner.TryAddAsync(item, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                _lock.Release();
            }
        }

        /// <inheritdoc/>
        public async Task<T?> TryGetValueAsync(Guid key, CancellationToken cancellationToken)
        {
            await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                return (await FindByIdAsync(key, cancellationToken).ConfigureAwait(false)).Value;
            }
            finally
            {
                _lock.Release();
            }
        }

        /// <inheritdoc/>
        public async Task UpdateAsync(T item, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(item);
            await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                var (isFind, oldItem) = await FindByIdAsync(item.Id, cancellationToken).ConfigureAwait(false);
                if (!isFind || oldItem is null) throw new KeyNotFoundException($"Item with id '{item.Id}' not found in repository.");
                await _inner.RemoveAsync(oldItem, cancellationToken).ConfigureAwait(false);
                await _inner.AddAsync(item, default).ConfigureAwait(false);
            }
            finally
            {
                _lock.Release();
            }
        }

        private async Task<(bool IsFind, T? Value)> FindByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            await foreach (var item in _inner.WithCancellation(cancellationToken).ConfigureAwait(false))
            {
                if (item.Id == id) return (true,item);
            }
            return (false,default);
        }
    }
}
