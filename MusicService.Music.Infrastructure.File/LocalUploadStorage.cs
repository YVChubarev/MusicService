using MusicService.SharedKernel.Repos;

namespace MusicService.Music.Infrastructure.File
{
    /// <summary>
    /// Хранение временных загруженных файлов.
    /// </summary>
    /// <param name="rootPath">Папка для хранения файлов.</param>
    public sealed class LocalUploadStorage(string rootPath) : IUploadStorage
    {
        private readonly string _root = rootPath;

        /// <inheritdoc/>
        public async Task<Guid> SaveAsync(Stream content, string fileName, CancellationToken cancellationToken = default)
        {
            var id = Guid.NewGuid();
            Directory.CreateDirectory(_root);
            var ext = Path.GetExtension(fileName);
            var path = Path.Combine(_root, id.ToString("N") + ext);

            await using var target = System.IO.File.Create(path);
            await content.CopyToAsync(target, cancellationToken);
            return id;
        }

        /// <inheritdoc/>
        public Task<string?> GetPathAsync(Guid id, CancellationToken cancellationToken = default)
        {
            // Нет папки - нет и файла
            if (!Directory.Exists(_root))
                return Task.FromResult<string?>(null);

            // Файл с названием формата 'id.*'
            var path = Directory
                .EnumerateFiles(_root, id.ToString("N") + ".*")
                .FirstOrDefault();

            return Task.FromResult(path);
        }

        /// <inheritdoc/>
        public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            if (!Directory.Exists(_root))
                return Task.CompletedTask;

            foreach (var path in Directory.EnumerateFiles(_root, id.ToString("N") + ".*"))
            {
                try { System.IO.File.Delete(path); }
                catch (IOException) { /* файл занят — оставим до cleanup-джобы */ }
            }
            return Task.CompletedTask;
        }
    }
}
