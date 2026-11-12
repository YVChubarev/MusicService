using MusicService.Application.Abstractions;
using MusicService.Domain;

namespace MusicService.InMemoryInfrastructure
{
    /// <summary>
    /// InMemory-реализация глобального справочника качеств.
    /// </summary>
    /// <remarks>
    /// Набор фиксирован и неизменяем, регистрируется как <c>Singleton</c>.
    /// </remarks>
    public sealed class QualityRegistry : IQualityRegistry
    {
        private static readonly Quality Low = new("low", 1);
        private static readonly Quality Medium = new("medium", 2);
        private static readonly Quality High = new("high", 3);
        private static readonly Quality Lossless = new("lossless", 4);
        private static readonly IReadOnlyList<Quality> AllOrdered =
        [
            Low, Medium, High, Lossless
        ];
        private static readonly Dictionary<string, Quality> ByCode =
            AllOrdered.ToDictionary(q => q.Code, StringComparer.OrdinalIgnoreCase);

        /// <inheritdoc/>
        public async Task<Quality?> FindAsync(string code, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(code))
                return null;

            ByCode.TryGetValue(code.Trim(), out var quality);
            return quality;
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyList<Quality>> GetAllAsync(CancellationToken cancellationToken = default) => AllOrdered;

        /// <inheritdoc/>
        public async Task<Quality?> GetMaxAsync(CancellationToken cancellationToken = default)
        {
            IReadOnlyList<Quality> qualities = await GetAllAsync(cancellationToken);
            return qualities.Max();
        }
    }
}
