using System.Text.Json;
using System.Text.Json.Serialization;
namespace Pons.Tmdb;

/// <summary>A page of search results.</summary>
/// <typeparam name="T">The kind of result.</typeparam>
public sealed record TmdbPage<T>
{
    private readonly IReadOnlyList<T>? _results;

    /// <summary>Gets the page number, from 1.</summary>
    public int Page { get; init; }

    /// <summary>Gets the results of this page.</summary>
    public IReadOnlyList<T> Results
    {
        get => _results ?? [];
        init => _results = value;
    }

    /// <summary>Gets the number of pages.</summary>
    public int TotalPages { get; init; }

    /// <summary>Gets the number of results on every page.</summary>
    public int TotalResults { get; init; }


    /// <summary>Gets or sets additional response fields without losing provider data.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalData { get; set; } = new(StringComparer.Ordinal);
}
