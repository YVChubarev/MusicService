using MusicService.SharedKernel;

namespace MusicService.Music.Domain
{
    /// <summary>
    /// Исполнитель, композитор или автор текста.
    /// </summary>
    /// <remarks>
    /// Уникальность исполнителя гарантируется его идентификатором, поэтому сравниваются только <see cref="Id"/>.
    /// </remarks>
    public sealed class Artist : IEquatable<Artist>, IHasGuid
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
                    throw new ArgumentException("Value cannot be empty.", nameof(Id));
                field = value;
            }
        } = Guid.NewGuid();

        /// <summary>
        /// Имя исполнителя (отображаемое).
        /// <br/>
        /// Не может быть <see langword="null"/>, <see cref="string.Empty"/>, <c>white spaces</c>.
        /// </summary>
        /// <exception cref="ArgumentException"/>
        public required string Name
        {
            get;
            init
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(value, nameof(Name));
                field = value.Trim();
            }
        }

        /// <summary>
        /// Имя для сортировки (например, "Beatles, The"). 
        /// Если <see langword="null"/> — при сортировке используется <see cref="Name"/>.
        /// </summary>
        public string SortName
        {
            get => field ??= Name;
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
        public ArtistType Type { get; init; } = ArtistType.Unknown;

        /// <summary>
        /// Жанры, в которых работает артист. Без дублей и <see cref="Genre.Unknown"/>.
        /// </summary>
        public IReadOnlyCollection<Genre> Genres
        {
            get;
            init
            {
                field = [.. (value ?? []).Where(static g => !g.IsUnknown).Distinct()];
            }
        } = [];

        /// <summary>
        /// Страна исполнителя.
        /// </summary>
        public CountryCode? Country { get; init; } = null;

        /// <summary>
        /// Дата начала активности (для человека — рождения, для группы — основания).
        /// </summary>
        /// <remarks>
        /// Недопустимо чтобы <see cref="BeginDate"/> не был меньше чем <see cref="EndDate"/>.
        /// </remarks>
        /// <exception cref="ArgumentException"/>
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
        /// <remarks>
        /// Недопустимо чтобы <see cref="BeginDate"/> не был меньше чем <see cref="EndDate"/>.
        /// </remarks>
        /// <exception cref="ArgumentException"/>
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

        /// <summary>
        /// Определяет, равен ли текущий экземпляр <see cref="Artist"/> указанному объекту <see cref="Artist"/>.
        /// </summary>
        /// <param name="other">Объект <see cref="Artist"/> для сравнения с текущим экземпляром. Может быть <see langword="null"/>.</param>
        /// <returns>
        /// <see langword="true"/>, если <see cref="Id"/> текущего экземпляра совпадает с <see cref="Id"/> параметра <paramref name="other"/>;
        /// иначе — <see langword="false"/>.
        /// </returns>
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
