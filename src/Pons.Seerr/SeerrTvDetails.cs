using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Seerr;

/// <summary>Tv Details data reported by Seerr.</summary>
/// <remarks>Snapshots support concurrent reads; their collections are not deeply immutable.</remarks>
public sealed record SeerrTvDetails
{
    /// <summary>Gets the TMDb TV identifier.</summary>
    public int Id { get; init; }

    /// <summary>Gets the Name value reported by Seerr.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the OriginalName value reported by Seerr.</summary>
    public string? OriginalName { get; init; }

    /// <summary>Gets the Overview value reported by Seerr.</summary>
    public string? Overview { get; init; }

    /// <summary>Gets the FirstAirDate value reported by Seerr.</summary>
    public string? FirstAirDate { get; init; }

    /// <summary>Gets the LastAirDate value reported by Seerr.</summary>
    public string? LastAirDate { get; init; }

    /// <summary>Gets the PosterPath value reported by Seerr.</summary>
    public string? PosterPath { get; init; }

    /// <summary>Gets the BackdropPath value reported by Seerr.</summary>
    public string? BackdropPath { get; init; }

    /// <summary>Gets the Status value reported by Seerr.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the NumberOfEpisodes value reported by Seerr.</summary>
    public int? NumberOfEpisodes { get; init; }

    /// <summary>Gets the NumberOfSeasons value reported by Seerr.</summary>
    public int? NumberOfSeasons { get; init; }

    /// <summary>Gets the Genres value reported by Seerr.</summary>
    public IReadOnlyList<SeerrGenre> Genres { get => field ?? []; init; }

    /// <summary>Gets the Seasons value reported by Seerr.</summary>
    public IReadOnlyList<SeerrSeason> Seasons { get => field ?? []; init; }

    /// <summary>Gets the MediaInfo value reported by Seerr.</summary>
    public SeerrMediaInfo? MediaInfo { get; init; }

    /// <summary>Gets or sets additional provider fields; these can contain private server or user data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
