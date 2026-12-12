using System.Globalization;
using Pons.Tmdb.Serialization;

namespace Pons.Tmdb;

/// <summary>Query parameters for TMDB v3 requests.</summary>
/// <remarks>Values apply only to this catalog request.</remarks>
public sealed record TmdbMovieSearchQuery
{
    /// <summary>Gets query.</summary>
    public required string Query { get; init; }

    /// <summary>Gets include adult.</summary>
    public bool? IncludeAdult { get; init; }

    /// <summary>Gets language.</summary>
    public string? Language { get; init; }

    /// <summary>Gets primary release year.</summary>
    public string? PrimaryReleaseYear { get; init; }

    /// <summary>Gets page.</summary>
    public int? Page { get; init; }

    /// <summary>Gets region.</summary>
    public string? Region { get; init; }

    /// <summary>Gets year.</summary>
    public string? Year { get; init; }

    /// <summary>Gets whether to use the configured language when Language is omitted. Set false to leave language to the server.</summary>
    public bool UseDefaultLanguage { get; init; } = true;

    internal IReadOnlyList<KeyValuePair<string, string>> ToParameters(string? defaultLanguage)
    {
        var result = new List<KeyValuePair<string, string>>();
        if (Query is { } valueQuery)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueQuery, nameof(Query));
            result.Add(new("query", valueQuery));
        }
        else
        {
            throw new ArgumentException("Query: A required query parameter is missing.");
        }

        if (IncludeAdult is { } valueIncludeAdult)
        {
            result.Add(new("include_adult", valueIncludeAdult ? "true" : "false"));
        }

        if ((Language ?? (!UseDefaultLanguage || string.IsNullOrWhiteSpace(defaultLanguage) ? null : defaultLanguage)) is { } valueLanguage)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueLanguage, nameof(Language));
            result.Add(new("language", valueLanguage));
        }

        if (PrimaryReleaseYear is { } valuePrimaryReleaseYear)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valuePrimaryReleaseYear, nameof(PrimaryReleaseYear));
            result.Add(new("primary_release_year", valuePrimaryReleaseYear));
        }

        if (Page is { } valuePage)
        {
            TmdbRequestValidation.Page(valuePage, nameof(Page));
            result.Add(new("page", valuePage.ToString(CultureInfo.InvariantCulture)));
        }

        if (Region is { } valueRegion)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueRegion, nameof(Region));
            result.Add(new("region", valueRegion));
        }

        if (Year is { } valueYear)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueYear, nameof(Year));
            result.Add(new("year", valueYear));
        }

        return result;
    }
}
