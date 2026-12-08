using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.OpenSubtitles.Serialization;

/// <summary>Reads a string given as a string or as a list (its items joined with ", ").</summary>
internal sealed class LenientStringConverter : JsonConverter<string?>
{
    private static readonly StringListConverter List = new();

    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType == JsonTokenType.Null
            ? null
            : string.Join(", ", List.Read(ref reader, typeof(IReadOnlyList<string>), options));

    public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value);
}
