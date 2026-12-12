using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Seerr;

/// <summary>Season data reported by Seerr.</summary>
/// <remarks>Snapshots support concurrent reads; their collections are not deeply immutable.</remarks>
public sealed record SeerrSeason
{
    /// <summary>Gets the Id value reported by Seerr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the SeasonNumber value reported by Seerr.</summary>
    public int SeasonNumber { get; init; }

    /// <summary>Gets the Name value reported by Seerr.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the Overview value reported by Seerr.</summary>
    public string? Overview { get; init; }

    /// <summary>Gets the AirDate value reported by Seerr.</summary>
    public string? AirDate { get; init; }

    /// <summary>Gets the PosterPath value reported by Seerr.</summary>
    public string? PosterPath { get; init; }

    /// <summary>Gets the EpisodeCount value reported by Seerr.</summary>
    public int? EpisodeCount { get; init; }

    /// <summary>Gets the Episodes value reported by Seerr.</summary>
    public IReadOnlyList<SeerrEpisode> Episodes { get => field ?? []; init; }

    /// <summary>Gets or sets additional provider fields; these can contain private server or user data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
