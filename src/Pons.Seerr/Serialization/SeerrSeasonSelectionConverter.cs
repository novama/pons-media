using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Seerr.Serialization;

internal sealed class SeerrSeasonSelectionConverter : JsonConverter<SeerrSeasonSelection>
{
    public override SeerrSeasonSelection Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String && reader.GetString() == "all")
        {
            return SeerrSeasonSelection.All;
        }
        if (reader.TokenType != JsonTokenType.StartArray)
        {
            throw new JsonException("Expected all or a season-number array.");
        }
        var seasons = new List<int>();
        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndArray)
            {
                try
                {
                    return SeerrSeasonSelection.FromSeasons(seasons);
                }
                catch (ArgumentException error)
                {
                    throw new JsonException("Invalid season selection.", error);
                }
            }
            if (reader.TokenType != JsonTokenType.Number || !reader.TryGetInt32(out var number))
            {
                throw new JsonException("Expected an integer season number.");
            }
            seasons.Add(number);
        }
        throw new JsonException("Incomplete season selection.");
    }

    public override void Write(Utf8JsonWriter writer, SeerrSeasonSelection value, JsonSerializerOptions options)
    {
        if (value.IsAll)
        {
            writer.WriteStringValue("all");
            return;
        }
        writer.WriteStartArray();
        foreach (var season in value.Seasons)
        {
            writer.WriteNumberValue(season);
        }
        writer.WriteEndArray();
    }
}
