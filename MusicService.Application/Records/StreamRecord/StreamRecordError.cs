namespace MusicService.Application.Records.StreamRecord
{
    /// <summary>
    /// Причины, по которым потоковое воспроизведение невозможно.
    /// </summary>
    public enum StreamRecordError
    {
        /// <summary>
        /// Запись с указанным идентификатором не найдена.
        /// </summary>
        RecordNotFound = 1,

        /// <summary>
        /// Запись не содержит аудиодорожек.
        /// </summary>
        NoAudioTracks = 2,

        /// <summary>
        /// Запрошенный диапазон байтов не может быть удовлетворён.
        /// </summary>
        RangeNotSatisfiable = 3,

        /// <summary>
        /// Дорожка есть в метаданных записи, но хранилище не вернуло байты
        /// (рассинхронизация <c>Record.Audio</c> и <see cref="Abstractions.IAudioSource"/>).
        /// </summary>
        AudioUnavailable = 4,
    }
}
