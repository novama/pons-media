using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Omdb.Serialization;

// OMDb represents missing text and numeric-looking values with the literal "N/A".
internal sealed class OmdbNullableStringConverter : JsonConverter<string>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        return string.Equals(value, "N/A", StringComparison.Ordinal) ? null : value;
    }

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value);
}
