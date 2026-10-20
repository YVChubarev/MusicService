namespace MusicService.Application.Dto
{
    /// <summary>
    /// Видеодорожка записи: параметры качества без ссылки на файл.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Поток запрашивается по шаблону <c>GET /api/records/{recordId}/video/{quality}</c>,
    /// где <paramref name="Quality"/> — ключ дорожки.
    /// </para>
    /// <para>
    /// Формат согласован с <c>videoRenditionList</c> (Video.js): клиент мапит
    /// <see cref="Quality"/> → <c>id</c>, <see cref="Label"/> → <c>label</c>,
    /// <see cref="Width"/>/<see cref="Height"/> → <c>width</c>/<c>height</c>,
    /// <see cref="BitrateKbps"/> → <c>bitrate</c>, <see cref="FrameRate"/> → <c>frameRate</c>
    /// без дополнительной обработки.
    /// </para>
    /// </remarks>
    /// <param name="Quality">
    /// Код качества в нижнем регистре: <c>"uld"</c>, <c>"ld"</c>, <c>"md"</c>, <c>"sd"</c>,
    /// <c>"hd"</c>, <c>"fhd"</c>, <c>"qhd"</c>, <c>"uhd"</c>, <c>"fuhd"</c>.
    /// Уникален в пределах одной записи — используется как идентификатор дорожки.
    /// </param>
    /// <param name="Label">
    /// Отображаемое название: <c>"144p"</c>, <c>"240p"</c>, <c>"360p"</c>, <c>"480p"</c>,
    /// <c>"720p"</c>, <c>"1080p"</c>, <c>"1440p"</c>, <c>"2160p"</c>, <c>"4320p"</c>.
    /// </param>
    /// <param name="Codec">
    /// Кодек в нижнем регистре: <c>"h264"</c>, <c>"h265"</c>, <c>"vp9"</c>, <c>"av1"</c>.
    /// </param>
    /// <param name="BitrateKbps">Битрейт в кбит/с.</param>
    /// <param name="Width">Фактическая ширина кадра в пикселях.</param>
    /// <param name="Height">Фактическая высота кадра в пикселях.</param>
    /// <param name="FrameRate">Частота кадров (fps).</param>
    public sealed record VideoTrackDto(
        string Quality,
        string Label,
        string Codec,
        int BitrateKbps,
        int Width,
        int Height,
        double FrameRate);
}
