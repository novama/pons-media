using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.OpenSubtitles;

/// <summary>The current state of an asynchronous AI operation; polling is explicit.</summary>
/// <remarks>Collections and upload buffers must not be modified while an operation uses them.</remarks>
public sealed record AiJob
{
    /// <summary>Gets the job identifier.</summary>
    public string? CorrelationId { get; init; }

    /// <summary>Gets the provider state, such as CREATED, PENDING, COMPLETED, ERROR or TIMEOUT.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the result when available.</summary>
    public AiJobResult? Data { get; init; }

    /// <summary>Gets the provider error details, whose schema is unspecified.</summary>
    public JsonElement? Errors { get; init; }

    /// <summary>Gets additional top-level fields without losing provider data.</summary>
    // A setter is required for extension data with source-generated deserialization of init-only models.
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);

}
