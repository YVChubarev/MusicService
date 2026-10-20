using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MusicService.Api.ExceptionHandling
{
    /// <summary>
    /// Преобразует доменные исключения в <see cref="ProblemDetails"/> с корректным HTTP-статусом.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    ///   <item><description><see cref="ArgumentException"/> (включая <see cref="ArgumentNullException"/>,
    ///   <see cref="ArgumentOutOfRangeException"/>) — 400 Bad Request.</description></item>
    ///   <item><description><see cref="KeyNotFoundException"/> — 404 Not Found.</description></item>
    ///   <item><description>Остальное — не обрабатывается (уходит выше, даёт 500).</description></item>
    /// </list>
    /// </remarks>
    internal sealed class DomainExceptionHandler(ILogger<DomainExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var status = exception switch
            {
                ArgumentException => StatusCodes.Status400BadRequest,
                KeyNotFoundException => StatusCodes.Status404NotFound,
                _ => 0,
            };

            if (status == 0)
            {
                logger.LogError(exception, "Unhandled exception for {Method} {Path}",
                    httpContext.Request.Method, httpContext.Request.Path);
                return false;
            }

            httpContext.Response.StatusCode = status;

            await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = status,
                Title = status switch
                {
                    StatusCodes.Status400BadRequest => "Bad Request",
                    StatusCodes.Status404NotFound => "Not Found",
                    _ => "Error",
                },
                Detail = exception.Message,
                Type = $"https://httpstatuses.io/{status}",
                Instance = httpContext.Request.Path,
            }, cancellationToken);

            return true;
        }
    }
}