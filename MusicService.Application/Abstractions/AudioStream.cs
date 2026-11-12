namespace MusicService.Application.Abstractions
{
    /// <summary>
    /// Открытый аудиопоток и его метаданные.
    /// </summary>
    /// <remarks>
    /// Владелец этого объекта отвечает за освобождение <see cref="Content"/>.
    /// </remarks>
    /// <param name="Content">Поток с байтами аудио. Позиция — в начале.</param>
    /// <param name="ContentType">MIME-тип (например, <c>audio/mpeg</c>).</param>
    /// <param name="Length">Полная длина в байтах, если известна; иначе <c>null</c>.</param>
    /// <param name="SupportsRangeRequests">Поддерживает ли источник произвольный доступ по диапазону.</param>
    public sealed record AudioStream(
        Stream Content,
        string ContentType,
        long? Length,
        bool SupportsRangeRequests);
}
