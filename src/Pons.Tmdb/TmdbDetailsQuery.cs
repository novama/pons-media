namespace Pons.Tmdb;

/// <summary>Query parameters for TMDB v3 requests.</summary>
/// <remarks>Values apply only to this catalog request.</remarks>
public sealed record TmdbDetailsQuery
{
    /// <summary>Gets comma separated list of endpoints within this namespace, 20 items max.</summary>
    public string? AppendToResponse { get; init; }

    /// <summary>Gets language.</summary>
    public string? Language { get; init; }

    /// <summary>Gets whether to use the configured language when Language is omitted. Set false to leave language to the server.</summary>
    public bool UseDefaultLanguage { get; init; } = true;

    /// <summary>Gets the comma-separated image languages for appended images, including "null" for images without text.</summary>
    public string? IncludeImageLanguage { get; init; }

    internal IReadOnlyList<KeyValuePair<string, string>> ToParameters(string? defaultLanguage)
    {
        var result = new List<KeyValuePair<string, string>>();
        if (AppendToResponse is { } valueAppendToResponse)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueAppendToResponse, nameof(AppendToResponse));
            if (valueAppendToResponse.Split(',') is { } resources && (resources.Length > 20 || resources.Any(string.IsNullOrWhiteSpace)))
            {
                throw new ArgumentException("AppendToResponse: At most 20 appended resources are supported.");
            }
            result.Add(new("append_to_response", valueAppendToResponse));
        }

        if ((Language ?? (!UseDefaultLanguage || string.IsNullOrWhiteSpace(defaultLanguage) ? null : defaultLanguage)) is { } valueLanguage)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueLanguage, nameof(Language));
            result.Add(new("language", valueLanguage));
        }

        if (IncludeImageLanguage is { } imageLanguages)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(imageLanguages, nameof(IncludeImageLanguage));
            result.Add(new("include_image_language", imageLanguages));
        }

        return result;
    }
}
