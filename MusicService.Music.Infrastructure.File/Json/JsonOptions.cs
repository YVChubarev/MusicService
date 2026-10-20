using MusicService.Music.Infrastructure.File.Json.Converters;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MusicService.Music.Infrastructure.File.Json
{
    /// <summary>
    /// Опции сериализации JSON для доменных сущностей Music.
    /// </summary>
    internal static class JsonOptions
    {
        /// <summary>
        /// Готовые опции: camelCase, регистронезависимое чтение, null-поля не пишутся,
        /// зарегистрированы конвертеры для всех VO и enum'ов.
        /// </summary>
        public static JsonSerializerOptions Default { get; } = Create();

        private static JsonSerializerOptions Create()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            };
            options.Converters.Add(new PartialDateJsonConverter());
            options.Converters.Add(new CountryCodeJsonConverter());
            options.Converters.Add(new LanguageCodeJsonConverter());
            options.Converters.Add(new GenreJsonConverter());
            options.Converters.Add(new ArtistTypeJsonConverter());
            options.Converters.Add(new RecordTypeJsonConverter());
            options.Converters.Add(new JsonStringEnumConverter());
            return options;
        }
    }
}
