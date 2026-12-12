using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Change Item data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbChangeItem
{
    /// <summary>Gets the id value.</summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>Gets the action value.</summary>
    [JsonPropertyName("action")]
    public string? Action { get; init; }

    /// <summary>Gets the time value.</summary>
    [JsonPropertyName("time")]
    public string? Time { get; init; }

    /// <summary>Gets the iso 639 1 value.</summary>
    [JsonPropertyName("iso_639_1")]
    public string? Iso6391 { get; init; }

    /// <summary>Gets the iso 3166 1 value.</summary>
    [JsonPropertyName("iso_3166_1")]
    public string? Iso31661 { get; init; }

    /// <summary>Gets the value value.</summary>
    [JsonPropertyName("value")]
    public JsonElement? Value { get; init; }

    /// <summary>Gets the original value value.</summary>
    [JsonPropertyName("original_value")]
    public JsonElement? OriginalValue { get; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
