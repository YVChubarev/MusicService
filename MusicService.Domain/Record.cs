namespace MusicService.Domain
{
    /// <summary>
    /// Запись (конкретное исполнение песни).
    /// </summary>
    public sealed class Record : IEquatable<Record>
    {
        private IReadOnlyCollection<Artist>? featArtistsCache = null;

        /// <summary>
        /// Уникальный идентификатор.
        /// <br/>
        /// Не может быть <see cref="Guid.Empty"/>.
        /// </summary>
        /// <exception cref="ArgumentException">Если <paramref name="value"/> пуст.</exception>
        public Guid Id
        {
            get;
            init
            {
                if (value == Guid.Empty)
                    throw new ArgumentException("Id cannot be empty.", nameof(Id));
                field = value;
            }
        } = Guid.NewGuid();

        /// <summary>
        /// Аудиодорожки записи. Отсортированы по качеству. Без <c>null</c>.
        /// <br/>
        /// Не может содержать несколько записей с одинаковым <see cref="Track.Quality"/>.
        /// <br/>
        /// Должен содержать хотя бы одну валидную запись.
        /// </summary>
        /// <exception cref="ArgumentException">
        /// Если <paramref name="value"/> пуст,
        /// содержит несколько элементов с одинаковым <see cref="Track.Quality"/>.
        /// </exception>
        /// <exception cref="ArgumentNullException"/>
        public required IReadOnlyCollection<Track> Audio
        {
            get;
            init
            {
                ArgumentNullException.ThrowIfNull(value);
                value = [.. value.Where(static t => t is not null)];
                if (value.Count == 0)
                    throw new ArgumentException("Record must have at least one audio track.", nameof(Audio));
                if (value.Where(static t => t is not null).GroupBy(static t => t.Quality).Any(static i => i.Count() > 1))
                    throw new ArgumentException("Record audio track cannot include multiple identical qualities.", nameof(Audio));
                field = [.. value.OrderBy(static t => t.Quality)];
            }
        }

        /// <summary>
        /// Видеодорожки записи (клип). Отсортированы по качеству. Без <c>null</c>.
        /// <br/>
        /// Не может содержать несколько записей с одинаковым <see cref="Track.Quality"/>.
        /// </summary>
        /// <exception cref="ArgumentException">
        /// Если <paramref name="value"/> содержит несколько значений с одинаковым <see cref="Track.Quality"/>.
        /// </exception>
        public IReadOnlyCollection<Track> Video
        {
            get;
            init
            {
                value = [.. (value ?? []).Where(static t => t is not null)];
                if (value.GroupBy(static t => t.Quality).Any(static i => i.Count() > 1))
                    throw new ArgumentException("Record video track cannot include multiple identical qualities.", nameof(Video));
                field = [.. value.OrderBy(static t => t.Quality)];
            }
        } = [];

        /// <summary>
        /// Тип записи.
        /// </summary>
        public RecordType? Type { get; init; } = null;

        /// <summary>
        /// Подзаголовок (например, "Remix 2020" или "Live at Wembley").
        /// </summary>
        public string? Subtitle
        {
            get;
            init
            {
                field = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            }
        } = null;

        /// <summary>
        /// Язык исполнения.
        /// </summary>
        public LanguageCode? Language { get; init; } = null;

        /// <summary>
        /// Дата релиза записи.
        /// </summary>
        public PartialDate ReleaseDate { get; init; } = PartialDate.Unknown;

        /// <summary>
        /// Жанры записи. Без дублей и <c>null</c>.
        /// </summary>
        public IReadOnlyCollection<Genre> Genres
        {
            get;
            init
            {
                field = [.. value?.Where(static g => g is not null).Distinct() ?? []];
            }
        } = [];

        /// <summary>
        /// Текст песни (если есть).
        /// </summary>
        public Lyrics? Lyrics { get; init; } = null;

        /// <summary>
        /// Основные исполнители. Без дублей и <c>null</c>.
        /// </summary>
        public IReadOnlyCollection<Artist> MainArtists
        {
            get;
            init
            {
                field = [.. value?.Where(static a => a is not null).Distinct() ?? []];
            }
        } = [];

        /// <summary>
        /// Соисполнители (featuring). Без дублей, <c>null</c>, повторений с <see cref="MainArtists"/>.
        /// </summary>
        public IReadOnlyCollection<Artist> FeatArtists
        {
            get => MainArtists.Count == 0 ? field : featArtistsCache ??= [.. field.Where(a => !MainArtists.Contains(a))];
            init
            {
                field = [.. value?.Where(static a => a is not null).Distinct() ?? []];
            }
        } = [];

        /// <summary>
        /// Ссылка на обложку записи.
        /// </summary>
        public string? CoverUrl
        {
            get;
            init
            {
                field = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            }
        } = null;

        /// <summary>
        /// Смещение синхронизации аудио и видео.
        /// <br/>
        /// Определяет, какая позиция в аудио соответствует нулевой позиции видео.
        /// <br/><br/>
        /// <b>Формула для клиента:</b>
        /// <br/>
        /// Позиция в аудио = Позиция в видео + <see cref="VideoToAudioOffset"/>.
        /// <br/><br/>
        /// <b>Примеры:</b>
        /// <list type="bullet">
        /// <item><description><c>Offset = +5s</c>: в аудио есть 5 секунд интро, которых нет в клипе. Если клип на 10-й секунде, аудио должно быть на 15-й.</description></item>
        /// <item><description><c>Offset = -2s</c>: клип начинается на 2 секунды раньше аудио (например, с обратного отсчёта).</description></item>
        /// <item><description><c>Offset = 0s</c>: синхронизация один-к-одному.</description></item>
        /// </list>
        /// </summary>
        /// <remarks>
        /// Хранится в виде <see cref="TimeSpan"/> для точности и удобства работы.
        /// При сериализации в API обычно конвертируется в миллисекунды (<see cref="TimeSpan.TotalMilliseconds"/>).
        /// </remarks>
        public TimeSpan VideoToAudioOffset { get; init; } = TimeSpan.Zero;

        /// <inheritdoc/>
        public bool Equals(Record? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            return Id.Equals(other.Id);
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is Record other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => Id.GetHashCode();

        /// <inheritdoc/>
        public override string ToString()
        {
            if (Type is not null && !string.IsNullOrWhiteSpace(Subtitle))
                return $"{Type} ({Subtitle})";
            else if (Type is not null)
                return Type.ToString();
            else if (!string.IsNullOrWhiteSpace(Subtitle))
                return Subtitle;
            else
                return string.Empty;
        }

        /// <summary>
        /// Оператор равенства.
        /// </summary>
        public static bool operator ==(Record? left, Record? right) => Equals(left, right);

        /// <summary>
        /// Оператор неравенства.
        /// </summary>
        public static bool operator !=(Record? left, Record? right) => !(left == right);
    }
}
