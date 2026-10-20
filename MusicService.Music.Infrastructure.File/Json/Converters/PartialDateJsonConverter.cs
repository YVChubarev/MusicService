using MusicService.Music.Domain;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MusicService.Music.Infrastructure.File.Json.Converters
{
    internal class PartialDateJsonConverter : JsonConverter<PartialDate>
    {
        public override PartialDate Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null) return PartialDate.Unknown;
            var str = reader.GetString();
            if (string.IsNullOrEmpty(str)) return PartialDate.Unknown;
            return PartialDate.Parse(str);
        }

        public override void Write(Utf8JsonWriter writer, PartialDate value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString());
        }
    }
}
