using System.Globalization;
using Pons.Tmdb.Serialization;

namespace Pons.Tmdb;

/// <summary>Query parameters for TMDB v3 requests.</summary>
/// <remarks>Values apply only to this catalog request.</remarks>
public sealed record TmdbAiringTodayTvQuery
{
    /// <summary>Gets language.</summary>
    public string? Language { get; init; }

    /// <summary>Gets page.</summary>
    public int? Page { get; init; }

    /// <summary>Gets timezone.</summary>
    public string? Timezone { get; init; }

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

        if (Page is { } valuePage)
        {
            TmdbRequestValidation.Page(valuePage, nameof(Page));
            result.Add(new("page", valuePage.ToString(CultureInfo.InvariantCulture)));
        }

        if (Timezone is { } valueTimezone)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(valueTimezone, nameof(Timezone));
            result.Add(new("timezone", valueTimezone));
        }

        return result;
    }
}
