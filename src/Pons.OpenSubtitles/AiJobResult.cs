using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.OpenSubtitles;

/// <summary>AI output and billing details; unspecified reports remain available as JSON.</summary>
/// <remarks>Collections and upload buffers must not be modified while an operation uses them.</remarks>
public sealed record AiJobResult
{
    /// <summary>Gets the processed media id.</summary>
    public int? Id { get; init; }

    /// <summary>Gets the output file name.</summary>
    public string? FileName { get; init; }

    /// <summary>Gets the authenticated result address.</summary>
    public Uri? Url { get; init; }

    /// <summary>Gets the billed character count.</summary>
    public long? CharactersCount { get; init; }

    /// <summary>Gets the media duration used for billing.</summary>
    public double? SecondsCount { get; init; }

    /// <summary>Gets the billing rate.</summary>
    public decimal? UnitPrice { get; init; }

    /// <summary>Gets the total credits charged.</summary>
    public decimal? TotalPrice { get; init; }

    /// <summary>Gets the remaining credits.</summary>
    public decimal? CreditsLeft { get; init; }

    /// <summary>Gets the completion time as Unix seconds.</summary>
    public long? EndTime { get; init; }

    /// <summary>Gets the completion timestamp as Unix seconds.</summary>
    public long? Complete { get; init; }

    /// <summary>Gets processing duration in seconds.</summary>
    public double? Duration { get; init; }

    /// <summary>Gets the detected language, for detection jobs.</summary>
    public DetectedLanguage? Language { get; init; }

    /// <summary>Gets the translation quality report, including its <c>valid</c> verdict.</summary>
    public JsonElement? Quality { get; init; }

    /// <summary>Gets the advisory readability report.</summary>
    public JsonElement? Readability { get; init; }

    /// <summary>Gets credits refunded for a failed quality check.</summary>
    public decimal? QualityRefund { get; init; }

    /// <summary>Gets provider-specific job parameters.</summary>
    public JsonElement? Task { get; init; }

    /// <summary>Gets fields not yet described by the provider contract.</summary>
    // A setter is required for extension data with source-generated deserialization of init-only models.
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);

}
