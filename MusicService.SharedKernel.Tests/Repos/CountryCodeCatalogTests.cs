using MusicService.SharedKernel.Repos;
using System.Reflection;

namespace MusicService.SharedKernel.Tests.Repos
{
    public class CountryCodeCatalogTests
    {
        private readonly CountryCodeCatalog _catalog = new();

        // ─────────────────────────────────────────────────────────────────────────
        // Контракт IReadOnlyCatalog<T>
        // ─────────────────────────────────────────────────────────────────────────

        [Fact]
        public async Task Count_Returns249_StandardIsoCount()
            => Assert.Equal(249, await _catalog.CountAsync());

        [Fact]
        public async Task Any_ReturnsTrue()
            => Assert.True(await _catalog.AnyAsync());

        [Fact]
        public void Comparer_IsNotNull()
            => Assert.NotNull(_catalog.Comparer);

        [Fact]
        public void Comparer_IsCaseInsensitive()
        {
            // Проверяем не каталог, а его компаратор: он должен считать
            // "RU" и "ru" одним элементом — иначе HashSet внутри каталога
            // не нашёл бы элемент по другому регистру.
            var upper = new CountryCode("RU");
            var lower = new CountryCode("ru");

            Assert.True(_catalog.Comparer.Equals(upper, lower));
            Assert.Equal(_catalog.Comparer.GetHashCode(upper), _catalog.Comparer.GetHashCode(lower));
        }

        [Theory]
        [InlineData("RU")]
        [InlineData("US")]
        [InlineData("GB")]
        [InlineData("DE")]
        [InlineData("AQ")]
        [InlineData("ZW")]
        [InlineData("JP")]
        [InlineData("BR")]
        public async Task Contains_KnownCode_ReturnsTrue(string code)
            => Assert.True(await _catalog.ContainsAsync(new CountryCode(code)));

        [Theory]
        [InlineData("ru")]
        [InlineData("rU")]
        [InlineData("RU ")]
        [InlineData(" ru")]
        public async Task Contains_IsCaseAndWhitespaceInsensitive_ThroughValueObject(string code)
            => Assert.True(await _catalog.ContainsAsync(new CountryCode(code)));

        [Fact]
        public async Task Contains_UnknownButFormatValidCode_ReturnsFalse()
        {
            // "XX" — валидный формат ISO alpha-2 (2 латинские буквы), но нет в стандарте.
            // VO пропустит, каталог — отклонит.
            Assert.False(await _catalog.ContainsAsync(new CountryCode("XX")));
        }

        [Fact]
        public async Task Contains_Null_ReturnsFalse()
            => Assert.False(await _catalog.ContainsAsync(null!));

        [Fact]
        public async Task Enumerate_YieldsAllCodes_WithoutDuplicates()
        {
            var seen = new HashSet<CountryCode>();
            await foreach (var code in _catalog)
                Assert.True(seen.Add(code), $"Duplicate: {code}");

            Assert.Equal(249, seen.Count);
        }

        [Fact]
        public async Task Enumerate_IsDeterministic()
        {
            var first = new List<CountryCode>();
            var second = new List<CountryCode>();

            await foreach (var c in _catalog) first.Add(c);
            await foreach (var c in _catalog) second.Add(c);

            Assert.Equal(first, second);
        }

        [Fact]
        public async Task Enumerate_IsAlphabeticallyOrdered()
        {
            var codes = new List<CountryCode>();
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
        public void StaticFields_Count_Is249()
            => Assert.Equal(249, GetStaticFieldValues().Count);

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
            // Если кто-то добавил поле, но забыл добавить его в Codes —
            // ContainsAsync вернёт false, и тест упадёт с именем поля.
            foreach (var field in GetStaticFields())
            {
                var value = (CountryCode)field.GetValue(null)!;
                Assert.True(
                    await _catalog.ContainsAsync(value),
                    $"Static field {field.Name} ({value}) is missing in the catalog.");
            }
        }

        [Fact]
        public async Task EnumeratedItems_AreReferenceEqualToStaticFields()
        {
            // Гарантия единственного экземпляра: элемент, отданный итератором,
            // должен быть тем же объектом, что и в статическом поле.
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
            // Точечная проверка: имя поля соответствует ISO-коду.
            Assert.Equal("RU", CountryCodeCatalog.Russia.Code);
            Assert.Equal("US", CountryCodeCatalog.UnitedStates.Code);
            Assert.Equal("GB", CountryCodeCatalog.UnitedKingdom.Code);
            Assert.Equal("DE", CountryCodeCatalog.Germany.Code);
            Assert.Equal("JP", CountryCodeCatalog.Japan.Code);
            Assert.Equal("AQ", CountryCodeCatalog.Antarctica.Code);
            Assert.Equal("ZW", CountryCodeCatalog.Zimbabwe.Code);
        }

        [Fact]
        public void FirstAndLast_AreExpectedCodes()
        {
            // Первый и последний по алфавиту — инвариант перечисления.
            Assert.Equal("AD", CountryCodeCatalog.Andorra.Code);
            Assert.Equal("ZW", CountryCodeCatalog.Zimbabwe.Code);
        }

        // ─────────────────────────────────────────────────────────────────────────
        // Helpers
        // ─────────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Все публичные статические readonly-поля типа <see cref="CountryCode"/>.
        /// </summary>
        /// <remarks>
        /// Приватные поля <c>Codes</c> (тип <c>IReadOnlyList&lt;CountryCode&gt;</c>)
        /// и <c>CodeSet</c> (тип <c>HashSet&lt;CountryCode&gt;</c>) не попадают:
        /// их тип не равен <see cref="CountryCode"/>.
        /// </remarks>
        private static IReadOnlyList<FieldInfo> GetStaticFields()
            => typeof(CountryCodeCatalog)
                .GetFields(BindingFlags.Public | BindingFlags.Static)
                .Where(f => f is { FieldType: var t, IsInitOnly: true } && t == typeof(CountryCode))
                .ToList();

        private static IReadOnlyList<CountryCode> GetStaticFieldValues()
            => GetStaticFields()
                .Select(f => (CountryCode)f.GetValue(null)!)
                .ToList();
    }
}
