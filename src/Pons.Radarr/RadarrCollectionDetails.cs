using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Radarr;

/// <summary>A collection known to the Radarr server and its movie membership.</summary>
/// <remarks>Treat responses as snapshots; collections are not deeply immutable.</remarks>
public sealed record RadarrCollectionDetails
{
    /// <summary>Gets the Radarr collection identifier.</summary>
    public int Id { get; init; }

    /// <summary>Gets the TMDb collection identifier, distinct from Id.</summary>
    public int TmdbId { get; init; }

    /// <summary>Gets the collection title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the server sorting title.</summary>
    public string? SortTitle { get; init; }

    /// <summary>Gets the collection overview.</summary>
    public string? Overview { get; init; }

    /// <summary>Gets collection artwork.</summary>
    public IReadOnlyList<RadarrImage> Images { get => field ?? []; init; }

    /// <summary>Gets the server monitoring state.</summary>
    public bool Monitored { get; init; }

    /// <summary>Gets the configured server-local root folder.</summary>
    public string? RootFolderPath { get; init; }

    /// <summary>Gets the configured quality profile identifier.</summary>
    public int QualityProfileId { get; init; }

    /// <summary>Gets the configured search-on-add setting; reading it does not start a search.</summary>
    public bool SearchOnAdd { get; init; }

    /// <summary>Gets the server availability rule, preserving future values.</summary>
    public string? MinimumAvailability { get; init; }

    /// <summary>Gets collection members, including movies absent from the library.</summary>
    public IReadOnlyList<RadarrCollectionMovie> Movies { get => field ?? []; init; }

    /// <summary>Gets the server count of members absent from the library and not excluded.</summary>
    public int MissingMovies { get; init; }

    /// <summary>Gets collection tag identifiers.</summary>
    public IReadOnlyList<int> Tags { get => field ?? []; init; }

    /// <summary>Gets or sets additional provider response fields.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
