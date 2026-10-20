using MusicService.Music.Domain;
using MusicService.SharedKernel.Repos;
using System.Text;

namespace MusicService.Music.Infrastructure.File
{
    public sealed class ArtistTypeCatalog(string filePath, int lruCapacity = 256) : ICatalog<ArtistType>, IAsyncDisposable
    {
        private static readonly Encoding Utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        private readonly FileCatalog<ArtistType> _inner = new(
            filePath,
            static bytes => new ArtistType(Utf8NoBom.GetString(bytes)),
            static artistType => Utf8NoBom.GetBytes(artistType.Code),
            EqualityComparer<ArtistType>.Default,
            lruCapacity);

        /// <inheritdoc/>
        public IEqualityComparer<ArtistType> Comparer => _inner.Comparer;

        /// <inheritdoc/>
        /// <exception cref="ArgumentException">Если <paramref name="item"/> — <see cref="ArtistType.Unknown"/>.</exception>
        public Task AddAsync(ArtistType item, CancellationToken cancellationToken = default)
        {
            if (item.IsUnknown)
                throw new ArgumentException("Unknown artist type cannot be added to the catalog.", nameof(item));
            return _inner.AddAsync(item, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<bool> AnyAsync(CancellationToken cancellationToken = default)
        {
            return _inner.AnyAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public Task<bool> ContainsAsync(ArtistType item, CancellationToken cancellationToken = default)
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
        public IAsyncEnumerator<ArtistType> GetAsyncEnumerator(CancellationToken cancellationToken = default)
        {
            return _inner.GetAsyncEnumerator(cancellationToken);
        }

        /// <inheritdoc/>
        public Task<bool> RemoveAsync(ArtistType item, CancellationToken cancellationToken = default)
        {
            return _inner.RemoveAsync(item, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<bool> TryAddAsync(ArtistType item, CancellationToken cancellationToken = default)
        {
            if (item.IsUnknown) return Task.FromResult(false);
            return _inner.TryAddAsync(item, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<bool> TryUpdateAsync(ArtistType oldItem, ArtistType newItem, CancellationToken cancellationToken = default)
        {
            if (newItem.IsUnknown) return Task.FromResult(false);
            return _inner.TryUpdateAsync(oldItem, newItem, cancellationToken);
        }

        /// <inheritdoc/>
        /// <exception cref="ArgumentException">Если <paramref name="item"/> — <see cref="ArtistType.Unknown"/>.</exception>
        public Task UpdateAsync(ArtistType oldItem, ArtistType newItem, CancellationToken cancellationToken = default)
        {
            if (newItem.IsUnknown)
                throw new ArgumentException("Unknown artist type cannot be added to the catalog.", nameof(newItem));
            return _inner.UpdateAsync(oldItem, newItem, cancellationToken);
        }
    }
}
