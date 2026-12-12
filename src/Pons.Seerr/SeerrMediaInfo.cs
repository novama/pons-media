using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Seerr;

/// <summary>Media Info data reported by Seerr.</summary>
/// <remarks>Snapshots support concurrent reads; their collections are not deeply immutable.</remarks>
public sealed record SeerrMediaInfo
{
    /// <summary>Gets the Seerr media identifier, distinct from TmdbId.</summary>
    public int Id { get; init; }

    /// <summary>Gets the TmdbId value reported by Seerr.</summary>
    public int TmdbId { get; init; }

    /// <summary>Gets the TvdbId value reported by Seerr.</summary>
    public int? TvdbId { get; init; }

    /// <summary>Gets the MediaType value reported by Seerr.</summary>
    public string? MediaType { get; init; }

    /// <summary>Gets the standard availability code; future codes are preserved.</summary>
    public int Status { get; init; }

    /// <summary>Gets the separate 4K availability code.</summary>
    public int? Status4k { get; init; }

    /// <summary>Gets the CreatedAt value reported by Seerr.</summary>
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>Gets the UpdatedAt value reported by Seerr.</summary>
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>Gets the Requests value reported by Seerr.</summary>
    public IReadOnlyList<SeerrMediaRequest> Requests { get => field ?? []; init; }

    /// <summary>Gets the Seasons value reported by Seerr.</summary>
    public IReadOnlyList<SeerrMediaSeason> Seasons { get => field ?? []; init; }

    /// <summary>Gets or sets additional provider fields; these can contain private server or user data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
