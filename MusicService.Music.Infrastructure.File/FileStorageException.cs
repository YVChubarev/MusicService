namespace MusicService.Music.Infrastructure.File
{
    /// <summary>
    /// Исключение, возникающее при ошибках работы с файловым хранилищем.
    /// </summary>
    /// <param name="message">Сообщение об ошибке.</param>
    /// <param name="innerException">Внутреннее исключение.</param>
    public sealed class FileStorageException(string message, Exception? innerException = null) : Exception(message, innerException)
    {
    }
}
