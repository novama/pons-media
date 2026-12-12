using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pons.Seerr;

/// <summary>A materialized Seerr result page.</summary>
/// <remarks>Collections are not deeply immutable. Concurrent changes can affect subsequent pages.</remarks>
public sealed record SeerrCatalogPage
{
    /// <summary>Gets the returned page number.</summary>
    public int Page { get; init; }

    /// <summary>Gets the total page count.</summary>
    public int TotalPages { get; init; }

    /// <summary>Gets the total result count.</summary>
    public int TotalResults { get; init; }

    /// <summary>Gets the returned records; missing/null lists are empty.</summary>
    public IReadOnlyList<SeerrMediaResult> Results { get => field ?? []; init; }

    /// <summary>Gets or sets additional provider response fields.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
