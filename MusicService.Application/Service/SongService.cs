using MusicService.Application.Dto;
using MusicService.Music.Domain;
using MusicService.SharedKernel.Repos;

namespace MusicService.Application.Service
{
    /// <summary>
    /// Сервис для работы с <see cref="Song"/>.
    /// </summary>
    public class SongService(IRepository<Song> repository)
    {
        /// <summary>
        /// Возвращает песню по идентификатору или <see langword="null"/>.
        /// </summary>
        public async Task<SongDto?> TryGetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var song = await repository.TryGetValueAsync(id, ct).ConfigureAwait(false);
            return song is null ? null : SongMapper.ToDto(song);
        }

        /// <summary>
        /// Возвращает песню по идентификатору.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Нет песни с указанным <paramref name="id"/>.</exception>
        public async Task<SongDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var song = await repository.GetValueAsync(id, ct).ConfigureAwait(false);
            return SongMapper.ToDto(song);
        }

        /// <summary>
        /// Создаёт новую песню. <see cref="Song.Id"/> генерируется автоматически.
        /// </summary>
        /// <exception cref="ArgumentException">Некорректные данные: пустое название и т.п.</exception>
        public async Task<SongDto> CreateAsync(SongRequestData request, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            var song = SongMapper.ToDomain(request);
            await repository.AddAsync(song, ct).ConfigureAwait(false);
            return SongMapper.ToDto(song);
        }

        /// <summary>
        /// Обновляет песню по идентификатору.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Песня с указанным <paramref name="id"/> не найдена.</exception>
        /// <exception cref="ArgumentException">Некорректные данные.</exception>
        public async Task<SongDto> UpdateAsync(Guid id, SongRequestData request, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            if (!await repository.ContainsAsync(id, ct).ConfigureAwait(false))
                throw new KeyNotFoundException($"Song with id '{id}' not found.");

            var song = SongMapper.ToDomain(request, id);
            await repository.UpdateAsync(song, ct).ConfigureAwait(false);
            return SongMapper.ToDto(song);
        }

        /// <summary>
        /// Удаляет песню по идентификатору.
        /// </summary>
        /// <returns><see langword="true"/> если удалён; <see langword="false"/> если не найден.</returns>
        public Task<bool> RemoveAsync(Guid id, CancellationToken ct = default)
            => repository.RemoveAsync(id, ct);
    }
}