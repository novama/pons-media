using System.Text.Json.Serialization;

namespace Pons.Bazarr;

/// <summary>A LanguageProfileItem response from Bazarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record BazarrLanguageProfileItem
{
    /// <summary>Gets the Id value reported by Bazarr.</summary>
    public int Id { get; init; }

    /// <summary>Gets the Language value reported by Bazarr.</summary>
    public string? Language { get; init; }

    /// <summary>Gets the Hi value reported by Bazarr.</summary>
    public string? Hi { get; init; }

    /// <summary>Gets the Forced value reported by Bazarr.</summary>
    public string? Forced { get; init; }

    /// <summary>Gets the AudioExclude value reported by Bazarr.</summary>
    [JsonPropertyName("audio_exclude")]
    public string? AudioExclude { get; init; }

    /// <summary>Gets the AudioOnlyInclude value reported by Bazarr.</summary>
    [JsonPropertyName("audio_only_include")]
    public string? AudioOnlyInclude { get; init; }
}
