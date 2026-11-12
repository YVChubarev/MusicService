namespace MusicService.Api.Options
{
    /// <summary>
    /// Свойства хранилища аудиофайлов.
    /// </summary>
    public class AudioStorageOptions
    {
        /// <summary>
        /// Хранилище.
        /// </summary>
        public string BasePath { get; init; } = string.Empty;
    }
}
