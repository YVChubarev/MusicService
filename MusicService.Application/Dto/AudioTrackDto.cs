namespace MusicService.Application.Dto
{
    /// <summary>
    /// Аудиодорожка записи: параметры качества без ссылки на файл.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Поток запрашивается по шаблону <c>GET /api/records/{recordId}/audio/{quality}</c>,
    /// где <paramref name="Quality"/> — ключ дорожки.
    /// </para>
    /// <para>
    /// Поле <paramref name="Label"/> — готовый для показа человеку текст.
    /// Клиент не обязан его использовать (может отрисовать сам из
    /// <paramref name="Quality"/> или <paramref name="BitrateKbps"/>),
    /// но «из коробки» он даёт единое отображение во всех клиентах.
    /// </para>
    /// </remarks>
    /// <param name="Quality">
    /// Код качества в нижнем регистре: <c>"low"</c>, <c>"medium"</c>, <c>"high"</c>, <c>"lossless"</c>.
    /// Уникален в пределах одной записи — используется как идентификатор дорожки.
    /// </param>
    /// <param name="Label">
    /// Отображаемое название: <c>"Low"</c>, <c>"Medium"</c>, <c>"High"</c>, <c>"Lossless"</c>.
    /// </param>
    /// <param name="Codec">
    /// Кодек в нижнем регистре: <c>"mp3"</c>, <c>"aac"</c>, <c>"flac"</c>, <c>"opus"</c>, <c>"vorbis"</c>.
    /// </param>
    /// <param name="BitrateKbps">Битрейт в кбит/с.</param>
    public sealed record AudioTrackDto(
        string Quality,
        string Label,
        string Codec,
        int BitrateKbps);
}
