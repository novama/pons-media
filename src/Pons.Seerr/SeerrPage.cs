using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Seerr;

/// <summary>A materialized Seerr result page.</summary>
/// <typeparam name="T">The provider response record type.</typeparam>
/// <remarks>Collections are not deeply immutable. Concurrent changes can affect subsequent pages.</remarks>
public sealed record SeerrPage<T>
{
    /// <summary>Gets the provider page metadata when supplied.</summary>
    public SeerrPageInfo? PageInfo { get; init; }

    /// <summary>Gets the returned records; missing/null lists are empty.</summary>
    public IReadOnlyList<T> Results { get => field ?? []; init; }

    /// <summary>Gets or sets additional provider response fields.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
