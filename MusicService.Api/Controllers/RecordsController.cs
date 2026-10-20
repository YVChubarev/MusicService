using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using MusicService.Application.Dto;
using MusicService.Application.Service;
using MusicService.Music.Domain;

namespace MusicService.Api.Controllers
{
    /// <summary>
    /// Эндпоинты для управления записями (аудиоверсиями песен).
    /// </summary>
    /// <param name="recordService">Прикладной сервис для работы с записями.</param>
    [ApiController]
    [Route("records")]
    public class RecordsController(RecordService recordService) : ControllerBase
    {
        private static readonly FileExtensionContentTypeProvider ContentTypeProvider = new();

        /// <summary>
        /// Создаёт запись для указанной песни.
        /// </summary>
        /// <param name="songId">Идентификатор песни, к которой привязывается запись.</param>
        /// <param name="request">Данные создаваемой записи, включая идентификатор загруженного исходника.</param>
        /// <param name="ct">Токен отмены запроса.</param>
        /// <returns>Созданная запись.</returns>
        /// <remarks>
        /// В ответе заголовок <c>Location</c> указывает на <c>GET /records/{id}</c>.
        /// </remarks>
        /// <response code="201">Запись создана.</response>
        /// <response code="400">Исходник не найден / некорректные данные.</response>
        /// <response code="404">Песня с указанным <paramref name="songId"/> не найдена.</response>
        [HttpPost("/songs/{songId:guid}/records")]
        [ProducesResponseType(typeof(RecordDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RecordDto>> Create(
            Guid songId,
            [FromBody] RecordRequestData request,
            CancellationToken ct)
        {
            var dto = await recordService.CreateAsync(songId, request, ct);
            return Created($"/records/{dto.Id}", dto);
        }

        /// <summary>
        /// Возвращает запись по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор записи.</param>
        /// <param name="ct">Токен отмены запроса.</param>
        /// <returns>Найденная запись.</returns>
        /// <response code="200">Запись найдена.</response>
        /// <response code="404">Запись с указанным <paramref name="id"/> не найдена.</response>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(RecordDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RecordDto>> GetById(Guid id, CancellationToken ct)
        {
            var dto = await recordService.TryGetByIdAsync(id, ct);
            return dto is null ? NotFound() : Ok(dto);
        }

        /// <summary>
        /// Удаляет запись.
        /// </summary>
        /// <param name="id">Идентификатор удаляемой записи.</param>
        /// <param name="ct">Токен отмены запроса.</param>
        /// <response code="204">Запись удалена.</response>
        /// <response code="404">Запись с указанным <paramref name="id"/> не найдена.</response>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var removed = await recordService.RemoveAsync(id, ct);
            return removed ? NoContent() : NotFound();
        }

        /// <summary>
        /// Возвращает случайно выбранную запись из хранилища.
        /// </summary>
        /// <param name="ct">Токен отмены запроса.</param>
        /// <returns>Случайная запись.</returns>
        /// <remarks>
        /// Каждая запись имеет одинаковую вероятность быть выбранной.
        /// Если в хранилище нет ни одной записи — возвращается <c>404</c>.
        /// </remarks>
        /// <response code="200">Случайная запись найдена.</response>
        /// <response code="404">В хранилище нет записей.</response>
        [HttpGet("random")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetRandom(CancellationToken ct)
        {
            var dto = await recordService.GetRandomAsync(ct);
            if (dto is null)
                return NotFound();

            return Ok(dto);
        }

        /// <summary>
        /// Возвращает обложку записи.
        /// </summary>
        /// <param name="id">Идентификатор записи.</param>
        /// <param name="ct">Токен отмены запроса.</param>
        /// <returns>Файл обложки (изображение) в теле ответа.</returns>
        /// <remarks>
        /// Поддерживается <c>Range</c>-обработка, что позволяет докачивать файл частями.
        /// </remarks>
        /// <response code="200">Обложка найдена и отдана в теле ответа.</response>
        /// <response code="404">Запись не найдена или обложка не установлена.</response>
        [HttpGet("{id:guid}/cover")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCover(Guid id, CancellationToken ct)
        {
            var path = await recordService.TryGetCoverPathAsync(id, ct);
            if (path is null)
                return NotFound();

            return PhysicalFile(path, GetContentType(path), enableRangeProcessing: true);
        }

        /// <summary>
        /// Стримит аудиодорожку записи.
        /// </summary>
        /// <param name="id">Идентификатор записи.</param>
        /// <param name="quality">
        /// Код качества: <c>low</c>, <c>medium</c>, <c>high</c>, <c>lossless</c>
        /// (регистр не важен). Если не передан — отдаётся максимальное доступное качество.
        /// </param>
        /// <param name="ct">Токен отмены запроса.</param>
        /// <returns>Поток аудио в теле ответа.</returns>
        /// <remarks>
        /// Поддерживается <c>Range</c>-обработка, что позволяет плееру перематывать трек
        /// и докачивать файл частями.
        /// </remarks>
        /// <response code="200">Поток аудио (поддерживает <c>Range</c>).</response>
        /// <response code="400">Неизвестный код качества.</response>
        /// <response code="404">Запись или дорожка указанного качества не найдена.</response>
        [HttpGet("{id:guid}/audio/{quality?}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAudio(
            Guid id,
            string? quality,
            CancellationToken ct)
        {
            AudioQuality? parsed = null;
            if (!string.IsNullOrWhiteSpace(quality))
            {
                if (!TryParseAudioQuality(quality, out var q))
                    return BadRequest(new ProblemDetails
                    {
                        Status = StatusCodes.Status400BadRequest,
                        Title = "Bad Request",
                        Detail = $"Unknown audio quality '{quality}'.",
                    });
                parsed = q;
            }

            var path = await recordService.TryGetAudioPathAsync(id, parsed, ct);
            if (path is null)
                return NotFound();

            return PhysicalFile(path, GetContentType(path), enableRangeProcessing: true);
        }

        private static string GetContentType(string path)
            => ContentTypeProvider.TryGetContentType(path, out var contentType)
            ? contentType
            : "application/octet-stream";

        private static bool TryParseAudioQuality(string? value, out AudioQuality quality)
        {
            quality = default;
            if (string.IsNullOrWhiteSpace(value)) return false;

            var trimmed = value.Trim();
            foreach (var name in Enum.GetNames<AudioQuality>())
            {
                if (string.Equals(name, trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    quality = Enum.Parse<AudioQuality>(name);
                    return true;
                }
            }
            return false;
        }
    }
}
