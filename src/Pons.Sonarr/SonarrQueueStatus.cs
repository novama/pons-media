using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Sonarr;

/// <summary>Server-reported queue counts and diagnostic flags.</summary>
/// <remarks>Treat responses as snapshots; collections are not deeply immutable.</remarks>
public sealed record SonarrQueueStatus
{
    /// <summary>Gets the resource identifier when supplied.</summary>
    public int Id { get; init; }

    /// <summary>Gets the reported total queue count.</summary>
    public int TotalCount { get; init; }

    /// <summary>Gets the reported recognized-media queue count.</summary>
    public int Count { get; init; }

    /// <summary>Gets the reported unknown-media queue count.</summary>
    public int UnknownCount { get; init; }

    /// <summary>Gets whether recognized queue entries have errors.</summary>
    public bool Errors { get; init; }

    /// <summary>Gets whether recognized queue entries have warnings.</summary>
    public bool Warnings { get; init; }

    /// <summary>Gets whether unknown queue entries have errors.</summary>
    public bool UnknownErrors { get; init; }

    /// <summary>Gets whether unknown queue entries have warnings.</summary>
    public bool UnknownWarnings { get; init; }

    /// <summary>Gets or sets additional provider response fields.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
