namespace MusicService.InMemoryInfrastructure
{
    /// <summary>
    /// Настройки InMemory-аудио-источника.
    /// </summary>
    public class AudioOptions
    {
        /// <summary>
        /// Корневая папка, внутри которой разрешено читать аудиофайлы.
        /// </summary>
        public string AudioRootPath { get; set; } = Path.Combine(Path.GetTempPath(), "audio");

        /// <summary>
        /// MIME-тип по умолчанию, если расширение файла не распознано.
        /// </summary>
        public string DefaultContentType { get; set; } = "application/octet-stream";
    }
}
