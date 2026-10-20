namespace MusicService.Api
{
    internal static class StorageInitializer
    {
        /// <summary>
        /// Гарантирует, что все каталоги и JSON-файлы хранилища существуют.
        /// При создании пишет предупреждение в лог, чтобы это не было неявным.
        /// </summary>
        public static void EnsureStorageInitialized(WebApplication app)
        {
            var logger = app.Services
                .GetRequiredService<ILoggerFactory>()
                .CreateLogger("MusicService.Storage");
            var config = app.Configuration;

            // JSON-файлы метаданных
            foreach (var key in new[] { "ArtistsFilePath", "SongsFilePath", "RecordsFilePath" })
            {
                var configured = config[$"Storage:{key}"];
                if (string.IsNullOrWhiteSpace(configured))
                    throw new InvalidOperationException($"Storage:{key} is not configured.");

                var fullPath = Path.GetFullPath(configured);
                var directory = Path.GetDirectoryName(fullPath);

                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                    logger.LogWarning(
                        "Storage directory {Directory} did not exist. Created empty.",
                        directory);
                }

                if (!File.Exists(fullPath))
                {
                    File.WriteAllText(fullPath, "[]");
                    logger.LogWarning(
                        "Storage file {Path} did not exist. Created empty.",
                        fullPath);
                }
            }

            // Каталоги для бинарных файлов
            foreach (var key in new[] { "UploadsPath", "MediaPath" })
            {
                var configured = config[$"Storage:{key}"];
                if (string.IsNullOrWhiteSpace(configured))
                    throw new InvalidOperationException($"Storage:{key} is not configured.");

                var fullPath = Path.GetFullPath(configured);
                if (!Directory.Exists(fullPath))
                {
                    Directory.CreateDirectory(fullPath);
                    logger.LogWarning(
                        "Storage directory {Directory} did not exist. Created empty.",
                        fullPath);
                }
            }
        }
    }
}
