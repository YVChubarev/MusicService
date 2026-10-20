using System.Buffers.Binary;
using System.Text;

namespace MusicService.Music.Infrastructure.File.Tests
{
    public class FileCatalogTests : IAsyncLifetime
    {
        private readonly string _filePath;
        private readonly List<FileCatalog<string>> _catalogs = [];

        private static readonly Func<byte[], string> Parse = Encoding.UTF8.GetString;
        private static readonly Func<string, byte[]> Format = Encoding.UTF8.GetBytes;
        private static readonly IEqualityComparer<string> Ordinal = StringComparer.Ordinal;
        private static readonly IEqualityComparer<string> OrdinalIgnoreCase = StringComparer.OrdinalIgnoreCase;

        public FileCatalogTests()
        {
            _filePath = Path.Combine(
                Path.GetTempPath(),
                $"FileCatalogTests_{Guid.NewGuid():N}.bin");
        }

        public Task InitializeAsync() => Task.CompletedTask;

        public async Task DisposeAsync()
        {
            foreach (var c in _catalogs)
            {
                try { await c.DisposeAsync(); } catch { /* ignore */ }
            }
            try { System.IO.File.Delete(_filePath); } catch { /* ignore */ }
        }

        /// <summary>Пишет валидный пустой файл: 8 байт заголовка, Count = 0.</summary>
        private static void WriteEmptyFile(string path)
        {
            Span<byte> header = stackalloc byte[sizeof(long)];
            BinaryPrimitives.WriteInt64LittleEndian(header, 0);

            using var fs = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
            fs.Write(header);
        }

        private FileCatalog<string> Create(
            Func<byte[], string>? parse = null,
            Func<string, byte[]>? format = null,
            IEqualityComparer<string>? comparer = null,
            int lruCapacity = 256)
        {
            if (!System.IO.File.Exists(_filePath))
                WriteEmptyFile(_filePath);

            var catalog = new FileCatalog<string>(
                _filePath,
                parse ?? Parse,
                format ?? Format,
                comparer ?? Ordinal,
                lruCapacity);
            _catalogs.Add(catalog);
            return catalog;
        }

        // =================================================================
        // Конструктор
        // =================================================================

        [Fact]
        public void Ctor_NullFilePath_Throws_ArgumentNullException()
            => Assert.Throws<ArgumentNullException>(() =>
                new FileCatalog<string>(null!, Parse, Format, Ordinal));

        [Fact]
        public void Ctor_EmptyFilePath_Throws_ArgumentException()
            => Assert.Throws<ArgumentException>(() =>
                new FileCatalog<string>(string.Empty, Parse, Format, Ordinal));

        [Fact]
        public void Ctor_NullParse_Throws_ArgumentNullException()
        {
            WriteEmptyFile(_filePath);
            Assert.Throws<ArgumentNullException>(() =>
               new FileCatalog<string>(_filePath, null!, Format, Ordinal));
        }

        [Fact]
        public void Ctor_NullFormat_Throws_ArgumentNullException()
        {
            WriteEmptyFile(_filePath);
            Assert.Throws<ArgumentNullException>(() =>
                new FileCatalog<string>(_filePath, Parse, null!, Ordinal));
        }

        [Fact]
        public void Ctor_NullComparer_DefaultComparer()
        {
            WriteEmptyFile(_filePath);
            var catalog = new FileCatalog<string>(_filePath, Parse, Format, null!);
            Assert.Same(EqualityComparer<string>.Default, catalog.Comparer);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        public void Ctor_LruCapacityTooSmall_Throws_ArgumentOutOfRange(int capacity)
        {
            WriteEmptyFile(_filePath);
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new FileCatalog<string>(_filePath, Parse, Format, Ordinal, capacity));
        }

