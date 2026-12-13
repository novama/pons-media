using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Seerr;

/// <summary>User Quota data reported by Seerr.</summary>
/// <remarks>Snapshots support concurrent reads; their collections are not deeply immutable.</remarks>
public sealed record SeerrUserQuota
{
    /// <summary>Gets the Movie value reported by Seerr.</summary>
    public SeerrQuota? Movie { get; init; }

    /// <summary>Gets the Tv value reported by Seerr.</summary>
    public SeerrQuota? Tv { get; init; }

    /// <summary>Gets or sets additional provider fields; these can contain private server or user data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
