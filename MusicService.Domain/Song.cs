namespace MusicService.Domain
{
    /// <summary>
    /// Песня (произведение), объединяющая одну или несколько записей.
    /// </summary>
    public sealed class Song : IEquatable<Song>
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
        /// Название песни.
        /// <br/>
        /// Не может быть <c>null</c>, <c>empty</c>, <c>white spaces</c>.
        /// </summary>
        /// <exception cref="ArgumentException"/>
        public required string Title
        {
            get;
            init
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Song title cannot be empty.", nameof(Title));
                field = value.Trim();
            }
        }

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
        /// Композиторы (авторы музыки). Без дублей и <c>null</c>.
        /// </summary>
        public IReadOnlyCollection<Artist> Composers
        {
            get;
            init
            {
                field = [.. value?.Where(static a => a is not null).Distinct() ?? []];
            }
        } = [];

        /// <summary>
        /// Авторы текста. Без дублей и <c>null</c>.
        /// </summary>
        public IReadOnlyCollection<Artist> Authors
        {
            get;
            init
            {
                field = [.. value?.Where(static a => a is not null).Distinct() ?? []];
            }
        } = [];

        /// <summary>
        /// Жанры песни. Без дублей и <c>null</c>.
        /// </summary>
        public IReadOnlyCollection<Genre> Genres
        {
            get;
            init
            {
                field = [.. value?.Where(static a => a is not null).Distinct() ?? []];
            }
        } = [];

        /// <summary>
        /// Дата релиза песни.
        /// </summary>
        public PartialDate ReleaseDate { get; init; } = PartialDate.Unknown;

        /// <summary>
        /// Все записи песни. Без дублей и <c>null</c>.
        /// </summary>
        /// <exception cref="ArgumentException">
        /// Если <paramref name="value"/> пуст.
        /// </exception>
        /// <exception cref="ArgumentNullException"/>
        public required IReadOnlyCollection<Record> Records
        {
            get;
            init
            {
                ArgumentNullException.ThrowIfNull(value);
                value = [.. value.Where(static t => t is not null).Distinct()];
                if (value.Count == 0)
                    throw new ArgumentException("Records collection can`t be empty.", nameof(Records));
                field = value;
            }
        }

        /// <inheritdoc/>
        public bool Equals(Song? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            return Id.Equals(other.Id);
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is Song other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => Id.GetHashCode();

        /// <inheritdoc/>
        public override string ToString() => Title;

        /// <summary>
        /// Оператор равенства.
        /// </summary>
        public static bool operator ==(Song? left, Song? right) => Equals(left, right);

        /// <summary>
        /// Оператор неравенства.
        /// </summary>
        public static bool operator !=(Song? left, Song? right) => !(left == right);
    }
}
