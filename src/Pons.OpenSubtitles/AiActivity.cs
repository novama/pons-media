using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.OpenSubtitles;

/// <summary>A recent translation or transcription activity.</summary>
/// <remarks>Collections and upload buffers must not be modified while an operation uses them.</remarks>
public sealed record AiActivity
{
    /// <summary>Gets the activity id.</summary>
    public int Id { get; init; }

    /// <summary>Gets the provider activity type number.</summary>
    public int Type { get; init; }

    /// <summary>Gets the credits charged.</summary>
    public decimal Credits { get; init; }

    /// <summary>Gets the timestamp as Unix seconds.</summary>
    public long Time { get; init; }

    /// <summary>Gets the activity type name.</summary>
    public string? TypeName { get; init; }

    /// <summary>Gets the provider-formatted timestamp.</summary>
    public string? TimeStr { get; init; }

    /// <summary>Gets additional provider-specific details.</summary>
    // A setter is required for extension data with source-generated deserialization of init-only models.
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);

}
