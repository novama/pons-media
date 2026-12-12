using System.Text.Json.Serialization;

namespace Pons.Bazarr;

/// <summary>A Subtitle response from Bazarr. Unknown fields are ignored.</summary>
/// <remarks>Treat responses as snapshots; their collections are not deeply immutable.</remarks>
public sealed record BazarrSubtitle
{
    /// <summary>Gets the Id value reported by Bazarr.</summary>
    public int? Id { get; init; }

    /// <summary>Gets the Name value reported by Bazarr.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the Code2 value reported by Bazarr.</summary>
    public string? Code2 { get; init; }

    /// <summary>Gets the Code3 value reported by Bazarr.</summary>
    public string? Code3 { get; init; }

    /// <summary>Gets the Path value reported by Bazarr.</summary>
    public string? Path { get; init; }

    /// <summary>Gets the Forced value reported by Bazarr.</summary>
    public bool Forced { get; init; }

    /// <summary>Gets the Hi value reported by Bazarr.</summary>
    public bool Hi { get; init; }

    /// <summary>Gets the FileSize value reported by Bazarr.</summary>
    [JsonPropertyName("file_size")]
    public long? FileSize { get; init; }

    /// <summary>Gets the EmbeddedTrackId value reported by Bazarr.</summary>
    [JsonPropertyName("embedded_track_id")]
    public int? EmbeddedTrackId { get; init; }
}
