using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Seerr;

/// <summary>User data reported by Seerr.</summary>
/// <remarks>Snapshots support concurrent reads; their collections are not deeply immutable.</remarks>
public sealed record SeerrUser
{
    /// <summary>Gets the Id value reported by Seerr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the Email value reported by Seerr.</summary>
    public string? Email { get; init; }

    /// <summary>Gets the Username value reported by Seerr.</summary>
    public string? Username { get; init; }

    /// <summary>Gets the DisplayName value reported by Seerr.</summary>
    public string? DisplayName { get; init; }

    /// <summary>Gets the UserType value reported by Seerr.</summary>
    public int? UserType { get; init; }

    /// <summary>Gets the Permissions value reported by Seerr.</summary>
    public long? Permissions { get; init; }

    /// <summary>Gets the Avatar value reported by Seerr.</summary>
    public string? Avatar { get; init; }

    /// <summary>Gets the CreatedAt value reported by Seerr.</summary>
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>Gets the UpdatedAt value reported by Seerr.</summary>
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>Gets the RequestCount value reported by Seerr.</summary>
    public int? RequestCount { get; init; }

    /// <summary>Gets or sets additional provider fields; these can contain private server or user data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
