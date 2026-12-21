using System.Text.Json.Serialization;

namespace Pons.Omdb.Serialization;

internal sealed record OmdbSearchResponse
{
    public string? Response { get; init; }
    public string? Error { get; init; }
    public IReadOnlyList<OmdbSearchResult>? Search { get; init; }

    [JsonPropertyName("totalResults")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public int? TotalResults { get; init; }
}
