using MusicService.SharedKernel;

namespace MusicService.Music.Domain
{
    /// <summary>
    /// Песня (произведение).
    /// <br/>
    /// Конкретные исполнения хранятся отдельно (см. <see cref="Record"/>) и ссылаются
    /// на песню через <see cref="Record.SongId"/>.
    /// </summary>
    /// <remarks>
    /// Уникальность песни гарантируется её идентификатором, поэтому сравниваются только <see cref="Id"/>.
    /// </remarks>
    public sealed class Song : IEquatable<Song>, IHasGuid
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
        /// Оригинальное название произведения.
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
        /// Идентификаторы оригинальных исполнителей произведения.
        /// <br/>
        /// Для исполнителей конкретного исполнения см. <see cref="Record.MainArtistIds"/>.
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
            init => field = [.. (value ?? []).Where(static id => id != Guid.Empty).Distinct()];
        } = [];

        /// <summary>
        /// Идентификаторы композиторов (авторов музыки).
        /// </summary>
        /// <remarks>
        /// <c>null</c> трактуется как пустая коллекция — защита от десериализации
        /// и <c>#nullable disable</c> в потребителе.
        /// <br/>
        /// <see cref="Guid.Empty"/> будет проигнорирован.
        /// </remarks>
        public IReadOnlyCollection<Guid> ComposerIds
        {
            get;
            init => field = [.. (value ?? []).Where(static id => id != Guid.Empty).Distinct()];
        } = [];

        /// <summary>
        /// Идентификаторы авторов текста.
        /// </summary>
        /// <remarks>
        /// <c>null</c> трактуется как пустая коллекция — защита от десериализации
        /// и <c>#nullable disable</c> в потребителе.
        /// <br/>
        /// <see cref="Guid.Empty"/> будет проигнорирован.
        /// </remarks>
        public IReadOnlyCollection<Guid> AuthorIds
        {
            get;
            init => field = [.. (value ?? []).Where(static id => id != Guid.Empty).Distinct()];
        } = [];

        /// <summary>
        /// Оригинальные жанры произведения. Без дублей и <see cref="Genre.Unknown"/>.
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
        /// Дата первого релиза произведения.
        /// </summary>
        public PartialDate ReleaseDate { get; init; } = PartialDate.Unknown;

        /// <summary>
        /// Определяет, равен ли текущий экземпляр <see cref="Song"/> указанному объекту <see cref="Song"/>.
        /// </summary>
        /// <param name="other">Объект <see cref="Song"/> для сравнения с текущим экземпляром. Может быть <see langword="null"/>.</param>
        /// <returns>
        /// <see langword="true"/>, если <see cref="Id"/> текущего экземпляра совпадает с <see cref="Id"/> параметра <paramref name="other"/>;
        /// иначе — <see langword="false"/>.
        /// </returns>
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
