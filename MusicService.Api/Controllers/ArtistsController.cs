using Microsoft.AspNetCore.Mvc;
using MusicService.Application.Dto;
using MusicService.Application.Service;

namespace MusicService.Api.Controllers
{
    /// <summary>
    /// CRUD-эндпоинты для управления артистами.
    /// </summary>
    /// <param name="artistService">Прикладной сервис для работы с артистами.</param>
    [ApiController]
    [Route("artists")]
    public sealed class ArtistsController(ArtistService artistService) : ControllerBase
    {
        /// <summary>
        /// Создаёт нового артиста.
        /// </summary>
        /// <param name="request">Данные создаваемого артиста.</param>
        /// <param name="ct">Токен отмены запроса.</param>
        /// <returns>Созданный артист.</returns>
        /// <remarks>
        /// Пример запроса:
        /// <code>
        /// POST /artists
        /// {
        ///   "name": "The Beatles",
        ///   "beginDate": "1960-01-01",
        ///   "endDate": "1970-04-10",
        ///   "description": "Британская рок-группа"
        /// }
        /// </code>
        /// В ответе заголовок <c>Location</c> указывает на <c>GET /artists/{id}</c>.
        /// </remarks>
        /// <response code="201">Артист создан. Заголовок <c>Location</c> указывает на <see cref="GetById"/>.</response>
        /// <response code="400">Некорректные данные: пустое имя, <c>BeginDate &gt; EndDate</c> и т.п.</response>
        [HttpPost]
        [ProducesResponseType(typeof(ArtistDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ArtistDto>> Create(
            [FromBody] ArtistRequestData request,
            CancellationToken ct)
        {
            var dto = await artistService.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }

        /// <summary>
        /// Возвращает артиста по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор артиста.</param>
        /// <param name="ct">Токен отмены запроса.</param>
        /// <returns>Найденный артист.</returns>
        /// <response code="200">Артист найден.</response>
        /// <response code="404">Артист с указанным <paramref name="id"/> не найден.</response>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ArtistDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ArtistDto>> GetById(Guid id, CancellationToken ct)
        {
            var dto = await artistService.TryGetByIdAsync(id, ct);
            return dto is null ? NotFound() : Ok(dto);
        }

        /// <summary>
        /// Обновляет артиста.
        /// </summary>
        /// <param name="id">Идентификатор обновляемого артиста.</param>
        /// <param name="request">Новые данные артиста.</param>
        /// <param name="ct">Токен отмены запроса.</param>
        /// <returns>Обновлённый артист.</returns>
        /// <response code="200">Артист обновлён.</response>
        /// <response code="400">Некорректные данные.</response>
        /// <response code="404">Артист с указанным <paramref name="id"/> не найден.</response>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ArtistDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ArtistDto>> Update(
            Guid id,
            [FromBody] ArtistRequestData request,
            CancellationToken ct)
        {
            var dto = await artistService.UpdateAsync(id, request, ct);
            return Ok(dto);
        }

        /// <summary>
        /// Удаляет артиста.
        /// </summary>
        /// <param name="id">Идентификатор удаляемого артиста.</param>
        /// <param name="ct">Токен отмены запроса.</param>
        /// <response code="204">Артист удалён.</response>
        /// <response code="404">Артист с указанным <paramref name="id"/> не найден.</response>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var removed = await artistService.RemoveAsync(id, ct);
            return removed ? NoContent() : NotFound();
        }
    }
}