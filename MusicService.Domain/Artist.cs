namespace MusicService.Domain
{
    /// <summary>
    /// Исполнитель, композитор или автор текста.
    /// </summary>
    /// <remarks>
    /// Имеет уникальный идентификатор, так как имена артистов могут совпадать.
    /// </remarks>
    public sealed class Artist : IEquatable<Artist>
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
        /// Имя исполнителя (отображаемое).
        /// <br/>
        /// Не может быть <c>null</c>, <c>empty</c>, <c>white spaces</c>.
        /// </summary>
        /// <exception cref="ArgumentException"/>
        public required string Name
        {
            get;
            init
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Artist name cannot be empty.", nameof(Name));
                field = value.Trim();
            }
        }

        /// <summary>
        /// Имя для сортировки (например, "Beatles, The"). 
        /// Если <c>null</c> — при сортировке используется <see cref="Name"/>.
        /// </summary>
        public string SortName
        {
            get => field ?? Name;
            init
            {
                field = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            }
        } = null;

        /// <summary>
        /// Описание (биография).
        /// </summary>
        public string? Description
        {
            get;
            init
            {
                field = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            }
        } = null;

        /// <summary>
        /// Ссылка на фото артиста.
        /// </summary>
        public string? PhotoUrl
        {
            get;
            init
            {
                field = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            }
        } = null;

        /// <summary>
        /// Тип артиста (человек, группа и т.д.). 
        /// </summary>
        /// <exception cref="ArgumentNullException"/>
        public required ArtistType Type
        {
            get;
            init
            {
                ArgumentNullException.ThrowIfNull(value);
                field = value;
            }
        }

        /// <summary>
        /// Жанры, в которых работает артист. Без дублей и <c>null</c>.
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
        /// Страна исполнителя.
        /// </summary>
        public CountryCode? Country { get; init; } = null;

        /// <summary>
        /// Дата начала активности (для человека — рождения, для группы — основания).
        /// </summary>
        public PartialDate BeginDate
        {
            get;
            init
            {
                if (!value.IsBeforeOrEqual(EndDate))
                    throw new ArgumentException("BeginDate cannot be later than EndDate.", nameof(BeginDate));
                field = value;
            }
        } = PartialDate.Unknown;

        /// <summary>
        /// Дата окончания активности (для человека — смерти, для группы — распада).
        /// </summary>
        public PartialDate EndDate
        {
            get;
            init
            {
                if (!BeginDate.IsBeforeOrEqual(value))
                    throw new ArgumentException("BeginDate cannot be later than EndDate.", nameof(EndDate));
                field = value;
            }
        } = PartialDate.Unknown;

        /// <inheritdoc/>
        public bool Equals(Artist? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            return Id.Equals(other.Id);
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is Artist other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => Id.GetHashCode();

        /// <inheritdoc/>
        public override string ToString() => Name;

        /// <summary>
        /// Оператор равенства.
        /// </summary>
        public static bool operator ==(Artist? left, Artist? right) => Equals(left, right);

        /// <summary>
        /// Оператор неравенства.
        /// </summary>
        public static bool operator !=(Artist? left, Artist? right) => !(left == right);
    }
}
