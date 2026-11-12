using Microsoft.AspNetCore.StaticFiles;

namespace MusicService.Api.Providers
{
    /// <summary>
    /// <see cref="FileExtensionContentTypeProvider"/> реализующий только аудиоформаты.
    /// </summary>
    public class MusicFileExtensionContentTypeProvider() : FileExtensionContentTypeProvider(data)
    {
        private static readonly Dictionary<string, string> data = new(StringComparer.OrdinalIgnoreCase)
        {
            { ".mp3", "audio/mpeg" },
            { ".oga", "audio/ogg" },
            { ".ogg", "audio/ogg" },
            { ".aac", "audio/aac" },
            { ".adt", "audio/vnd.dlna.adts" },
            { ".adts", "audio/vnd.dlna.adts" },
            { ".aif", "audio/x-aiff" },
            { ".aifc", "audio/aiff" },
            { ".aiff", "audio/aiff" },
            { ".au", "audio/basic" },
            { ".m3u", "audio/x-mpegurl" },
            { ".m4a", "audio/mp4" },
            { ".mid", "audio/mid" },
            { ".midi", "audio/mid" },
            { ".ra", "audio/x-pn-realaudio" },
            { ".ram", "audio/x-pn-realaudio" },
            { ".rmi", "audio/mid" },
            { ".rpm", "audio/x-pn-realaudio-plugin" },
            { ".smd", "audio/x-smd" },
            { ".smx", "audio/x-smd" },
            { ".smz", "audio/x-smd" },
            { ".snd", "audio/basic" },
            { ".spx", "audio/ogg" },
            { ".wav", "audio/wav" },
            { ".wax", "audio/x-ms-wax" },
            { ".wma", "audio/x-ms-wma" },
            { ".flac", "audio/flac" },
        };
    }
}
