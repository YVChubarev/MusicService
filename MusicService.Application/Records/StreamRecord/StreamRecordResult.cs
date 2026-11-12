namespace MusicService.Application.Records.StreamRecord
{
    /// <summary>
    /// Результат потокового воспроизведения записи.
    /// </summary>
    /// <remarks>
    /// Владелец результата отвечает за освобождение <see cref="Content"/>.
    /// </remarks>
    /// <param name="Content">Поток с байтами аудио в запрошенном диапазоне.</param>
    /// <param name="ContentType">MIME-тип.</param>
    /// <param name="TotalLength">Полная длина ресурса в байтах.</param>
    /// <param name="RangeStart">Фактическое начало диапазона (включительно).</param>
    /// <param name="RangeEnd">Фактический конец диапазона (включительно).</param>
    public sealed record StreamRecordResult(
        Stream Content,
        string ContentType,
        long TotalLength,
        long RangeStart,
        long RangeEnd)
    {
        /// <summary>
        /// Длина возвращаемого диапазона в байтах.
        /// </summary>
        public long ContentLength => RangeEnd - RangeStart + 1;

        /// <summary>
        /// Является ли ответ частичным (<c>206 Partial Content</c>).
        /// </summary>
        public bool IsPartialContent => RangeStart > 0 || RangeEnd < TotalLength - 1;
    }
}
