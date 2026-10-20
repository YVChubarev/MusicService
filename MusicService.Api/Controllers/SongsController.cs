using Microsoft.AspNetCore.Mvc;
using MusicService.Application.Dto;
using MusicService.Application.Service;

namespace MusicService.Api.Controllers
{
    /// <summary>
    /// CRUD-эндпоинты для управления песнями.
    /// </summary>
    /// <param name="songService">Прикладной сервис для работы с песнями.</param>
    [ApiController]
    [Route("songs")]
    public sealed class SongsController(SongService songService) : ControllerBase
    {
        /// <summary>
        /// Создаёт новую песню.
        /// </summary>
        /// <param name="request">Данные создаваемой песни.</param>
        /// <param name="cancellationToken">Токен отмены запроса.</param>
        /// <returns>Созданная песня.</returns>
        /// <remarks>
        /// В ответе заголовок <c>Location</c> указывает на <c>GET /songs/{id}</c>.
        /// </remarks>
        /// <response code="201">Песня создана. <c>Location</c> указывает на <see cref="GetById"/>.</response>
        /// <response code="400">Некорректные данные: пустое название и т.п.</response>
        [HttpPost]
        [ProducesResponseType(typeof(SongDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SongDto>> Create(
            [FromBody] SongRequestData request,
            CancellationToken cancellationToken)
        {
            var dto = await songService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }

        /// <summary>
        /// Возвращает песню по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор песни.</param>
        /// <param name="cancellationToken">Токен отмены запроса.</param>
        /// <returns>Найденная песня.</returns>
        /// <response code="200">Песня найдена.</response>
        /// <response code="404">Песня с указанным <paramref name="id"/> не найдена.</response>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(SongDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SongDto>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var dto = await songService.TryGetByIdAsync(id, cancellationToken);
            return dto is null ? NotFound() : Ok(dto);
        }

        /// <summary>
        /// Обновляет песню.
        /// </summary>
        /// <param name="id">Идентификатор обновляемой песни.</param>
        /// <param name="request">Новые данные песни.</param>
        /// <param name="cancellationToken">Токен отмены запроса.</param>
        /// <returns>Обновлённая песня.</returns>
        /// <response code="200">Песня обновлена.</response>
        /// <response code="400">Некорректные данные.</response>
        /// <response code="404">Песня с указанным <paramref name="id"/> не найдена.</response>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(SongDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SongDto>> Update(
            Guid id,
            [FromBody] SongRequestData request,
            CancellationToken cancellationToken)
        {
            var dto = await songService.UpdateAsync(id, request, cancellationToken);
            return Ok(dto);
        }

        /// <summary>
        /// Удаляет песню.
        /// </summary>
        /// <param name="id">Идентификатор удаляемой песни.</param>
        /// <param name="cancellationToken">Токен отмены запроса.</param>
        /// <response code="204">Песня удалена.</response>
        /// <response code="404">Песня с указанным <paramref name="id"/> не найдена.</response>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var removed = await songService.RemoveAsync(id, cancellationToken);
            return removed ? NoContent() : NotFound();
        }
    }
}