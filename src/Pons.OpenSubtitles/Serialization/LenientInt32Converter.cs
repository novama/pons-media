using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.OpenSubtitles.Serialization;

/// <summary>
///     Reads a number given as a number, as a string, as an empty string (which is <see langword="null" />) or as a list
///     (its first number).
/// </summary>
internal sealed class LenientInt32Converter : JsonConverter<int?>
{
    public override int? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType switch
        {
            JsonTokenType.Null => null,
            JsonTokenType.Number => reader.GetInt32(),
            JsonTokenType.String => int.TryParse(reader.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture,
                out var value)
                ? value
                : null,
            JsonTokenType.StartArray => ReadFirst(ref reader, typeToConvert, options),
            _ => throw new JsonException($"Expected a number or a string, found {reader.TokenType}."),
        };

    private int? ReadFirst(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        int? first = null;
        while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
        {
            var value = Read(ref reader, typeToConvert, options);
            first ??= value;
        }

        return first;
    }

    public override void Write(Utf8JsonWriter writer, int? value, JsonSerializerOptions options)
    {
        if (value is { } number)
        {
            writer.WriteNumberValue(number);
        }
        else
        {
            writer.WriteNullValue();
        }
    }
}