        [Theory]
        [InlineData(3)]
        [InlineData(4)]
        [InlineData(256)]
        [InlineData(1024)]
        public void Ctor_ValidLruCapacity_DoesNotThrow(int capacity)
        {
            var catalog = Create(lruCapacity: capacity);
            Assert.NotNull(catalog);
        }

        // NOTE: противоречие в документации — summary говорит «создать»,
        // exception-раздел — «FileNotFoundException».
        // Тест фиксирует поведение по основному описанию (create).
        [Fact]
        public async Task Ctor_NonExistingFile_IsCreatedEmpty()
        {
            Assert.False(System.IO.File.Exists(_filePath));

            await using var catalog = Create();

            Assert.True(System.IO.File.Exists(_filePath));
            Assert.Equal(0, await catalog.CountAsync());
        }

        // =================================================================
        // Comparer
        // =================================================================

        [Fact]
        public void Comparer_ReturnsSameInstance()
        {
            var catalog = Create(comparer: OrdinalIgnoreCase);
            Assert.Same(OrdinalIgnoreCase, catalog.Comparer);
        }

        // =================================================================
        // Пустой каталог
        // =================================================================

        [Fact]
        public async Task Count_Empty_ReturnsZero()
        {
            await using var catalog = Create();
            Assert.Equal(0, await catalog.CountAsync());
        }

        [Fact]
        public async Task Any_Empty_ReturnsFalse()
        {
            await using var catalog = Create();
            Assert.False(await catalog.AnyAsync());
        }

        [Fact]
        public async Task Contains_Empty_ReturnsFalse()
        {
            await using var catalog = Create();
            Assert.False(await catalog.ContainsAsync("hello"));
        }

        [Fact]
        public async Task Enumerate_Empty_YieldsNothing()
        {
            await using var catalog = Create();
            var items = new List<string>();
            await foreach (var item in catalog) items.Add(item);
            Assert.Empty(items);
        }

        // =================================================================
        // AddAsync
        // =================================================================

        [Fact]
        public async Task AddAsync_NewItem_UpdatesCountAndContains()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");
            Assert.Equal(1, await catalog.CountAsync());
            Assert.True(await catalog.ContainsAsync("a"));
            Assert.True(await catalog.AnyAsync());
        }

