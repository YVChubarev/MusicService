using MusicService.SharedKernel;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MusicService.Music.Infrastructure.File.Json.Converters
{
    internal class LanguageCodeJsonConverter : JsonConverter<LanguageCode>
    {
        public override LanguageCode? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var str = reader.GetString();
            if (string.IsNullOrEmpty(str)) throw new JsonException($"{nameof(LanguageCode)} cannot be null.");
            return new(str);
        }

        public override void Write(Utf8JsonWriter writer, LanguageCode value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.Code);
        }
    }
}
