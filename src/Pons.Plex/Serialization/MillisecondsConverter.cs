using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Plex.Serialization;

/// <summary>Reads a duration given in milliseconds (as a number or a string).</summary>
internal sealed class MillisecondsConverter : JsonConverter<TimeSpan?>
{
    public override TimeSpan? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType switch
        {
            JsonTokenType.Null => null,
            JsonTokenType.Number => TimeSpan.FromMilliseconds(reader.GetInt64()),
            JsonTokenType.String => long.TryParse(reader.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture,
                out var value)
                ? TimeSpan.FromMilliseconds(value)
                : null,
            _ => throw new JsonException($"Expected a number of milliseconds, found {reader.TokenType}."),
        };

    public override void Write(Utf8JsonWriter writer, TimeSpan? value, JsonSerializerOptions options)
    {
        if (value is { } duration)
        {
            writer.WriteNumberValue((long)duration.TotalMilliseconds);
        }
        else
        {
            writer.WriteNullValue();
        }
    }
}
