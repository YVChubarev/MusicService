using MusicService.SharedKernel;

namespace MusicService.Music.Domain
{
    /// <summary>
    /// Запись (конкретное исполнение песни).
    /// </summary>
    /// <remarks>
    /// Уникальность записи гарантируется её идентификатором, поэтому сравниваются только <see cref="Id"/>.
    /// </remarks>
    public sealed class Record : IEquatable<Record>, IHasGuid
    {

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
        /// Идентификатор <see cref="Song"/>.
        /// <br/>
        /// Не может быть <see cref="Guid.Empty"/>.
        /// </summary>
        /// <exception cref="ArgumentException">
        /// Возникает при попытке задать <see cref="Guid.Empty"/>.
        /// </exception>
        public required Guid SongId
        {
            get;
            init
            {
                if (value == Guid.Empty)
                    throw new ArgumentException($"{nameof(SongId)} cannot be empty.", nameof(SongId));
                field = value;
            }
        }

        /// <summary>
        /// Длительность записи (представляет длительность аудиоверсии; длительность видео, если она отличается, в модели не выражается).
        /// <br/>
        /// Обязательно больше чем <see cref="TimeSpan.Zero"/>.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Возникает при попытке задать значение <see cref="TimeSpan.Zero"/> и меньше.
        /// </exception>
        public required TimeSpan Duration
        {
            get;
            init
            {
                if (value <= TimeSpan.Zero)
                    throw new ArgumentOutOfRangeException(nameof(Duration), value, $"{nameof(Duration)} should be positive.");
                field = value;
            }
        }

        /// <summary>
        /// Аудиодорожки записи. Отсортированы по качеству. Без <c>null</c>.
        /// <br/>
        /// Не может содержать несколько записей с одинаковым <see cref="AudioTrack.Quality"/>.
        /// <br/>
        /// Должен содержать хотя бы одну валидную запись.
        /// </summary>
        /// <exception cref="ArgumentException">
        /// Если <paramref name="value"/> пуст,
        /// содержит несколько элементов с одинаковым <see cref="AudioTrack.Quality"/>.
        /// </exception>
        /// <exception cref="ArgumentNullException"/>
        public required IReadOnlyCollection<AudioTrack> Audio
        {
            get;
            init
            {
                ArgumentNullException.ThrowIfNull(value);
                value = [.. value.Where(static t => t is not null).Distinct()];
                if (value.Count == 0)
                    throw new ArgumentException("Record must have at least one audio track.", nameof(Audio));
                if (value.GroupBy(static t => t.Quality).Any(static g => g.Skip(1).Any()))
                    throw new ArgumentException("Record audio track cannot include multiple identical qualities.", nameof(Audio));
                field = [.. value.OrderBy(static t => t.Quality)];
            }
        }

        /// <summary>
        /// Видеодорожки записи (клип). Отсортированы по качеству. Без <c>null</c>.
        /// <br/>
        /// Не может содержать несколько записей с одинаковым <see cref="VideoTrack.Quality"/>.
        /// </summary>
        /// <exception cref="ArgumentException">
        /// Если <paramref name="value"/> содержит несколько значений с одинаковым <see cref="VideoTrack.Quality"/>.
        /// </exception>
        public IReadOnlyCollection<VideoTrack> Video
        {
            get;
            init
            {
                value = [.. (value ?? []).Where(static t => t is not null).Distinct()];
                if (value.GroupBy(static t => t.Quality).Any(static g => g.Skip(1).Any()))
                    throw new ArgumentException("Record video track cannot include multiple identical qualities.", nameof(Video));
                field = [.. value.OrderBy(static t => t.Quality)];
            }
        } = [];

        /// <summary>
        /// Тип записи.
        /// </summary>
        public RecordType Type { get; init; } = RecordType.Unknown;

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
        /// Жанры записи. Без дублей и <see cref="Genre.Unknown"/>.
        /// </summary>
        /// <remarks>
        /// <c>null</c> трактуется как пустая коллекция — защита от десериализации
        /// и <c>#nullable disable</c> в потребителе.
        /// </remarks>
        public IReadOnlyCollection<Genre> Genres
        {
            get;
            init
            {
                field = [.. (value ?? []).Where(static g => !g.IsUnknown).Distinct()];
            }
        } = [];

        /// <summary>
        /// Текст песни (если есть).
        /// </summary>
        public Lyrics? Lyrics { get; init; } = null;

        /// <summary>
        /// Идентификаторы основных исполнителей записи.
        /// <br/>
        /// Для оригинальных исполнителей произведения см. <see cref="Song.MainArtistIds"/>.
        /// </summary>
        /// <remarks>
        /// <c>null</c> трактуется как пустая коллекция — защита от десериализации
        /// и <c>#nullable disable</c> в потребителе.
        /// <br/>
        /// <see cref="Guid.Empty"/> будет проигнорирован.
        /// </remarks>
        public IReadOnlyCollection<Guid> MainArtistIds
        {
            get;
            init
            {
                field = [.. (value ?? []).Where(static a => a != Guid.Empty).Distinct()];
            }
        } = [];

        /// <summary>
        /// Идентификаторы соисполнителей (featuring). Без дублей, <see cref="Guid.Empty"/>
        /// и пересечений с <see cref="MainArtistIds"/>.
        /// </summary>
        /// <remarks>
        /// <c>null</c> трактуется как пустая коллекция — защита от десериализации
        /// и <c>#nullable disable</c> в потребителе.
        /// <br/>
        /// <see cref="Guid.Empty"/> будет проигнорирован.
        /// </remarks>
        public IReadOnlyCollection<Guid> FeatArtistIds
        {
            get => MainArtistIds.Count == 0
                 ? field
                 : [.. field.Except(MainArtistIds)];
            init
            {
                field = [.. (value ?? []).Where(static a => a != Guid.Empty).Distinct()];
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

        /// <summary>
        /// Определяет, равен ли текущий экземпляр <see cref="Record"/> указанному объекту <see cref="Record"/>.
        /// </summary>
        /// <param name="other">Объект <see cref="Record"/> для сравнения с текущим экземпляром. Может быть <see langword="null"/>.</param>
        /// <returns>
        /// <see langword="true"/>, если <see cref="Id"/> текущего экземпляра совпадает с <see cref="Id"/> параметра <paramref name="other"/>;
        /// иначе — <see langword="false"/>.
        /// </returns>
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
            var res = Type.ToString();
            if (!string.IsNullOrWhiteSpace(Subtitle))
                res += $" ({Subtitle})";
            return res;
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
