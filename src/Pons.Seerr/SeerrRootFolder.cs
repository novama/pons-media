using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Seerr;

/// <summary>Root Folder data reported by Seerr.</summary>
/// <remarks>Snapshots support concurrent reads; their collections are not deeply immutable.</remarks>
public sealed record SeerrRootFolder
{
    /// <summary>Gets the Id value reported by Seerr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the Path value reported by Seerr.</summary>
    public string? Path { get; init; }

    /// <summary>Gets the FreeSpace value reported by Seerr.</summary>
    public long? FreeSpace { get; init; }

    /// <summary>Gets the TotalSpace value reported by Seerr.</summary>
    public long? TotalSpace { get; init; }

    /// <summary>Gets or sets additional provider fields; these can contain private server or user data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
