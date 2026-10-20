using MusicService.Music.Domain;
using MusicService.SharedKernel;
using MusicService.SharedKernel.Repos;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace MusicService.Music.Infrastructure.File.Tests
{
    public class JsonMusicRepositoryTests : IAsyncLifetime
    {
        private class TestEntity : IHasGuid
        {
            public Guid Id { get; set; } = Guid.NewGuid();
            public string Name { get; set; } = string.Empty;
            public int Value { get; set; }

            public override string ToString() => $"{Name}: {Value} ({Id:N})";
        }

        private readonly string _filePath;
        private readonly List<JsonMusicRepository<TestEntity>> _repositories = [];

        public JsonMusicRepositoryTests()
        {
            _filePath = Path.Combine(
                Path.GetTempPath(),
                $"JsonMusicRepositoryTests_{Guid.NewGuid():N}.bin");
        }

        public Task InitializeAsync()
        {
            // Пустой файл — FileCatalog трактует его как count = 0.
            System.IO.File.WriteAllBytes(_filePath, []);
            return Task.CompletedTask;
        }

        public async Task DisposeAsync()
        {
            foreach (var r in _repositories)
            {
                try { await r.DisposeAsync(); } catch { /* ignore */ }
            }
            try { System.IO.File.Delete(_filePath); } catch { /* ignore */ }
        }

        private JsonMusicRepository<TestEntity> Create()
        {
            var repo = new JsonMusicRepository<TestEntity>(
                _filePath,
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    PropertyNameCaseInsensitive = true,
                });
            _repositories.Add(repo);
            return repo;
        }

        private static TestEntity NewEntity(string name = "Test", int value = 0, Guid? id = null) => new()
        {
            Id = id ?? Guid.NewGuid(),
            Name = name,
            Value = value,
        };

        // =================================================================
        // Конструктор
        // =================================================================

        [Fact]
        public void Ctor_NullOptions_Throws_ArgumentNullException()
            => Assert.Throws<ArgumentNullException>(() =>
                new JsonMusicRepository<TestEntity>(_filePath, null!));

        [Fact]
        public void Ctor_NullFilePath_Throws_ArgumentNullException()
            => Assert.Throws<ArgumentNullException>(() =>
                new JsonMusicRepository<TestEntity>(null!, new JsonSerializerOptions()));

        [Fact]
        public void Ctor_EmptyFilePath_Throws_ArgumentException()
            => Assert.Throws<ArgumentException>(() =>
                new JsonMusicRepository<TestEntity>(string.Empty, new JsonSerializerOptions()));

        [Fact]
        public void Ctor_NonExistingFile_Throws_FileNotFoundException()
        {
            var missing = Path.Combine(Path.GetTempPath(), $"missing_{Guid.NewGuid():N}.bin");
            Assert.Throws<FileNotFoundException>(() =>
                new JsonMusicRepository<TestEntity>(missing, new JsonSerializerOptions()));
        }

        // =================================================================
        // Comparer — по Id, не по значению
        // =================================================================

        [Fact]
        public void Comparer_ComparesById_NotByContent()
        {
            var repo = Create();
            var id = Guid.NewGuid();
            var a = NewEntity("A", 1, id);
            var b = NewEntity("Completely different", 999, id);

            Assert.True(repo.Comparer.Equals(a, b));
            Assert.Equal(repo.Comparer.GetHashCode(a), repo.Comparer.GetHashCode(b));
        }

        [Fact]
        public void Comparer_DifferentIds_NotEqual_EvenWithSameContent()
        {
            var repo = Create();
            var a = NewEntity("Same", 42);
            var b = NewEntity("Same", 42); // другой Id

            Assert.False(repo.Comparer.Equals(a, b));
        }

        // =================================================================
        // Пустое хранилище
        // =================================================================

        [Fact]
        public async Task Count_Empty_Returns0()
        {
            await using var repo = Create();
            Assert.Equal(0, await repo.CountAsync(default));
        }

        [Fact]
        public async Task Any_Empty_ReturnsFalse()
        {
            await using var repo = Create();
            Assert.False(await repo.AnyAsync(default));
        }

        [Fact]
        public async Task Enumerate_Empty_YieldsNothing()
        {
            await using var repo = Create();
            var items = new List<TestEntity>();
            await foreach (var e in repo) items.Add(e);
            Assert.Empty(items);
        }

        // =================================================================
        // AddAsync
        // =================================================================

        [Fact]
        public async Task AddAsync_New_AddsToRepo()
        {
            await using var repo = Create();
            var entity = NewEntity("First", 1);
            await repo.AddAsync(entity, default);

            Assert.Equal(1, await repo.CountAsync(default));
            Assert.True(await repo.ContainsAsync(entity.Id, default));
            Assert.True(await repo.ContainsAsync(entity, default));
        }

        [Fact]
        public async Task AddAsync_DuplicateId_Throws_InvalidOperation()
        {
            await using var repo = Create();
            var id = Guid.NewGuid();
            await repo.AddAsync(NewEntity("A", 1, id), default);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => repo.AddAsync(NewEntity("B", 2, id), default));

            Assert.Equal(1, await repo.CountAsync(default));
        }

        [Fact]
        public async Task AddAsync_Null_Throws_ArgumentNullException()
        {
            await using var repo = Create();
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => repo.AddAsync(null!, default));
        }

        [Fact]
        public async Task AddAsync_Many_PersistsAll()
        {
            await using var repo = Create();
            var entities = Enumerable.Range(0, 20)
                .Select(i => NewEntity($"Entity {i}", i))
                .ToList();
            foreach (var e in entities)
                await repo.AddAsync(e, default);

            Assert.Equal(20, await repo.CountAsync(default));
            foreach (var e in entities)
                Assert.True(await repo.ContainsAsync(e.Id, default));
        }

        // =================================================================
        // TryAddAsync
        // =================================================================

        [Fact]
        public async Task TryAddAsync_New_ReturnsTrue()
        {
            await using var repo = Create();
            var entity = NewEntity();
            Assert.True(await repo.TryAddAsync(entity, default));
            Assert.True(await repo.ContainsAsync(entity.Id, default));
        }

        [Fact]
        public async Task TryAddAsync_DuplicateId_ReturnsFalse()
        {
            await using var repo = Create();
            var id = Guid.NewGuid();
            await repo.AddAsync(NewEntity("A", 1, id), default);

            Assert.False(await repo.TryAddAsync(NewEntity("B", 2, id), default));
            Assert.Equal(1, await repo.CountAsync(default));
        }

        [Fact]
        public async Task TryAddAsync_Null_ReturnsFalse()
        {
            await using var repo = Create();
            Assert.False(await repo.TryAddAsync(null!, default));
        }

        // =================================================================
        // ContainsAsync
        // =================================================================

        [Fact]
        public async Task ContainsById_Exists_True()
        {
            await using var repo = Create();
            var entity = NewEntity();
            await repo.AddAsync(entity, default);

            Assert.True(await repo.ContainsAsync(entity.Id, default));
        }

        [Fact]
        public async Task ContainsById_Missing_False()
        {
            await using var repo = Create();
            Assert.False(await repo.ContainsAsync(Guid.NewGuid(), default));
        }

        [Fact]
        public async Task ContainsByValue_Exists_True()
        {
            await using var repo = Create();
            var entity = NewEntity();
            await repo.AddAsync(entity, default);

            Assert.True(await repo.ContainsAsync(entity, default));
        }

        [Fact]
        public async Task ContainsByValue_DifferentIdSameContent_False()
        {
            await using var repo = Create();
            await repo.AddAsync(NewEntity("Same", 42), default);

            var impostor = NewEntity("Same", 42); // другой Id
            Assert.False(await repo.ContainsAsync(impostor, default));
        }

        [Fact]
        public async Task ContainsByValue_Null_ReturnsFalse()
        {
            await using var repo = Create();
            Assert.False(await repo.ContainsAsync((TestEntity)null!, default));
        }

        // =================================================================
        // GetValue / TryGetValue
        // =================================================================

        [Fact]
        public async Task GetValue_Exists_ReturnsEqualItem()
        {
            await using var repo = Create();
            var entity = NewEntity("Target", 7);
            await repo.AddAsync(entity, default);

            var loaded = await repo.GetValueAsync(entity.Id, default);
            Assert.Equal(entity.Id, loaded.Id);
            Assert.Equal("Target", loaded.Name);
            Assert.Equal(7, loaded.Value);
        }

        [Fact]
        public async Task GetValue_Missing_Throws_KeyNotFoundException()
        {
            await using var repo = Create();
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => repo.GetValueAsync(Guid.NewGuid(), default));
        }

        [Fact]
        public async Task TryGetValue_Exists_ReturnsItem()
        {
            await using var repo = Create();
            var entity = NewEntity();
            await repo.AddAsync(entity, default);

            var loaded = await repo.TryGetValueAsync(entity.Id, default);
            Assert.NotNull(loaded);
            Assert.Equal(entity.Id, loaded!.Id);
        }

        [Fact]
        public async Task TryGetValue_Missing_ReturnsNull()
        {
            await using var repo = Create();
            Assert.Null(await repo.TryGetValueAsync(Guid.NewGuid(), default));
        }

        // =================================================================
        // GetIds / GetValues
        // =================================================================

        [Fact]
        public async Task GetIds_ReturnsAllIds()
        {
            await using var repo = Create();
            var entities = Enumerable.Range(0, 5)
                .Select(i => NewEntity($"A{i}", i))
                .ToList();
            foreach (var e in entities)
                await repo.AddAsync(e, default);

            var ids = new List<Guid>();
            await foreach (var id in repo.GetIdsAsync(default))
                ids.Add(id);

            Assert.Equal(5, ids.Count);
            Assert.Equal(
                entities.Select(e => e.Id).OrderBy(x => x),
                ids.OrderBy(x => x));
        }

        [Fact]
        public async Task GetValues_Subset_ReturnsOnlyRequested()
        {
            await using var repo = Create();
            var e1 = NewEntity("A1", 1);
            var e2 = NewEntity("A2", 2);
            var e3 = NewEntity("A3", 3);
            await repo.AddAsync(e1, default);
            await repo.AddAsync(e2, default);
            await repo.AddAsync(e3, default);

            var found = new List<TestEntity>();
            await foreach (var e in repo.GetValuesAsync([e1.Id, e3.Id], default))
                found.Add(e);

            Assert.Equal(2, found.Count);
            Assert.Contains(found, e => e.Id == e1.Id);
            Assert.Contains(found, e => e.Id == e3.Id);
            Assert.DoesNotContain(found, e => e.Id == e2.Id);
        }

        [Fact]
        public async Task GetValues_EmptyKeys_ReturnsEmpty()
        {
            await using var repo = Create();
            await repo.AddAsync(NewEntity(), default);

            var found = new List<TestEntity>();
            await foreach (var e in repo.GetValuesAsync([], default))
                found.Add(e);

            Assert.Empty(found);
        }

        [Fact]
        public async Task GetValues_MissingKeys_AreSkipped()
        {
            await using var repo = Create();
            var e1 = NewEntity("A1", 1);
            await repo.AddAsync(e1, default);

            var found = new List<TestEntity>();
            await foreach (var e in repo.GetValuesAsync([e1.Id, Guid.NewGuid()], default))
                found.Add(e);

            Assert.Single(found);
            Assert.Equal(e1.Id, found[0].Id);
        }

        [Fact]
        public async Task GetValues_DuplicateKeys_ReturnsItemOnce()
        {
            await using var repo = Create();
            var entity = NewEntity();
            await repo.AddAsync(entity, default);

            var found = new List<TestEntity>();
            await foreach (var e in repo.GetValuesAsync([entity.Id, entity.Id], default))
                found.Add(e);

            Assert.Single(found);
        }

        [Fact]
        public async Task GetValues_NullKeys_Throws_ArgumentNullException()
        {
            await using var repo = Create();
            await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            {
                await foreach (var _ in repo.GetValuesAsync(null!, default)) { }
            });
        }

        // =================================================================
        // UpdateAsync
        // =================================================================

        [Fact]
        public async Task UpdateAsync_Existing_ReplacesContentById()
        {
            await using var repo = Create();
            var id = Guid.NewGuid();
            await repo.AddAsync(NewEntity("Old", 1, id), default);

            await repo.UpdateAsync(NewEntity("New", 2, id), default);

            var loaded = await repo.GetValueAsync(id, default);
            Assert.Equal("New", loaded.Name);
            Assert.Equal(2, loaded.Value);
            Assert.Equal(1, await repo.CountAsync(default));
        }

        [Fact]
        public async Task UpdateAsync_PreservesId_AndOnlyOneItemRemains()
        {
            await using var repo = Create();
            var id = Guid.NewGuid();
            await repo.AddAsync(NewEntity("Old", 1, id), default);
            await repo.AddAsync(NewEntity("Other", 2, Guid.NewGuid()), default);

            await repo.UpdateAsync(NewEntity("New", 3, id), default);

            Assert.Equal(2, await repo.CountAsync(default));
            Assert.True(await repo.ContainsAsync(id, default));
            var loaded = await repo.GetValueAsync(id, default);
            Assert.Equal("New", loaded.Name);
            Assert.Equal(3, loaded.Value);
        }

        [Fact]
        public async Task UpdateAsync_MissingId_Throws_KeyNotFoundException()
        {
            await using var repo = Create();
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => repo.UpdateAsync(NewEntity("X", 0), default));
        }

        [Fact]
        public async Task UpdateAsync_Null_Throws_ArgumentNullException()
        {
            await using var repo = Create();
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => repo.UpdateAsync(null!, default));
        }

        // =================================================================
        // RemoveAsync
        // =================================================================

        [Fact]
        public async Task RemoveAsync_Exists_ReturnsTrue()
        {
            await using var repo = Create();
            var entity = NewEntity();
            await repo.AddAsync(entity, default);

            Assert.True(await repo.RemoveAsync(entity.Id, default));
            Assert.False(await repo.ContainsAsync(entity.Id, default));
            Assert.Equal(0, await repo.CountAsync(default));
        }

        [Fact]
        public async Task RemoveAsync_Missing_ReturnsFalse()
        {
            await using var repo = Create();
            Assert.False(await repo.RemoveAsync(Guid.NewGuid(), default));
        }

        [Fact]
        public async Task RemoveAsync_DoesNotAffectOtherItems()
        {
            await using var repo = Create();
            var e1 = NewEntity("A1", 1);
            var e2 = NewEntity("A2", 2);
            await repo.AddAsync(e1, default);
            await repo.AddAsync(e2, default);

            await repo.RemoveAsync(e1.Id, default);

            Assert.Equal(1, await repo.CountAsync(default));
            Assert.True(await repo.ContainsAsync(e2.Id, default));
        }

        // =================================================================
        // Персистентность
        // =================================================================

        [Fact]
        public async Task Persistence_AddsSurviveReopen()
        {
            var first = Create();
            var entity = NewEntity("Survivor", 42);
            await first.AddAsync(entity, default);
            await first.DisposeAsync();
            _repositories.Remove(first);

            var reopened = Create();
            Assert.Equal(1, await reopened.CountAsync(default));
            var loaded = await reopened.GetValueAsync(entity.Id, default);
            Assert.Equal("Survivor", loaded.Name);
            Assert.Equal(42, loaded.Value);
        }

        [Fact]
        public async Task Persistence_UpdatesSurviveReopen()
        {
            var first = Create();
            var id = Guid.NewGuid();
            await first.AddAsync(NewEntity("Old", 1, id), default);
            await first.UpdateAsync(NewEntity("New", 2, id), default);
            await first.DisposeAsync();
            _repositories.Remove(first);

            var reopened = Create();
            var loaded = await reopened.GetValueAsync(id, default);
            Assert.Equal("New", loaded.Name);
            Assert.Equal(2, loaded.Value);
        }

        [Fact]
        public async Task Persistence_RemovesSurviveReopen()
        {
            var first = Create();
            var entity = NewEntity();
            await first.AddAsync(entity, default);
            await first.RemoveAsync(entity.Id, default);
            await first.DisposeAsync();
            _repositories.Remove(first);

            var reopened = Create();
            Assert.Equal(0, await reopened.CountAsync(default));
            Assert.False(await reopened.ContainsAsync(entity.Id, default));
        }

        // =================================================================
        // DisposeAsync
        // =================================================================

        [Fact]
        public async Task Dispose_Twice_DoesNotThrow()
        {
            var repo = Create();
            await repo.DisposeAsync();
            await repo.DisposeAsync();
        }

        // =================================================================
        // Конкурентность
        // =================================================================

        [Fact]
        public async Task ConcurrentAdds_DifferentIds_AllSucceed()
        {
            await using var repo = Create();
            var entities = Enumerable.Range(0, 20)
                .Select(i => NewEntity($"A{i}", i))
                .ToList();

            await Task.WhenAll(entities.Select(e => repo.AddAsync(e, default)));

            Assert.Equal(20, await repo.CountAsync(default));
        }

        [Fact]
        public async Task ConcurrentAdds_SameId_OnlyOneSucceeds()
        {
            await using var repo = Create();
            var id = Guid.NewGuid();
            var entities = Enumerable.Range(0, 10)
                .Select(i => NewEntity($"A{i}", i, id))
                .ToList();

            var successes = 0;
            var failures = 0;

            await Task.WhenAll(entities.Select(async e =>
            {
                try
                {
                    await repo.AddAsync(e, default);
                    Interlocked.Increment(ref successes);
                }
                catch (InvalidOperationException)
                {
                    Interlocked.Increment(ref failures);
                }
            }));

            Assert.Equal(1, successes);
            Assert.Equal(9, failures);
            Assert.Equal(1, await repo.CountAsync(default));
        }

        [Fact]
        public async Task ConcurrentAddAndRemove_DifferentItems_AllConsistent()
        {
            await using var repo = Create();

            var added = Enumerable.Range(0, 5)
                .Select(i => NewEntity($"A{i}", i)).ToList();
            var removed = Enumerable.Range(0, 5)
                .Select(i => NewEntity($"B{i}", i)).ToList();
            foreach (var r in removed)
                await repo.AddAsync(r, default);

            var addTasks = added.Select(a => repo.AddAsync(a, default));
            var removeTasks = removed.Select(r => repo.RemoveAsync(r.Id, default));

            await Task.WhenAll(addTasks.Concat(removeTasks));

            Assert.Equal(5, await repo.CountAsync(default));
            foreach (var a in added)
                Assert.True(await repo.ContainsAsync(a.Id, default));
            foreach (var r in removed)
                Assert.False(await repo.ContainsAsync(r.Id, default));
        }

        // =================================================================
        // Round-trip полей
        // =================================================================

        [Fact]
        public async Task RoundTrip_PreservesAllFields()
        {
            await using var repo = Create();
            var entity = NewEntity("Hello World", 123456);
            await repo.AddAsync(entity, default);

            var loaded = await repo.GetValueAsync(entity.Id, default);
            Assert.Equal(entity.Id, loaded.Id);
            Assert.Equal("Hello World", loaded.Name);
            Assert.Equal(123456, loaded.Value);
        }

        [Fact]
        public async Task RoundTrip_EmptyString_AndZeroValue_Preserved()
        {
            await using var repo = Create();
            var entity = new TestEntity { Name = "", Value = 0 };
            await repo.AddAsync(entity, default);

            var loaded = await repo.GetValueAsync(entity.Id, default);
            Assert.Equal("", loaded.Name);
            Assert.Equal(0, loaded.Value);
        }

        [Fact]
        public async Task RoundTrip_NegativeValue_Preserved()
        {
            await using var repo = Create();
            var entity = NewEntity("Negative", -42);
            await repo.AddAsync(entity, default);

            var loaded = await repo.GetValueAsync(entity.Id, default);
            Assert.Equal(-42, loaded.Value);
        }
    }
}
