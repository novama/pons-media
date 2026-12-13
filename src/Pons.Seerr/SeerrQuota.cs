using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Seerr;

/// <summary>Quota data reported by Seerr.</summary>
/// <remarks>Snapshots support concurrent reads; their collections are not deeply immutable.</remarks>
public sealed record SeerrQuota
{
    /// <summary>Gets the Days value reported by Seerr.</summary>
    public int? Days { get; init; }

    /// <summary>Gets the Limit value reported by Seerr.</summary>
    public int? Limit { get; init; }

    /// <summary>Gets the Used value reported by Seerr.</summary>
    public int? Used { get; init; }

    /// <summary>Gets the Remaining value reported by Seerr.</summary>
    public int? Remaining { get; init; }

    /// <summary>Gets the Restricted value reported by Seerr.</summary>
    public bool? Restricted { get; init; }

    /// <summary>Gets or sets additional provider fields; these can contain private server or user data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
