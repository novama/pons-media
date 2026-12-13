using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Seerr;

/// <summary>Movie Details data reported by Seerr.</summary>
/// <remarks>Snapshots support concurrent reads; their collections are not deeply immutable.</remarks>
public sealed record SeerrMovieDetails
{
    /// <summary>Gets the TMDb movie identifier.</summary>
    public int Id { get; init; }

    /// <summary>Gets the Title value reported by Seerr.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the OriginalTitle value reported by Seerr.</summary>
    public string? OriginalTitle { get; init; }

    /// <summary>Gets the Overview value reported by Seerr.</summary>
    public string? Overview { get; init; }

    /// <summary>Gets the ImdbId value reported by Seerr.</summary>
    public string? ImdbId { get; init; }

    /// <summary>Gets the ReleaseDate value reported by Seerr.</summary>
    public string? ReleaseDate { get; init; }

    /// <summary>Gets the PosterPath value reported by Seerr.</summary>
    public string? PosterPath { get; init; }

    /// <summary>Gets the BackdropPath value reported by Seerr.</summary>
    public string? BackdropPath { get; init; }

    /// <summary>Gets the Runtime value reported by Seerr.</summary>
    public int? Runtime { get; init; }

    /// <summary>Gets the Status value reported by Seerr.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the VoteAverage value reported by Seerr.</summary>
    public double? VoteAverage { get; init; }

    /// <summary>Gets the Genres value reported by Seerr.</summary>
    public IReadOnlyList<SeerrGenre> Genres { get => field ?? []; init; }

    /// <summary>Gets the MediaInfo value reported by Seerr.</summary>
    public SeerrMediaInfo? MediaInfo { get; init; }

    /// <summary>Gets or sets additional provider fields; these can contain private server or user data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
