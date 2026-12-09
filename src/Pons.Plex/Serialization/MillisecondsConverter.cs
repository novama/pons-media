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
            JsonTokenType.Number => FromMilliseconds(reader.GetInt64()),
            JsonTokenType.String => long.TryParse(reader.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture,
                out var value)
                ? FromMilliseconds(value)
                : null,
            _ => throw new JsonException($"Expected a number of milliseconds, found {reader.TokenType}."),
        };

    private static TimeSpan FromMilliseconds(long value)
    {
        try
        {
            return TimeSpan.FromMilliseconds(value);
        }
        catch (ArgumentOutOfRangeException e)
        {
            throw new JsonException("The duration is outside the supported time span range.", e);
        }
    }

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
