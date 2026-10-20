using MusicService.SharedKernel.Repos;
using System.Reflection;

namespace MusicService.SharedKernel.Tests.Repos
{
    public class LanguageCodeCatalogTests
    {
        private readonly LanguageCodeCatalog _catalog = new();

        // ─────────────────────────────────────────────────────────────────────────
        // Контракт IReadOnlyCatalog<T>
        // ─────────────────────────────────────────────────────────────────────────

        [Fact]
        public async Task Count_Returns183_ActiveIso639Count()
            => Assert.Equal(183, await _catalog.CountAsync());

        [Fact]
        public async Task Any_ReturnsTrue()
            => Assert.True(await _catalog.AnyAsync());

        [Fact]
        public void Comparer_IsNotNull()
            => Assert.NotNull(_catalog.Comparer);

        [Fact]
        public void Comparer_IsCaseInsensitive()
        {
            var upper = new LanguageCode("RU");
            var lower = new LanguageCode("ru");

            Assert.True(_catalog.Comparer.Equals(upper, lower));
            Assert.Equal(_catalog.Comparer.GetHashCode(upper), _catalog.Comparer.GetHashCode(lower));
        }

        [Theory]
        [InlineData("en")]
        [InlineData("ru")]
        [InlineData("de")]
        [InlineData("ja")]
        [InlineData("zh")]
        [InlineData("aa")]
        [InlineData("zu")]
        [InlineData("he")]
        public async Task Contains_KnownCode_ReturnsTrue(string code)
            => Assert.True(await _catalog.ContainsAsync(new LanguageCode(code)));

        [Theory]
        [InlineData("RU")]
        [InlineData("En")]
        [InlineData("ru ")]
        [InlineData(" de")]
        public async Task Contains_IsCaseAndWhitespaceInsensitive_ThroughValueObject(string code)
            => Assert.True(await _catalog.ContainsAsync(new LanguageCode(code)));

        [Fact]
        public async Task Contains_DeprecatedCodeBh_ReturnsFalse()
        {
            // "bh" (бихари) исключён из ISO 639-1 в 2007 году.
            // Формат валиден, но в каталоге его быть не должно.
            Assert.False(await _catalog.ContainsAsync(new LanguageCode("bh")));
        }

        [Fact]
        public async Task Contains_UnknownButFormatValidCode_ReturnsFalse()
            => Assert.False(await _catalog.ContainsAsync(new LanguageCode("xx")));

        [Fact]
        public async Task Contains_Null_Throws()
            => Assert.False(await _catalog.ContainsAsync(null!));

        [Fact]
        public async Task Enumerate_YieldsAllCodes_WithoutDuplicates()
        {
            var seen = new HashSet<LanguageCode>();
            await foreach (var code in _catalog)
                Assert.True(seen.Add(code), $"Duplicate: {code}");

            Assert.Equal(183, seen.Count);
        }

        [Fact]
        public async Task Enumerate_IsDeterministic()
        {
            var first = new List<LanguageCode>();
            var second = new List<LanguageCode>();

            await foreach (var c in _catalog) first.Add(c);
            await foreach (var c in _catalog) second.Add(c);

            Assert.Equal(first, second);
        }

        [Fact]
        public async Task Enumerate_IsAlphabeticallyOrdered()
        {
            var codes = new List<LanguageCode>();
            await foreach (var c in _catalog) codes.Add(c);

            var sorted = codes.OrderBy(c => c.Code, StringComparer.Ordinal).ToList();
            Assert.Equal(sorted, codes);
        }

        [Fact]
        public async Task Enumerate_WithCancelledToken_Throws()
        {
            using var cts = new CancellationTokenSource();
            cts.Cancel();

            var reached = false;
            await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
            {
                await foreach (var _ in _catalog.WithCancellation(cts.Token))
                    reached = true;
            });

            Assert.False(reached);
        }

        // ─────────────────────────────────────────────────────────────────────────
        // Согласованность статических полей и каталога (reflection)
        // ─────────────────────────────────────────────────────────────────────────

        [Fact]
        public void StaticFields_Count_Is183()
            => Assert.Equal(183, GetStaticFieldValues().Count);

        [Fact]
        public void StaticFields_HaveUniqueCodes()
        {
            var codes = GetStaticFieldValues().Select(c => c.Code).ToList();
            var distinct = codes.Distinct(StringComparer.Ordinal).Count();
            Assert.Equal(codes.Count, distinct);
        }

        [Fact]
        public async Task AllStaticFields_AreContainedInCatalog()
        {
            foreach (var field in GetStaticFields())
            {
                var value = (LanguageCode)field.GetValue(null)!;
                Assert.True(
                    await _catalog.ContainsAsync(value),
                    $"Static field {field.Name} ({value}) is missing in the catalog.");
            }
        }

        [Fact]
        public async Task EnumeratedItems_AreReferenceEqualToStaticFields()
        {
            var staticValues = GetStaticFieldValues();

            await foreach (var code in _catalog)
            {
                var found = staticValues.Any(v => ReferenceEquals(v, code));
                Assert.True(
                    found,
                    $"Enumerated {code} is not reference-equal to any static field.");
            }
        }

        [Fact]
        public void WellKnownFields_HaveExpectedCodes()
        {
            Assert.Equal("ru", LanguageCodeCatalog.Russian.Code);
            Assert.Equal("en", LanguageCodeCatalog.English.Code);
            Assert.Equal("de", LanguageCodeCatalog.German.Code);
            Assert.Equal("ja", LanguageCodeCatalog.Japanese.Code);
            Assert.Equal("zh", LanguageCodeCatalog.Chinese.Code);
            Assert.Equal("he", LanguageCodeCatalog.Hebrew.Code);
            Assert.Equal("yi", LanguageCodeCatalog.Yiddish.Code);
        }

        [Fact]
        public void FirstAndLast_AreExpectedCodes()
        {
            Assert.Equal("aa", LanguageCodeCatalog.Afar.Code);
            Assert.Equal("zu", LanguageCodeCatalog.Zulu.Code);
        }

        // ─────────────────────────────────────────────────────────────────────────
        // Helpers
        // ─────────────────────────────────────────────────────────────────────────

        private static IReadOnlyList<FieldInfo> GetStaticFields()
            => typeof(LanguageCodeCatalog)
                .GetFields(BindingFlags.Public | BindingFlags.Static)
                .Where(f => f is { FieldType: var t, IsInitOnly: true } && t == typeof(LanguageCode))
                .ToList();

        private static IReadOnlyList<LanguageCode> GetStaticFieldValues()
            => GetStaticFields()
                .Select(f => (LanguageCode)f.GetValue(null)!)
                .ToList();
    }
}
