using System.Globalization;
using Pons.Tmdb.Serialization;

namespace Pons.Tmdb;

/// <summary>Query parameters for TMDB v3 requests.</summary>
/// <remarks>Values apply only to this catalog request.</remarks>
public sealed record TmdbTvSearchQuery
{
    /// <summary>Gets query.</summary>
    public required string Query { get; init; }

    /// <summary>Gets Search only the first air date. Valid values are: 1000..9999.</summary>
    public int? FirstAirDateYear { get; init; }

    /// <summary>Gets include adult.</summary>
    public bool? IncludeAdult { get; init; }

    /// <summary>Gets language.</summary>
    public string? Language { get; init; }

    /// <summary>Gets page.</summary>
    public int? Page { get; init; }

    /// <summary>Gets Search the first air date and all episode air dates. Valid values are: 1000..9999.</summary>
    public int? Year { get; init; }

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

        if (FirstAirDateYear is { } valueFirstAirDateYear)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(valueFirstAirDateYear, 1000, nameof(FirstAirDateYear));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(valueFirstAirDateYear, 9999, nameof(FirstAirDateYear));

            result.Add(new("first_air_date_year", valueFirstAirDateYear.ToString(CultureInfo.InvariantCulture)));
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

        if (Page is { } valuePage)
        {
            TmdbRequestValidation.Page(valuePage, nameof(Page));
            result.Add(new("page", valuePage.ToString(CultureInfo.InvariantCulture)));
        }

        if (Year is { } valueYear)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(valueYear, 1000, nameof(Year));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(valueYear, 9999, nameof(Year));

            result.Add(new("year", valueYear.ToString(CultureInfo.InvariantCulture)));
        }

        return result;
    }
}
