namespace Pons.Tmdb;

/// <summary>Query parameters for TMDB v3 requests.</summary>
/// <remarks>Values apply only to this catalog request.</remarks>
public sealed record TmdbAlternativeTitlesQuery
{
    /// <summary>Gets specify a ISO-3166-1 value to filter the results.</summary>
    public string? Country { get; init; }

    internal IReadOnlyList<KeyValuePair<string, string>> ToParameters(string? _)
    {
        var result = new List<KeyValuePair<string, string>>();
        if (Country is { } valueCountry)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueCountry, nameof(Country));
            result.Add(new("country", valueCountry));
        }

        return result;
    }
}
