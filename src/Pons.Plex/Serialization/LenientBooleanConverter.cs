using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Plex.Serialization;

/// <summary>
/// Reads a flag that Plex writes as <see langword="true" />/<see langword="false" />, as 0/1 (for
/// example <c>hidden</c> on a library section) or as a string holding either.
/// </summary>
internal sealed class LenientBooleanConverter : JsonConverter<bool>
{
    public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType switch
        {
            JsonTokenType.True => true,
            JsonTokenType.False or JsonTokenType.Null => false,
            JsonTokenType.Number => reader.GetInt64() != 0,
            JsonTokenType.String => reader.GetString() is { } text
                && (text == "1" || text.Equals("true", StringComparison.OrdinalIgnoreCase)),
            _ => throw new JsonException($"Expected a flag, found {reader.TokenType}."),
        };

    public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options) =>
        writer.WriteBooleanValue(value);
}
