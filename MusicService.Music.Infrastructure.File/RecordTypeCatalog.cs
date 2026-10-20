using MusicService.Music.Domain;
using MusicService.SharedKernel.Repos;
using System.Text;

namespace MusicService.Music.Infrastructure.File
{
    public sealed class RecordTypeCatalog(string filePath, int lruCapacity = 256) : ICatalog<RecordType>, IAsyncDisposable
    {
        private static readonly Encoding Utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        private readonly FileCatalog<RecordType> _inner = new(
            filePath,
            static bytes => new RecordType(Utf8NoBom.GetString(bytes)),
            static recordType => Utf8NoBom.GetBytes(recordType.Code),
            EqualityComparer<RecordType>.Default,
            lruCapacity);

        /// <inheritdoc/>
        public IEqualityComparer<RecordType> Comparer => _inner.Comparer;

        /// <inheritdoc/>
        /// <exception cref="ArgumentException">Если <paramref name="item"/> — <see cref="RecordType.Unknown"/>.</exception>
        public Task AddAsync(RecordType item, CancellationToken cancellationToken = default)
        {
            if (item.IsUnknown)
                throw new ArgumentException("Unknown record type cannot be added to the catalog.", nameof(item));
            return _inner.AddAsync(item, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<bool> AnyAsync(CancellationToken cancellationToken = default)
        {
            return _inner.AnyAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public Task<bool> ContainsAsync(RecordType item, CancellationToken cancellationToken = default)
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
        public IAsyncEnumerator<RecordType> GetAsyncEnumerator(CancellationToken cancellationToken = default)
        {
            return _inner.GetAsyncEnumerator(cancellationToken);
        }

        /// <inheritdoc/>
        public Task<bool> RemoveAsync(RecordType item, CancellationToken cancellationToken = default)
        {
            return _inner.RemoveAsync(item, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<bool> TryAddAsync(RecordType item, CancellationToken cancellationToken = default)
        {
            if (item.IsUnknown) return Task.FromResult(false);
            return _inner.TryAddAsync(item, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<bool> TryUpdateAsync(RecordType oldItem, RecordType newItem, CancellationToken cancellationToken = default)
        {
            if (newItem.IsUnknown) return Task.FromResult(false);
            return _inner.TryUpdateAsync(oldItem, newItem, cancellationToken);
        }

        /// <inheritdoc/>
        /// <exception cref="ArgumentException">Если <paramref name="item"/> — <see cref="RecordType.Unknown"/>.</exception>
        public Task UpdateAsync(RecordType oldItem, RecordType newItem, CancellationToken cancellationToken = default)
        {
            if (newItem.IsUnknown)
                throw new ArgumentException("Unknown record type cannot be added to the catalog.", nameof(newItem));
            return _inner.UpdateAsync(oldItem, newItem, cancellationToken);
        }
    }
}
