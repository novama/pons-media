using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Tmdb;

/// <summary>Department data returned by TMDB v3.</summary>
/// <remarks>Do not mutate collections while a request or concurrent reader uses this instance.</remarks>
public sealed record TmdbDepartment
{
    /// <summary>Gets the department value.</summary>
    [JsonPropertyName("department")]
    public string? Department { get; init; }

    /// <summary>Gets the jobs value.</summary>
    [JsonPropertyName("jobs")]
    public IReadOnlyList<string> Jobs { get => field ?? []; init; }

    /// <summary>Gets or sets response fields not represented by named properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
