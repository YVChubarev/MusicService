using MusicService.Music.Domain;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MusicService.Music.Infrastructure.File.Json.Converters
{
    internal class GenreJsonConverter : JsonConverter<Genre>
    {
        public override Genre Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return new(reader.GetString());
        }

        public override void Write(Utf8JsonWriter writer, Genre value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.Code);
        }
    }
}
