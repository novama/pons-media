using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Seerr;

/// <summary>Service Details data reported by Seerr.</summary>
/// <remarks>Snapshots support concurrent reads; their collections are not deeply immutable.</remarks>
public sealed record SeerrServiceDetails
{
    /// <summary>Gets the Server value reported by Seerr.</summary>
    public SeerrServiceServer? Server { get; init; }

    /// <summary>Gets the Profiles value reported by Seerr.</summary>
    public IReadOnlyList<SeerrServiceProfile> Profiles { get => field ?? []; init; }

    /// <summary>Gets the LanguageProfiles value reported by Seerr.</summary>
    public IReadOnlyList<SeerrServiceProfile> LanguageProfiles { get => field ?? []; init; }

    /// <summary>Gets the RootFolders value reported by Seerr.</summary>
    public IReadOnlyList<SeerrRootFolder> RootFolders { get => field ?? []; init; }

    /// <summary>Gets the Tags value reported by Seerr.</summary>
    public IReadOnlyList<SeerrServiceTag> Tags { get => field ?? []; init; }

    /// <summary>Gets or sets additional provider fields; these can contain private server or user data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
