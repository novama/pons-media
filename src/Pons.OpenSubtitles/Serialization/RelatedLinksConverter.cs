using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.OpenSubtitles.Serialization;

// The Subtitle schema uses an array; discovery's inline schema also permits one object.
internal sealed class RelatedLinksConverter : JsonConverter<IReadOnlyList<SubtitleRelatedLink>>
{
    public override IReadOnlyList<SubtitleRelatedLink> Read(ref Utf8JsonReader reader, Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.StartObject)
        {
            return [JsonSerializer.Deserialize(ref reader, OpenSubtitlesJsonContext.Default.SubtitleRelatedLink)!];
        }

        return JsonSerializer.Deserialize(ref reader, OpenSubtitlesJsonContext.Default.SubtitleRelatedLinkArray) ?? [];
    }

    public override void Write(Utf8JsonWriter writer, IReadOnlyList<SubtitleRelatedLink> value,
        JsonSerializerOptions options) =>
        JsonSerializer.Serialize(writer, value.ToArray(), OpenSubtitlesJsonContext.Default.SubtitleRelatedLinkArray);
}
