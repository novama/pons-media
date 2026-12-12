using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Seerr;

/// <summary>Request Counts data reported by Seerr.</summary>
/// <remarks>Snapshots support concurrent reads; their collections are not deeply immutable.</remarks>
public sealed record SeerrRequestCounts
{
    /// <summary>Gets the Total value reported by Seerr.</summary>
    public int Total { get; init; }

    /// <summary>Gets the Movie value reported by Seerr.</summary>
    public int Movie { get; init; }

    /// <summary>Gets the Tv value reported by Seerr.</summary>
    public int Tv { get; init; }

    /// <summary>Gets the Pending value reported by Seerr.</summary>
    public int Pending { get; init; }

    /// <summary>Gets the Approved value reported by Seerr.</summary>
    public int Approved { get; init; }

    /// <summary>Gets the Declined value reported by Seerr.</summary>
    public int Declined { get; init; }

    /// <summary>Gets the Processing value reported by Seerr.</summary>
    public int Processing { get; init; }

    /// <summary>Gets the Available value reported by Seerr.</summary>
    public int Available { get; init; }

    /// <summary>Gets the Completed value reported by Seerr.</summary>
    public int Completed { get; init; }

    /// <summary>Gets or sets additional provider fields; these can contain private server or user data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
