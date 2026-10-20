namespace MusicService.Music.Domain
{
    /// <summary>
    /// Качества видеозаписей
    /// </summary>
    public enum VideoQuality : byte
    {

        /// <summary>
        /// Ultra Low Definition (144p) - сверхнизкое качество для критически слабого сигнала и фонового прослушивания.
        /// </summary>
        ULD = 0,

        /// <summary>
        /// Low Definition (240p) - низкое качество для просмотра видео без мелких деталей на маленьком экране.
        /// </summary>
        LD = 10,

        /// <summary>
        /// Medium Definition (360p) — основной компромиссный стандарт для смартфонов при ограниченном трафике; хорошо читается крупный текст и различимы лица.
        /// </summary>
        MD = 20,

        /// <summary>
        /// Standard Definition (480p / 576p) — используется для слабого интернета и архивов.
        /// </summary>
        SD = 30,

        /// <summary>
        /// High Definition (720p) — базовый уровень высокой четкости.
        /// </summary>
        HD = 40,

        /// <summary>
        /// Full HD (1080p) — текущий массовый стандарт для веба, соцсетей и стриминга.
        /// </summary>
        FHD = 50,

        /// <summary>
        /// 2K / Quad HD (1440p) — для мониторов и роликов с повышенной детализацией.
        /// </summary>
        QHD = 60,

        /// <summary>
        /// 4K / Ultra HD (2160p) — cтандарт для больших экранов и премиального контента.
        /// </summary>
        UHD = 70,

        /// <summary>
        /// 8K / Full Ultra HD (4320p) — нишевый формат сверхвысокой четкости.
        /// </summary>
        FUHD = 80,
    }
}
