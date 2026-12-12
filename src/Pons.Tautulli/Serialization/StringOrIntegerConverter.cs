using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tautulli.Serialization;

// Tautulli emits identifiers as strings in metadata but as integers in playback history.
internal sealed class StringOrIntegerConverter : JsonConverter<string>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType switch
        {
            JsonTokenType.String => reader.GetString(),
            JsonTokenType.Number when reader.TryGetInt64(out var value) => value.ToString(CultureInfo.InvariantCulture),
            _ => throw new JsonException("Expected a string or integer."),
        };

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value);
}
