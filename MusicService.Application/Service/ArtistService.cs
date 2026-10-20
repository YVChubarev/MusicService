using MusicService.Application.Dto;
using MusicService.Music.Domain;
using MusicService.SharedKernel.Repos;

namespace MusicService.Application.Service
{
    /// <summary>
    /// Сервис для работы с <see cref="Artist"/>.
    /// </summary>
    public class ArtistService(IRepository<Artist> repository)
    {

        /// <summary>
        /// Возвращает запись по идентификатору или <see langword="null"/>.
        /// </summary>
        /// <returns>Запись с указанным <paramref name="id"/>, или <see langword="null"/> если такого идентификатора не найдено.</returns>
        public async Task<ArtistDto?> TryGetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var artist = await repository.TryGetValueAsync(id, ct).ConfigureAwait(false);
            return artist is null ? null : ArtistMapper.ToDto(artist);
        }

        /// <summary>
        /// Возвращает запись по идентификатору.
        /// </summary>
        /// <returns>Запись с указанным <paramref name="id"/>.</returns>
        /// <exception cref="KeyNotFoundException">Нет записи с указанным <paramref name="id"/>.</exception>
        public async Task<ArtistDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var artist = await repository.GetValueAsync(id, ct).ConfigureAwait(false);
            return ArtistMapper.ToDto(artist);
        }

        /// <summary>
        /// Создаёт новый объект. Id генерируется автоматически.
        /// </summary>
        /// <returns>Добавленная запись.</returns>
        /// <exception cref="ArgumentException">
        /// Некорректные данные: пустое имя, невалидный код типа/страны, BeginDate &gt; EndDate.
        /// </exception>
        public async Task<ArtistDto> CreateAsync(ArtistRequestData request, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            var artist = ArtistMapper.ToDomain(request);
            await repository.AddAsync(artist, ct).ConfigureAwait(false);
            return ArtistMapper.ToDto(artist);
        }

        /// <summary>
        /// Обновляет запись по идентификатору.
        /// </summary>
        /// <returns>Обновлённая запись.</returns>
        /// <exception cref="KeyNotFoundException">Запись с указанным <paramref name="id"/> не найдена.</exception>
        /// <exception cref="ArgumentException">Некорректные данные.</exception>
        public async Task<ArtistDto> UpdateAsync(Guid id, ArtistRequestData request, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            // Проверяем, что элемент существует, до вызова UpdateAsync.
            if (!await repository.ContainsAsync(id, ct).ConfigureAwait(false))
                throw new KeyNotFoundException($"Artist with id '{id}' not found.");

            var artist = request.ToDomain(id);
            await repository.UpdateAsync(artist, ct).ConfigureAwait(false);
            return ArtistMapper.ToDto(artist);
        }

        /// <summary>
        /// Удаляет запись по идентификатору.
        /// </summary>
        /// <returns><see langword="true"/> если удалён; <see langword="false"/> если не найден.</returns>
        public Task<bool> RemoveAsync(Guid id, CancellationToken ct = default)
        => repository.RemoveAsync(id, ct);
    }
}
