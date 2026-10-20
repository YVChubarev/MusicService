using MusicService.SharedKernel;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MusicService.Music.Infrastructure.File.Json.Converters
{
    internal class CountryCodeJsonConverter : JsonConverter<CountryCode>
    {
        public override CountryCode? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var str = reader.GetString();
            if (string.IsNullOrEmpty(str)) throw new JsonException($"{nameof(CountryCode)} cannot be null.");
            return new(str);
        }

        public override void Write(Utf8JsonWriter writer, CountryCode value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.Code);
        }
    }
}
