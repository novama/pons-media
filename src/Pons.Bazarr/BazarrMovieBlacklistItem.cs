using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Bazarr;

/// <summary>A movie subtitle explicitly blacklisted in Bazarr.</summary>
/// <remarks>Treat responses as snapshots; collections are not deeply immutable.</remarks>
public sealed record BazarrMovieBlacklistItem
{
    /// <summary>Gets the movie title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the Radarr movie identifier.</summary>
    public int RadarrId { get; init; }

    /// <summary>Gets the subtitle provider.</summary>
    public string? Provider { get; init; }

    /// <summary>Gets the provider subtitle identifier.</summary>
    [JsonPropertyName("subs_id")]
    public string? SubtitleId { get; init; }

    /// <summary>Gets the subtitle language and flags.</summary>
    public BazarrLanguage? Language { get; init; }

    /// <summary>Gets the server-formatted relative time.</summary>
    public string? Timestamp { get; init; }

    /// <summary>Gets the server-local, locale-formatted timestamp without guessing its timezone.</summary>
    [JsonPropertyName("parsed_timestamp")]
    public string? ParsedTimestamp { get; init; }

    /// <summary>Gets or sets additional provider response fields.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
