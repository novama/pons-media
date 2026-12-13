using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Seerr;

/// <summary>Media Request data reported by Seerr.</summary>
/// <remarks>Snapshots support concurrent reads; their collections are not deeply immutable.</remarks>
public sealed record SeerrMediaRequest
{
    /// <summary>Gets the Seerr request identifier.</summary>
    public int Id { get; init; }

    /// <summary>Gets the request state code, distinct from media availability.</summary>
    public int Status { get; init; }

    /// <summary>Gets the Type value reported by Seerr.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the Media value reported by Seerr.</summary>
    public SeerrMediaInfo? Media { get; init; }

    /// <summary>Gets the CreatedAt value reported by Seerr.</summary>
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>Gets the UpdatedAt value reported by Seerr.</summary>
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>Gets the RequestedBy value reported by Seerr.</summary>
    public SeerrUser? RequestedBy { get; init; }

    /// <summary>Gets the upstream user object, string or null without guessing its shape.</summary>
    public JsonElement? ModifiedBy { get; init; }

    /// <summary>Gets the Is4k value reported by Seerr.</summary>
    public bool Is4k { get; init; }

    /// <summary>Gets the ServerId value reported by Seerr.</summary>
    public int? ServerId { get; init; }

    /// <summary>Gets the ProfileId value reported by Seerr.</summary>
    public int? ProfileId { get; init; }

    /// <summary>Gets the RootFolder value reported by Seerr.</summary>
    public string? RootFolder { get; init; }

    /// <summary>Gets the IgnoreQuota value reported by Seerr.</summary>
    public bool? IgnoreQuota { get; init; }

    /// <summary>Gets the Seasons value reported by Seerr.</summary>
    public IReadOnlyList<SeerrRequestSeason> Seasons { get => field ?? []; init; }

    /// <summary>Gets or sets additional provider fields; these can contain private server or user data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
