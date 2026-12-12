namespace Pons.Tmdb;

/// <summary>Query parameters for TMDB v3 requests.</summary>
/// <remarks>Values apply only to this catalog request.</remarks>
public sealed record TmdbMovieWatchProviderListQuery
{
    /// <summary>Gets language.</summary>
    public string? Language { get; init; }

    /// <summary>Gets watch region.</summary>
    public string? WatchRegion { get; init; }

    /// <summary>Gets whether to use the configured language when Language is omitted. Set false to leave language to the server.</summary>
    public bool UseDefaultLanguage { get; init; } = true;

    internal IReadOnlyList<KeyValuePair<string, string>> ToParameters(string? defaultLanguage)
    {
        var result = new List<KeyValuePair<string, string>>();
        if ((Language ?? (!UseDefaultLanguage || string.IsNullOrWhiteSpace(defaultLanguage) ? null : defaultLanguage)) is { } valueLanguage)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueLanguage, nameof(Language));
            result.Add(new("language", valueLanguage));
        }

        if (WatchRegion is { } valueWatchRegion)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueWatchRegion, nameof(WatchRegion));
            result.Add(new("watch_region", valueWatchRegion));
        }

        return result;
    }
}
