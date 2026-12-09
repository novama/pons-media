using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Plex.Serialization;

/// <summary>Reads a time given in seconds since 1970 (as a number or a string); 0 is <see langword="null" />.</summary>
internal sealed class UnixTimeConverter : JsonConverter<DateTimeOffset?>
{
    public override DateTimeOffset? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        long seconds;
        switch (reader.TokenType)
        {
            case JsonTokenType.Null:
                return null;
            case JsonTokenType.Number:
                seconds = reader.GetInt64();
                break;
            case JsonTokenType.String when long.TryParse(reader.GetString(), NumberStyles.Integer,
                CultureInfo.InvariantCulture, out var parsed):
                seconds = parsed;
                break;
            case JsonTokenType.String:
                return null;
            default:
                throw new JsonException($"Expected a number of seconds, found {reader.TokenType}.");
        }

        try
        {
            return seconds <= 0 ? null : DateTimeOffset.FromUnixTimeSeconds(seconds);
        }
        catch (ArgumentOutOfRangeException e)
        {
            throw new JsonException("The Unix time is outside the supported date range.", e);
        }
    }

    public override void Write(Utf8JsonWriter writer, DateTimeOffset? value, JsonSerializerOptions options)
    {
        if (value is { } time)
        {
            writer.WriteNumberValue(time.ToUnixTimeSeconds());
        }
        else
        {
            writer.WriteNullValue();
        }
    }
}
