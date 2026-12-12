using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Radarr;

/// <summary>A collection member identified by TMDb, whether or not it exists in the library.</summary>
/// <remarks>Treat responses as snapshots; collections are not deeply immutable.</remarks>
public sealed record RadarrCollectionMovie
{
    /// <summary>Gets the TMDb movie identifier; this is not a Radarr library identifier.</summary>
    public int TmdbId { get; init; }

    /// <summary>Gets the IMDb identifier.</summary>
    public string? ImdbId { get; init; }

    /// <summary>Gets the movie title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the normalized title.</summary>
    public string? CleanTitle { get; init; }

    /// <summary>Gets the sorting title.</summary>
    public string? SortTitle { get; init; }

    /// <summary>Gets the server release status, preserving future values.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the overview.</summary>
    public string? Overview { get; init; }

    /// <summary>Gets the reported runtime in minutes.</summary>
    public int Runtime { get; init; }

    /// <summary>Gets the release year.</summary>
    public int Year { get; init; }

    /// <summary>Gets movie artwork.</summary>
    public IReadOnlyList<RadarrImage> Images { get => field ?? []; init; }

    /// <summary>Gets movie genres.</summary>
    public IReadOnlyList<string> Genres { get => field ?? []; init; }

    /// <summary>Gets the server-computed folder name.</summary>
    public string? Folder { get; init; }

    /// <summary>Gets whether the movie exists in the Radarr library.</summary>
    public bool IsExisting { get; init; }

    /// <summary>Gets whether the movie is excluded by the server.</summary>
    public bool IsExcluded { get; init; }

    /// <summary>Gets source-keyed rating data as reported by Radarr.</summary>
    public JsonElement? Ratings { get; init; }

    /// <summary>Gets or sets additional provider response fields.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
