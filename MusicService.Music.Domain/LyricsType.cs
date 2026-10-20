namespace MusicService.Music.Domain
{
    /// <summary>
    /// Тип источника текста песни — определяет, как клиент должен его интерпретировать.
    /// </summary>
    public enum LyricsType
    {
        /// <summary>
        /// Простой текст без таймингов.
        /// </summary>
        PlainText = 0,

        /// <summary>
        /// Текст с построчными таймингами (LRC-подобный формат).
        /// </summary>
        LineSynced = 1,

        /// <summary>
        /// Текст с таймингами по каждому слову (караоке).
        /// </summary>
        WordSynced = 2
    }
}
