using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Seerr;

/// <summary>Media Season data reported by Seerr.</summary>
/// <remarks>Snapshots support concurrent reads; their collections are not deeply immutable.</remarks>
public sealed record SeerrMediaSeason
{
    /// <summary>Gets the Id value reported by Seerr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the SeasonNumber value reported by Seerr.</summary>
    public int SeasonNumber { get; init; }

    /// <summary>Gets the media availability code.</summary>
    public int Status { get; init; }

    /// <summary>Gets the Status4k value reported by Seerr.</summary>
    public int? Status4k { get; init; }

    /// <summary>Gets or sets additional provider fields; these can contain private server or user data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
