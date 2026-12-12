using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Bazarr;

/// <summary>An episode subtitle explicitly blacklisted in Bazarr.</summary>
/// <remarks>Treat responses as snapshots; collections are not deeply immutable.</remarks>
public sealed record BazarrEpisodeBlacklistItem
{
    /// <summary>Gets the series title.</summary>
    public string? SeriesTitle { get; init; }

    /// <summary>Gets the episode title.</summary>
    public string? EpisodeTitle { get; init; }

    /// <summary>Gets the Sonarr series identifier; this response does not provide an episode identifier.</summary>
    public int SonarrSeriesId { get; init; }

    /// <summary>Gets the server-formatted season/episode label.</summary>
    [JsonPropertyName("episode_number")]
    public string? EpisodeNumber { get; init; }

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
