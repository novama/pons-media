namespace Pons.Tmdb;

/// <summary>Query parameters for TMDB v3 requests.</summary>
/// <remarks>Values apply only to this catalog request.</remarks>
public sealed record TmdbImagesQuery
{
    /// <summary>Gets specify a comma separated list of ISO-639-1 values to query, for example: `en-US,null`.</summary>
    public string? IncludeImageLanguage { get; init; }

    /// <summary>Gets language.</summary>
    public string? Language { get; init; }

    /// <summary>Gets whether to use the configured language when Language is omitted. Set false to leave language to the server.</summary>
    public bool UseDefaultLanguage { get; init; } = true;

    internal IReadOnlyList<KeyValuePair<string, string>> ToParameters(string? defaultLanguage)
    {
        var result = new List<KeyValuePair<string, string>>();
        if (IncludeImageLanguage is { } valueIncludeImageLanguage)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueIncludeImageLanguage, nameof(IncludeImageLanguage));
            result.Add(new("include_image_language", valueIncludeImageLanguage));
        }

        if ((Language ?? (!UseDefaultLanguage || string.IsNullOrWhiteSpace(defaultLanguage) ? null : defaultLanguage)) is { } valueLanguage)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueLanguage, nameof(Language));
            result.Add(new("language", valueLanguage));
        }

        return result;
    }
}
