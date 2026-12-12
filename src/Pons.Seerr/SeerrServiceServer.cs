using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Seerr;

/// <summary>Service Server data reported by Seerr.</summary>
/// <remarks>Snapshots support concurrent reads; their collections are not deeply immutable.</remarks>
public sealed record SeerrServiceServer
{
    /// <summary>Gets the zero-based Seerr service identifier.</summary>
    public int Id { get; init; }

    /// <summary>Gets the Name value reported by Seerr.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the Is4k value reported by Seerr.</summary>
    public bool Is4k { get; init; }

    /// <summary>Gets the IsDefault value reported by Seerr.</summary>
    public bool IsDefault { get; init; }

    /// <summary>Gets the ActiveDirectory value reported by Seerr.</summary>
    public string? ActiveDirectory { get; init; }

    /// <summary>Gets the ActiveProfileId value reported by Seerr.</summary>
    public int? ActiveProfileId { get; init; }

    /// <summary>Gets the ActiveAnimeProfileId value reported by Seerr.</summary>
    public int? ActiveAnimeProfileId { get; init; }

    /// <summary>Gets the ActiveAnimeDirectory value reported by Seerr.</summary>
    public string? ActiveAnimeDirectory { get; init; }

    /// <summary>Gets the ActiveLanguageProfileId value reported by Seerr.</summary>
    public int? ActiveLanguageProfileId { get; init; }

    /// <summary>Gets the ActiveAnimeLanguageProfileId value reported by Seerr.</summary>
    public int? ActiveAnimeLanguageProfileId { get; init; }

    /// <summary>Gets the ActiveTags value reported by Seerr.</summary>
    public IReadOnlyList<int> ActiveTags { get => field ?? []; init; }

    /// <summary>Gets or sets additional provider fields; these can contain private server or user data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
