using MusicService.Music.Domain;
using MusicService.SharedKernel.Repos;

namespace MusicService.Application.Service
{
    /// <summary>
    ///  DTO каталог для <see cref="ArtistType"/>.
    /// </summary>
    /// <param name="catalog">Базовый каталог.</param>
    public class ArtistTypeCatalogService(ICatalog<ArtistType> catalog) : ICatalog<string>
    {
        private class ArtistTypeStringComparer : IEqualityComparer<string>
        {
            public bool Equals(string? x, string? y)
            {
                ArtistType xCode = new(x);
                ArtistType yCode = new(y);
                return xCode.Equals(yCode);
            }
            public int GetHashCode(string obj) => obj.GetHashCode(StringComparison.OrdinalIgnoreCase);
        }

        /// <inheritdoc/>
        public IEqualityComparer<string> Comparer { get; } = new ArtistTypeStringComparer();

        /// <inheritdoc/>
        public Task<bool> AnyAsync(CancellationToken cancellationToken = default) => catalog.AnyAsync(cancellationToken);

        /// <inheritdoc/>
        public Task<long> CountAsync(CancellationToken cancellationToken = default) => catalog.CountAsync(cancellationToken);

        /// <inheritdoc/>
        public Task<bool> ContainsAsync(string item, CancellationToken cancellationToken = default) => catalog.ContainsAsync(new(item), cancellationToken);

        /// <inheritdoc/>
        public async IAsyncEnumerator<string> GetAsyncEnumerator(CancellationToken cancellationToken = default)
        {
            await foreach(var item in catalog.WithCancellation(cancellationToken).ConfigureAwait(false))
            {
                yield return item.Code;
            }
        }

        /// <inheritdoc/>
        public Task AddAsync(string item, CancellationToken cancellationToken = default) => catalog.AddAsync(new(item), cancellationToken);

        /// <inheritdoc/>
        public Task<bool> TryAddAsync(string item, CancellationToken cancellationToken = default) => catalog.TryAddAsync(new(item), cancellationToken);

        /// <inheritdoc/>
        public Task UpdateAsync(string oldItem, string newItem, CancellationToken cancellationToken = default) => catalog.UpdateAsync(new(oldItem), new(newItem), cancellationToken);

        /// <inheritdoc/>
        public Task<bool> TryUpdateAsync(string oldItem, string newItem, CancellationToken cancellationToken = default) => catalog.TryUpdateAsync(new(oldItem), new(newItem), cancellationToken);

        /// <inheritdoc/>
        public Task<bool> RemoveAsync(string item, CancellationToken cancellationToken = default) => catalog.RemoveAsync(new(item), cancellationToken);
    }
}
