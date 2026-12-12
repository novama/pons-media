using System.Globalization;
using System.Text;
using Pons.OpenSubtitles.Serialization;

namespace Pons.OpenSubtitles;

/// <summary>What to search with <c>GET /features</c>: a title, or an IMDb, TMDB or feature id.</summary>
public sealed class FeatureSearch
{
    /// <summary>Gets the title to search.</summary>
    public string? Query { get; init; }

    /// <summary>Gets the year, to narrow a title search.</summary>
    public int? Year { get; init; }

    /// <summary>Gets the kind to keep: <c>movie</c>, <c>tvshow</c> or <c>episode</c>; all when empty.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the IMDb id, as a number.</summary>
    public int? ImdbId { get; init; }

    /// <summary>Gets the TMDB id.</summary>
    public int? TmdbId { get; init; }

    /// <summary>Gets the OpenSubtitles feature id.</summary>
    public int? FeatureId { get; init; }

    /// <summary>Gets query matching: <c>start</c> (default), <c>word</c> or <c>exact</c>.</summary>
    public string? QueryMatch { get; init; }

    /// <summary>Gets whether to search original and alternative translated titles.</summary>
    public bool FullSearch { get; init; }

    /// <summary>Builds the query string, with the parameters in alphabetical order as the API asks.</summary>
    /// <exception cref="ArgumentException">There is nothing to search by.</exception>
    internal string ToQueryString()
    {
        if (string.IsNullOrWhiteSpace(Query) && ImdbId is null && TmdbId is null && FeatureId is null)
        {
            throw new ArgumentException("A feature search needs a query or an IMDb, TMDB or feature id.");
        }

        var parameters = new SortedDictionary<string, string>(StringComparer.Ordinal);
        QueryValidation.Positive(FeatureId, nameof(FeatureId));
        QueryValidation.Positive(ImdbId, nameof(ImdbId));
        QueryValidation.Positive(TmdbId, nameof(TmdbId));
        QueryValidation.Positive(Year, nameof(Year));
        if (QueryValidation.Choice(QueryMatch, nameof(QueryMatch), "start", "word", "exact") is { } match &&
            match != "start")
        {
            parameters["query_match"] = match;
        }

        if (FullSearch)
        {
            parameters["full_search"] = "true";
        }
        Add(parameters, "feature_id", FeatureId);
        Add(parameters, "imdb_id", ImdbId);
        Add(parameters, "tmdb_id", TmdbId);
        Add(parameters, "year", Year);
        if (!string.IsNullOrWhiteSpace(Query))
        {
            parameters["query"] = Query.Trim().ToLowerInvariant();
        }

        if (QueryValidation.Choice(string.IsNullOrWhiteSpace(Type) ? null : Type, nameof(Type),
            "movie", "tvshow", "episode") is { } type)
        {
            parameters["type"] = type;
        }

        var builder = new StringBuilder();
        foreach (var (name, value) in parameters)
        {
            builder.Append(builder.Length == 0 ? "" : "&").Append(name).Append('=').Append(Uri.EscapeDataString(value));
        }

        return builder.ToString();
    }

    private static void Add(SortedDictionary<string, string> parameters, string name, int? value)
    {
        if (value is { } number)
        {
            parameters[name] = number.ToString(CultureInfo.InvariantCulture);
        }
    }
}
