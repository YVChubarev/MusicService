namespace MusicService.SharedKernel
{
    /// <summary>
    /// Интерфейс владельца уникального идентификатора.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Рекомендуется реализовывать сопоставление (<see cref="IEquatable{T}"/>) по <see cref="Id"/>.
    /// </para>
    /// </remarks>
    public interface IHasGuid
    {
        /// <summary>
        /// Уникальный идентификатор.
        /// </summary>
        Guid Id { get; }
    }
}
