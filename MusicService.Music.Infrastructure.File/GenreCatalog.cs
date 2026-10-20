using MusicService.Music.Domain;
using MusicService.SharedKernel.Repos;
using System.Text;

namespace MusicService.Music.Infrastructure.File
{
    /// <summary>
    /// Каталог жанров.
    /// </summary>
    /// <remarks>
    /// Код жанра хранится в файле как UTF-8 байты. <see cref="Genre.Unknown"/>
    /// (пустой код) в справочник не добавляется — защита от мусора.
    /// </remarks>
    /// <param name="filePath">Путь к файлу с кодами жанров.</param>
    /// <param name="lruCapacity">Емкость LRU-кэша.</param>
    public sealed class GenreCatalog(string filePath, int lruCapacity = 256) : ICatalog<Genre>, IAsyncDisposable
    {
        private static readonly Encoding Utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        private readonly FileCatalog<Genre> _inner = new(
            filePath,
            static bytes => new Genre(Utf8NoBom.GetString(bytes)),
            static genre => Utf8NoBom.GetBytes(genre.Code),
            EqualityComparer<Genre>.Default,
            lruCapacity);

        /// <inheritdoc/>
        public IEqualityComparer<Genre> Comparer => _inner.Comparer;

        /// <inheritdoc/>
        /// <exception cref="ArgumentException">Если <paramref name="item"/> — <see cref="Genre.Unknown"/>.</exception>"
        public Task AddAsync(Genre item, CancellationToken cancellationToken = default)
        {
            if (item.IsUnknown)
                throw new ArgumentException("Unknown genre cannot be added to the catalog.", nameof(item));
            return _inner.AddAsync(item, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<bool> AnyAsync(CancellationToken cancellationToken = default)
        {
            return _inner.AnyAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public Task<bool> ContainsAsync(Genre item, CancellationToken cancellationToken = default)
        {
            return _inner.ContainsAsync(item, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<long> CountAsync(CancellationToken cancellationToken = default)
        {
            return _inner.CountAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public ValueTask DisposeAsync()
        {
            return _inner.DisposeAsync();
        }

        /// <inheritdoc/>
        public IAsyncEnumerator<Genre> GetAsyncEnumerator(CancellationToken cancellationToken = default)
        {
            return _inner.GetAsyncEnumerator(cancellationToken);
        }

        /// <inheritdoc/>
        public Task<bool> RemoveAsync(Genre item, CancellationToken cancellationToken = default)
        {
            return _inner.RemoveAsync(item, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<bool> TryAddAsync(Genre item, CancellationToken cancellationToken = default)
        {
            if (item.IsUnknown) return Task.FromResult(false);
            return _inner.TryAddAsync(item, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<bool> TryUpdateAsync(Genre oldItem, Genre newItem, CancellationToken cancellationToken = default)
        {
            if (newItem.IsUnknown) return Task.FromResult(false);
            return _inner.TryUpdateAsync(oldItem, newItem, cancellationToken);
        }

        /// <inheritdoc/>
        /// <exception cref="ArgumentException">Если <paramref name="item"/> — <see cref="Genre.Unknown"/>.</exception>
        public Task UpdateAsync(Genre oldItem, Genre newItem, CancellationToken cancellationToken = default)
        {
            if (newItem.IsUnknown)
                throw new ArgumentException("Unknown genre cannot be added to the catalog.", nameof(newItem));
            return _inner.UpdateAsync(oldItem, newItem, cancellationToken);
        }
    }
}
