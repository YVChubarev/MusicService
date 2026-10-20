using MusicService.Music.Domain;
using MusicService.Music.Infrastructure.File.Json;
using MusicService.SharedKernel.Repos;

namespace MusicService.Music.Infrastructure.File
{
    /// <summary>
    /// Типизированный JSON-репозиторий <see cref="Artist"/>.
    /// </summary>
    /// <remarks>
    /// Тонкая публичная обёртка над <see cref="JsonMusicRepository{T}"/>:
    /// скрывает <c>internal</c>-реализацию и фиксирует тип элемента <see cref="Artist"/>.
    /// </remarks>
    /// <param name="filePath">Путь к файлу репозитория.</param>
    /// <exception cref="FileNotFoundException">Если <paramref name="filePath"/> не существует.</exception>
    /// <exception cref="ArgumentException">Если <paramref name="filePath"/> пуст.</exception>
    /// <exception cref="ArgumentNullException">Если <paramref name="filePath"/>  <c>null</c>.</exception>
    public sealed class ArtistRepository(string filePath) : IRepository<Artist>, IAsyncDisposable
    {
        private readonly JsonMusicRepository<Artist> _inner = new(filePath, JsonOptions.Default);

        /// <inheritdoc/>
        public IEqualityComparer<Artist> Comparer => _inner.Comparer;
        
        /// <inheritdoc/>
        public Task AddAsync(Artist item, CancellationToken cancellationToken = default) => _inner.AddAsync(item, cancellationToken);
        
        /// <inheritdoc/>
        public Task<bool> AnyAsync(CancellationToken cancellationToken = default) => _inner.AnyAsync(cancellationToken);
        
        /// <inheritdoc/>
        public Task<bool> ContainsAsync(Guid id, CancellationToken cancellationToken = default) => _inner.ContainsAsync(id, cancellationToken);
        
        /// <inheritdoc/>
        public Task<bool> ContainsAsync(Artist item, CancellationToken cancellationToken = default) => _inner.ContainsAsync(item, cancellationToken);
        
        /// <inheritdoc/>
        public Task<long> CountAsync(CancellationToken cancellationToken = default) => _inner.CountAsync(cancellationToken);

        /// <inheritdoc/>
        public async ValueTask DisposeAsync() => await _inner.DisposeAsync().ConfigureAwait(false);
        
        /// <inheritdoc/>
        public IAsyncEnumerator<Artist> GetAsyncEnumerator(CancellationToken cancellationToken = default) => _inner.GetAsyncEnumerator(cancellationToken);
        
        /// <inheritdoc/>
        public IAsyncEnumerable<Guid> GetIdsAsync(CancellationToken cancellationToken = default) => _inner.GetIdsAsync(cancellationToken);
        
        /// <inheritdoc/>
        public Task<Artist> GetValueAsync(Guid id, CancellationToken cancellationToken = default) => _inner.GetValueAsync(id, cancellationToken);
        
        /// <inheritdoc/>
        public IAsyncEnumerable<Artist> GetValuesAsync(IReadOnlyCollection<Guid> keys, CancellationToken cancellationToken = default) => _inner.GetValuesAsync(keys, cancellationToken);
        
        /// <inheritdoc/>
        public Task<bool> RemoveAsync(Guid id, CancellationToken cancellationToken = default) => _inner.RemoveAsync(id, cancellationToken);
        
        /// <inheritdoc/>
        public Task<bool> TryAddAsync(Artist item, CancellationToken cancellationToken = default) => _inner.TryAddAsync(item, cancellationToken);
        
        /// <inheritdoc/>
        public Task<Artist?> TryGetValueAsync(Guid key, CancellationToken cancellationToken = default) => _inner.TryGetValueAsync(key, cancellationToken);

        /// <inheritdoc/>
        public Task UpdateAsync(Artist item, CancellationToken cancellationToken = default) => _inner.UpdateAsync(item, cancellationToken);
    }
}
