using MusicService.SharedKernel;
using MusicService.SharedKernel.Repos;

namespace MusicService.Application.Service
{
    /// <summary>
    ///  DTO каталог для <see cref="CountryCode"/>.
    /// </summary>
    /// <param name="catalog">Базовый каталог.</param>
    public class CountryCodeCatalogService(IReadOnlyCatalog<CountryCode> catalog) : IReadOnlyCatalog<string>
    {
        private class CountryCodeStringComparer : IEqualityComparer<string>
        {
            public bool Equals(string? x, string? y)
            {
                if (x is null && y is null) return true;
                if (x is null || y is null) return false;
                try
                {
                    CountryCode xCode = new(x);
                    CountryCode yCode = new(y);
                    return xCode.Equals(yCode);
                }
                catch (ArgumentException) { /* ignore */ }
                return string.Equals(x, y, StringComparison.OrdinalIgnoreCase);
            }
            public int GetHashCode(string obj) => obj.GetHashCode(StringComparison.OrdinalIgnoreCase);
        }

        /// <inheritdoc/>
        public IEqualityComparer<string> Comparer { get; } = new CountryCodeStringComparer();

        /// <inheritdoc/>
        public Task<bool> AnyAsync(CancellationToken cancellationToken = default) => catalog.AnyAsync(cancellationToken);

        /// <inheritdoc/>
        public async Task<bool> ContainsAsync(string item, CancellationToken cancellationToken = default)
        {
            CountryCode code;
            try
            {
                code = new(item);
            }
            catch (ArgumentException)
            {
                return false;
            }
            return await catalog.ContainsAsync(code, cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public Task<long> CountAsync(CancellationToken cancellationToken = default) => catalog.CountAsync(cancellationToken);

        /// <inheritdoc/>
        public async IAsyncEnumerator<string> GetAsyncEnumerator(CancellationToken cancellationToken = default)
        {
            await foreach (var countryCode in catalog.WithCancellation(cancellationToken).ConfigureAwait(false))
            {
                yield return countryCode.Code;
            }
        }
    }
}
