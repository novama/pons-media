using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Seerr;

/// <summary>System Status data reported by Seerr.</summary>
/// <remarks>Snapshots support concurrent reads; their collections are not deeply immutable.</remarks>
public sealed record SeerrSystemStatus
{
    /// <summary>Gets the Version value reported by Seerr.</summary>
    public string? Version { get; init; }

    /// <summary>Gets the CommitTag value reported by Seerr.</summary>
    public string? CommitTag { get; init; }

    /// <summary>Gets the UpdateAvailable value reported by Seerr.</summary>
    public bool? UpdateAvailable { get; init; }

    /// <summary>Gets the CommitsBehind value reported by Seerr.</summary>
    public int? CommitsBehind { get; init; }

    /// <summary>Gets the RestartRequired value reported by Seerr.</summary>
    public bool? RestartRequired { get; init; }

    /// <summary>Gets or sets additional provider fields; these can contain private server or user data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
