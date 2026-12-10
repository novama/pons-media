using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tautulli.Serialization;

// Do not silently treat unknown values as false; that would hide server contract changes.
internal sealed class FlagConverter : JsonConverter<bool>
{
    public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType switch
        {
            JsonTokenType.True => true,
            JsonTokenType.False => false,
            JsonTokenType.Number when reader.TryGetInt64(out var value) && value is 0 or 1 => value == 1,
            JsonTokenType.String when reader.GetString() is "0" or "False" or "false" => false,
            JsonTokenType.String when reader.GetString() is "1" or "True" or "true" => true,
            _ => throw new JsonException("Expected a boolean or a zero/one flag."),
        };

    public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options) =>
        writer.WriteBooleanValue(value);
}
