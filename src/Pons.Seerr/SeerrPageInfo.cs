using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Seerr;

/// <summary>Page Info data reported by Seerr.</summary>
/// <remarks>Snapshots support concurrent reads; their collections are not deeply immutable.</remarks>
public sealed record SeerrPageInfo
{
    /// <summary>Gets the Page value reported by Seerr.</summary>
    public int Page { get; init; }

    /// <summary>Gets the Pages value reported by Seerr.</summary>
    public int Pages { get; init; }

    /// <summary>Gets the total record count, not the current page size.</summary>
    public int Results { get; init; }

    /// <summary>Gets or sets additional provider fields; these can contain private server or user data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
