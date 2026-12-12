using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Seerr;

/// <summary>Media Result data reported by Seerr.</summary>
/// <remarks>Snapshots support concurrent reads; their collections are not deeply immutable.</remarks>
public sealed record SeerrMediaResult
{
    /// <summary>Gets the TMDb catalog identifier.</summary>
    public int Id { get; init; }

    /// <summary>Gets the MediaType value reported by Seerr.</summary>
    public string? MediaType { get; init; }

    /// <summary>Gets the Title value reported by Seerr.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the Name value reported by Seerr.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the OriginalTitle value reported by Seerr.</summary>
    public string? OriginalTitle { get; init; }

    /// <summary>Gets the OriginalName value reported by Seerr.</summary>
    public string? OriginalName { get; init; }

    /// <summary>Gets the Overview value reported by Seerr.</summary>
    public string? Overview { get; init; }

    /// <summary>Gets the PosterPath value reported by Seerr.</summary>
    public string? PosterPath { get; init; }

    /// <summary>Gets the BackdropPath value reported by Seerr.</summary>
    public string? BackdropPath { get; init; }

    /// <summary>Gets the ProfilePath value reported by Seerr.</summary>
    public string? ProfilePath { get; init; }

    /// <summary>Gets the ReleaseDate value reported by Seerr.</summary>
    public string? ReleaseDate { get; init; }

    /// <summary>Gets the FirstAirDate value reported by Seerr.</summary>
    public string? FirstAirDate { get; init; }

    /// <summary>Gets the OriginalLanguage value reported by Seerr.</summary>
    public string? OriginalLanguage { get; init; }

    /// <summary>Gets the VoteAverage value reported by Seerr.</summary>
    public double? VoteAverage { get; init; }

    /// <summary>Gets the VoteCount value reported by Seerr.</summary>
    public long? VoteCount { get; init; }

    /// <summary>Gets the Popularity value reported by Seerr.</summary>
    public double? Popularity { get; init; }

    /// <summary>Gets the GenreIds value reported by Seerr.</summary>
    public IReadOnlyList<int> GenreIds { get => field ?? []; init; }

    /// <summary>Gets the KnownFor value reported by Seerr.</summary>
    public IReadOnlyList<SeerrMediaResult> KnownFor { get => field ?? []; init; }

    /// <summary>Gets the MediaInfo value reported by Seerr.</summary>
    public SeerrMediaInfo? MediaInfo { get; init; }

    /// <summary>Gets or sets additional provider fields; these can contain private server or user data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
