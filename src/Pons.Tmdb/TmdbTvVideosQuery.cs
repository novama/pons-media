namespace Pons.Tmdb;

/// <summary>Query parameters for TMDB v3 requests.</summary>
/// <remarks>Values apply only to this catalog request.</remarks>
public sealed record TmdbTvVideosQuery
{
    /// <summary>Gets filter the list results by language, supports more than one value by using a comma.</summary>
    public string? IncludeVideoLanguage { get; init; }

    /// <summary>Gets language.</summary>
    public string? Language { get; init; }

    /// <summary>Gets whether to use the configured language when Language is omitted. Set false to leave language to the server.</summary>
    public bool UseDefaultLanguage { get; init; } = true;

    internal IReadOnlyList<KeyValuePair<string, string>> ToParameters(string? defaultLanguage)
    {
        var result = new List<KeyValuePair<string, string>>();
        if (IncludeVideoLanguage is { } valueIncludeVideoLanguage)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueIncludeVideoLanguage, nameof(IncludeVideoLanguage));
            result.Add(new("include_video_language", valueIncludeVideoLanguage));
        }

        if ((Language ?? (!UseDefaultLanguage || string.IsNullOrWhiteSpace(defaultLanguage) ? null : defaultLanguage)) is { } valueLanguage)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueLanguage, nameof(Language));
            result.Add(new("language", valueLanguage));
        }

        return result;
    }
}