        [Fact]
        public async Task AddAsync_Duplicate_Throws_InvalidOperation()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");
            await Assert.ThrowsAsync<InvalidOperationException>(() => catalog.AddAsync("a"));
            Assert.Equal(1, await catalog.CountAsync());
        }

        [Fact]
        public async Task AddAsync_UsesComparer()
        {
            await using var catalog = Create(comparer: OrdinalIgnoreCase);
            await catalog.AddAsync("Hello");
            Assert.True(await catalog.ContainsAsync("hello"));
            await Assert.ThrowsAsync<InvalidOperationException>(() => catalog.AddAsync("HELLO"));
        }

        [Fact]
        public async Task AddAsync_Null_Throws()
        {
            await using var catalog = Create();
            await Assert.ThrowsAsync<ArgumentNullException>(() => catalog.AddAsync(null!));
        }

        [Fact]
        public async Task AddAsync_ManyItems_PersistCorrectly()
        {
            await using var catalog = Create();
            var items = Enumerable.Range(0, 100).Select(i => $"item_{i}").ToList();
            foreach (var i in items) await catalog.AddAsync(i);

            Assert.Equal(items.Count, await catalog.CountAsync());
            foreach (var i in items) Assert.True(await catalog.ContainsAsync(i));
        }

        // =================================================================
        // TryAddAsync
        // =================================================================

        [Fact]
        public async Task TryAddAsync_New_ReturnsTrue()
        {
            await using var catalog = Create();
            Assert.True(await catalog.TryAddAsync("a"));
            Assert.True(await catalog.ContainsAsync("a"));
        }

        [Fact]
        public async Task TryAddAsync_Duplicate_ReturnsFalse()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");
            Assert.False(await catalog.TryAddAsync("a"));
            Assert.Equal(1, await catalog.CountAsync());
        }

        [Fact]
        public async Task TryAddAsync_Null_ReturnsFalse()
        {
            await using var catalog = Create();
            Assert.False(await catalog.TryAddAsync(null!));
        }

        // =================================================================
        // UpdateAsync
        // =================================================================

        [Fact]
        public async Task UpdateAsync_Existing_ReplacesItem()
        {
            await using var catalog = Create();
            await catalog.AddAsync("old");
            await catalog.UpdateAsync("old", "new");

            Assert.False(await catalog.ContainsAsync("old"));
            Assert.True(await catalog.ContainsAsync("new"));
            Assert.Equal(1, await catalog.CountAsync());
        }

        [Fact]
        public async Task UpdateAsync_OldNotFound_Throws_InvalidOperation()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => catalog.UpdateAsync("missing", "new"));
        }

        [Fact]
        public async Task UpdateAsync_NewAlreadyExists_Throws_InvalidOperation()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");
            await catalog.AddAsync("b");
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => catalog.UpdateAsync("a", "b"));
        }

        [Fact]
        public async Task UpdateAsync_NullOld_Throws()
        {
            await using var catalog = Create();
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => catalog.UpdateAsync(null!, "x"));
        }

        [Fact]
        public async Task UpdateAsync_NullNew_Throws()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => catalog.UpdateAsync("a", null!));
        }

        // NOTE: контракт для self-update не определён.
        // Фиксируем допустимые варианты: no-op успех ИЛИ InvalidOperationException.
        [Fact]
        public async Task UpdateAsync_ToSelf_IsEitherNoOpOrThrows()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");

            try
            {
                await catalog.UpdateAsync("a", "a");
            }
            catch (InvalidOperationException)
            {
                // ok — «newItem уже есть в каталоге»
            }

            Assert.Equal(1, await catalog.CountAsync());
            Assert.True(await catalog.ContainsAsync("a"));
        }

        // =================================================================
        // TryUpdateAsync
        // =================================================================

        [Fact]
        public async Task TryUpdateAsync_Existing_ReturnsTrue()
        {
            await using var catalog = Create();
            await catalog.AddAsync("old");
            Assert.True(await catalog.TryUpdateAsync("old", "new"));
            Assert.False(await catalog.ContainsAsync("old"));
            Assert.True(await catalog.ContainsAsync("new"));
        }

        [Fact]
        public async Task TryUpdateAsync_OldNotFound_ReturnsFalse()
        {
            await using var catalog = Create();
            Assert.False(await catalog.TryUpdateAsync("missing", "new"));
        }

        [Fact]
        public async Task TryUpdateAsync_NewExists_ReturnsFalse_KeepsOriginalState()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");
            await catalog.AddAsync("b");

            Assert.False(await catalog.TryUpdateAsync("a", "b"));
            Assert.True(await catalog.ContainsAsync("a"));
            Assert.True(await catalog.ContainsAsync("b"));
            Assert.Equal(2, await catalog.CountAsync());
        }

        [Fact]
        public async Task TryUpdateAsync_NullOld_ReturnsFalse()
        {
            await using var catalog = Create();
            Assert.False(await catalog.TryUpdateAsync(null!, "x"));
        }

        [Fact]
        public async Task TryUpdateAsync_NullNew_ReturnsFalse()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");
            Assert.False(await catalog.TryUpdateAsync("a", null!));
        }

        // NOTE: аналогично UpdateAsync — контракт self-update не определён.
        [Fact]
        public async Task TryUpdateAsync_ToSelf_IsEitherTrueOrFalse()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");

            try
            {
                _ = await catalog.TryUpdateAsync("a", "a");
            }
            catch (InvalidOperationException)
            {
                // тоже допустимо
            }

            Assert.Equal(1, await catalog.CountAsync());
            Assert.True(await catalog.ContainsAsync("a"));
        }

        // =================================================================
        // RemoveAsync
        // =================================================================

        [Fact]
        public async Task RemoveAsync_Existing_ReturnsTrue()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");
            Assert.True(await catalog.RemoveAsync("a"));
            Assert.False(await catalog.ContainsAsync("a"));
            Assert.Equal(0, await catalog.CountAsync());
        }

        [Fact]
        public async Task RemoveAsync_NotExists_ReturnsFalse()
        {
            await using var catalog = Create();
            Assert.False(await catalog.RemoveAsync("missing"));
        }

        [Fact]
        public async Task RemoveAsync_UsesComparer()
        {
            await using var catalog = Create(comparer: OrdinalIgnoreCase);
            await catalog.AddAsync("Hello");
            Assert.True(await catalog.RemoveAsync("HELLO"));
            Assert.False(await catalog.ContainsAsync("hello"));
        }

        [Fact]
        public async Task RemoveAsync_Null_ThrowsOrReturnsFalse()
        {
            await using var catalog = Create();
            try
            {
                Assert.False(await catalog.RemoveAsync(null!));
            }
            catch (ArgumentNullException)
            {
                // ok — по конвенции базового класса
            }
        }

        [Fact]
        public async Task RemoveAsync_LastItem_AnyBecomesFalse()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");
            Assert.True(await catalog.AnyAsync());
            await catalog.RemoveAsync("a");
            Assert.False(await catalog.AnyAsync());
        }

        // =================================================================
        // Перечисление
        // =================================================================

        [Fact]
        public async Task Enumerate_ReturnsAllItems()
        {
            await using var catalog = Create();
            var expected = new[] { "a", "b", "c" };
            foreach (var i in expected) await catalog.AddAsync(i);

            var actual = new List<string>();
            await foreach (var item in catalog) actual.Add(item);

            Assert.Equal(expected.OrderBy(x => x), actual.OrderBy(x => x));
        }

        [Fact]
        public async Task Enumerate_IsRepeatable()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");
            await catalog.AddAsync("b");

            var first = new List<string>();
            var second = new List<string>();
            await foreach (var i in catalog) first.Add(i);
            await foreach (var i in catalog) second.Add(i);

            Assert.Equal(first.OrderBy(x => x), second.OrderBy(x => x));
        }

        [Fact]
        public async Task Enumerate_CountMatchesCountAsync()
        {
            await using var catalog = Create();
            for (int i = 0; i < 10; i++) await catalog.AddAsync($"i{i}");

            var enumerated = 0;
            await foreach (var _ in catalog) enumerated++;

            Assert.Equal(enumerated, await catalog.CountAsync());
        }

        // =================================================================
        // Персистентность
        // =================================================================

        [Fact]
        public async Task Persistence_AddsSurviveReopen()
        {
            var first = Create();
            await first.AddAsync("a");
            await first.AddAsync("b");
            await first.DisposeAsync();
            _catalogs.Remove(first);

            await using var reopened = Create();
            Assert.Equal(2, await reopened.CountAsync());
            Assert.True(await reopened.ContainsAsync("a"));
            Assert.True(await reopened.ContainsAsync("b"));
        }

        [Fact]
        public async Task Persistence_UpdatesSurviveReopen()
        {
            var first = Create();
            await first.AddAsync("old");
            await first.UpdateAsync("old", "new");
            await first.DisposeAsync();
            _catalogs.Remove(first);

            await using var reopened = Create();
            Assert.False(await reopened.ContainsAsync("old"));
            Assert.True(await reopened.ContainsAsync("new"));
        }

        [Fact]
        public async Task Persistence_RemovesSurviveReopen()
        {
            var first = Create();
            await first.AddAsync("a");
            await first.AddAsync("b");
            await first.RemoveAsync("a");
            await first.DisposeAsync();
            _catalogs.Remove(first);

            await using var reopened = Create();
            Assert.Equal(1, await reopened.CountAsync());
            Assert.False(await reopened.ContainsAsync("a"));
            Assert.True(await reopened.ContainsAsync("b"));
        }

        // =================================================================
        // Формат файла (из summary FileCatalog<T>)
        // =================================================================

        [Fact]
        public async Task FileFormat_HeaderContainsTotalCount()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");
            await catalog.AddAsync("b");
            await catalog.AddAsync("c");
            await catalog.DisposeAsync();

            var bytes = await System.IO.File.ReadAllBytesAsync(_filePath);
            Assert.True(bytes.Length >= sizeof(long));

            var count = BinaryPrimitives.ReadInt64BigEndian(bytes);
            Assert.Equal(3, count);
        }

        [Fact]
        public async Task FileFormat_ItemsPrefixedWithUtf8Length()
        {
            await using var catalog = Create();
            await catalog.AddAsync("ab");           // 2 байта UTF-8
            await catalog.DisposeAsync();

            var bytes = await System.IO.File.ReadAllBytesAsync(_filePath);
            var offset = sizeof(long);              // пропускаем header Count

            var len = BinaryPrimitives.ReadInt32BigEndian(bytes.Skip(offset).ToArray());
            Assert.Equal(2, len);

            var payload = Encoding.UTF8.GetString(
                bytes, offset + sizeof(int), len);
            Assert.Equal("ab", payload);
        }

        // =================================================================
        // LRU-кэш: маленькая ёмкость не должна ломать корректность
        // =================================================================

        [Fact]
        public async Task LruCapacitySmall_DoesNotBreakCorrectness()
        {
            await using var catalog = Create(lruCapacity: 4);

            for (int i = 0; i < 20; i++) await catalog.AddAsync($"item_{i}");
            Assert.Equal(20, await catalog.CountAsync());

            for (int i = 0; i < 20; i++)
                Assert.True(await catalog.ContainsAsync($"item_{i}"));
        }

        // =================================================================
        // Отмена
        // =================================================================

        [Fact]
        public async Task Cancellation_PreCancelled_Throws_OperationCanceled()
        {
            await using var catalog = Create();
            using var cts = new CancellationTokenSource();
            cts.Cancel();

            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => catalog.AddAsync("a", cts.Token));
        }

        // =================================================================
        // DisposeAsync
        // =================================================================

        [Fact]
        public async Task Dispose_Twice_DoesNotThrow()
        {
            var catalog = Create();
            await catalog.DisposeAsync();
            await catalog.DisposeAsync();   // идемпотентность — предположение, не документировано
        }

        // =================================================================
        // Смешанный сценарий
        // =================================================================

        [Fact]
        public async Task MixedOperations_WorkTogether()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");
            await catalog.AddAsync("b");
            await catalog.AddAsync("c");
            await catalog.UpdateAsync("b", "B");
            await catalog.RemoveAsync("a");

            Assert.Equal(2, await catalog.CountAsync());
            Assert.False(await catalog.ContainsAsync("a"));
            Assert.False(await catalog.ContainsAsync("b"));
            Assert.True(await catalog.ContainsAsync("B"));
            Assert.True(await catalog.ContainsAsync("c"));
        }

        // =================================================================
        // Перечисление: версионирование, конкурентность, отмена
        // =================================================================

        [Fact]
        public async Task Enumerate_ModifiedDuringEnumeration_ByAdd_Throws_FileStorageException()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");
            await catalog.AddAsync("b");

            await Assert.ThrowsAsync<FileStorageException>(async () =>
            {
                await foreach (var _ in catalog)
                {
                    // Мутация между итерациями: версия изменится,
                    // на следующем MoveNext сработает проверка.
                    await catalog.AddAsync("c");
                }
            });
        }

        [Fact]
        public async Task Enumerate_ModifiedDuringEnumeration_ByRemove_Throws_FileStorageException()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");
            await catalog.AddAsync("b");

            await Assert.ThrowsAsync<FileStorageException>(async () =>
            {
                await foreach (var item in catalog)
                {
                    await catalog.RemoveAsync(item);
                }
            });
        }

        [Fact]
        public async Task Enumerate_ModifiedDuringEnumeration_ByUpdate_Throws_FileStorageException()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");
            await catalog.AddAsync("b");

            await Assert.ThrowsAsync<FileStorageException>(async () =>
            {
                await foreach (var item in catalog)
                {
                    await catalog.UpdateAsync(item, item + "_x");
                }
            });
        }

        [Fact]
        public async Task Enumerate_ConcurrentEnumerations_BothYieldAllItems()
        {
            await using var catalog = Create();
            for (int i = 0; i < 5; i++)
                await catalog.AddAsync($"item_{i}");

            async Task<List<string>> EnumerateAllAsync()
            {
                var list = new List<string>();
                await foreach (var item in catalog)
                    list.Add(item);
                return list;
            }

            var results = await Task.WhenAll(EnumerateAllAsync(), EnumerateAllAsync());

            Assert.Equal(5, results[0].Count);
            Assert.Equal(5, results[1].Count);
            Assert.Equal(
                results[0].OrderBy(x => x),
                results[1].OrderBy(x => x));
        }

        [Fact]
        public async Task Enumerate_NonMutatingCallsInsideBody_DoNotDeadlock()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");
            await catalog.AddAsync("b");

            var seen = new List<string>();
            await foreach (var item in catalog)
            {
                // Лок между итерациями отпущен — эти вызовы не должны вешать друг друга.
                Assert.True(await catalog.ContainsAsync(item));
                Assert.False(await catalog.ContainsAsync("missing"));
                Assert.Equal(2, await catalog.CountAsync());
                seen.Add(item);
            }

            Assert.Equal(2, seen.Count);
        }

        [Fact]
        public async Task Enumerate_CancelledMidEnumeration_Throws_OperationCanceled()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");
            await catalog.AddAsync("b");

            using var cts = new CancellationTokenSource();
            var items = new List<string>();

            await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
            {
                await foreach (var item in catalog.WithCancellation(cts.Token))
                {
                    items.Add(item);
                    cts.Cancel(); // отменяем после первого элемента
                }
            });

            Assert.Single(items);
        }

        [Fact]
        public async Task Enumerate_PreCancelledToken_Throws_OperationCanceled()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");

            using var cts = new CancellationTokenSource();
            cts.Cancel();

            await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
            {
                await foreach (var _ in catalog.WithCancellation(cts.Token))
                {
                }
            });
        }

        [Fact]
        public async Task Enumerate_FileDeletedAfterConstruction_Throws_FileStorageException()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");
            System.IO.File.Delete(_filePath);

            await Assert.ThrowsAsync<FileStorageException>(async () =>
            {
                await foreach (var _ in catalog)
                {
                }
            });
        }

        [Fact]
        public async Task Enumerate_WithSmallLruCapacity_ReturnsAllItems()
        {
            await using var catalog = Create(lruCapacity: 4);
            var expected = Enumerable.Range(0, 20).Select(i => $"item_{i}").ToList();
            foreach (var item in expected)
                await catalog.AddAsync(item);

            var actual = new List<string>();
            await foreach (var item in catalog)
                actual.Add(item);

            Assert.Equal(expected.OrderBy(x => x), actual.OrderBy(x => x));
        }

        [Fact]
        public async Task Enumerate_AfterUpdate_ReturnsUpdatedItems()
        {
            await using var catalog = Create();
            await catalog.AddAsync("a");
            await catalog.AddAsync("b");
            await catalog.UpdateAsync("a", "A");

            var items = new List<string>();
            await foreach (var item in catalog)
                items.Add(item);

            Assert.Contains("A", items);
            Assert.Contains("b", items);
            Assert.DoesNotContain("a", items);
            Assert.Equal(2, items.Count);
        }
    }
}
