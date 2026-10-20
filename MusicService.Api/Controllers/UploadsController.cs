using Microsoft.AspNetCore.Mvc;
using MusicService.Application.Dto;
using MusicService.SharedKernel.Repos;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MusicService.Api.Controllers
{
    /// <summary>
    /// Эндпоинты для загрузки файлов до их привязки к записям.
    /// </summary>
    /// <param name="uploadStorage">Хранилище загруженных файлов.</param>
    [Route("uploads")]
    [ApiController]
    public class UploadsController(IUploadStorage uploadStorage) : ControllerBase
    {
        private const long MaxSizeBytes = 2L * 1024 * 1024 * 1024; // 2 ГБ

        /// <summary>
        /// Принимает файл и возвращает его идентификатор.
        /// </summary>
        /// <param name="file">Загружаемый файл (<c>multipart/form-data</c>).</param>
        /// <param name="cancellationToken">Токен отмены запроса.</param>
        /// <returns>Метаданные сохранённого файла.</returns>
        /// <remarks>
        /// Полученный <c>Id</c> затем передаётся в <c>RecordRequestData.SourceAudioUploadId</c>
        /// при создании записи через <c>POST /songs/{songId}/records</c>.
        /// Максимальный размер файла — 2 ГБ.
        /// </remarks>
        /// <response code="201">Файл принят. <c>Id</c> передаётся в <c>RecordRequestData.SourceAudioUploadId</c>.</response>
        /// <response code="400">Файл пустой, слишком большой или неподдерживаемый тип.</response>
        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(MaxSizeBytes)]
        [ProducesResponseType(typeof(UploadDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UploadDto>> Upload(IFormFile? file, CancellationToken cancellationToken)
        {
            if (file is null || file.Length == 0)
                return BadRequest("File is empty.");

            if (file.Length > MaxSizeBytes)
                return BadRequest($"File exceeds size limit ({MaxSizeBytes} bytes).");

            await using var stream = file.OpenReadStream();
            var id = await uploadStorage.SaveAsync(stream, file.FileName, cancellationToken);

            return Created((string?)null, new UploadDto(id, file.FileName, file.Length));
        }
    }
}
