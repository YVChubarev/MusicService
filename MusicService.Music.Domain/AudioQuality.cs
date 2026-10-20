namespace MusicService.Music.Domain
{
    /// <summary>
    /// Качества аудиозаписей.
    /// </summary>
    public enum AudioQuality : byte
    {

        /// <summary>
        /// Минимальное качество аудио.
        /// </summary>
        Low = 0,

        /// <summary>
        /// Среднее качество аудио.
        /// </summary>
        Medium = 10,

        /// <summary>
        /// Высокое качество аудио.
        /// </summary>
        High = 20,

        /// <summary>
        /// Максимальное качество аудио.
        /// </summary>
        Lossless = 30,
    }
}
