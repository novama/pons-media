using System.Globalization;
using Pons.Tmdb.Serialization;

namespace Pons.Tmdb;

/// <summary>Query parameters for TMDB v3 requests.</summary>
/// <remarks>Values apply only to this catalog request.</remarks>
public sealed record TmdbPaginationQuery
{
    /// <summary>Gets page.</summary>
    public int? Page { get; init; }

    internal IReadOnlyList<KeyValuePair<string, string>> ToParameters(string? _)
    {
        var result = new List<KeyValuePair<string, string>>();
        if (Page is { } valuePage)
        {
            TmdbRequestValidation.Page(valuePage, nameof(Page));
            result.Add(new("page", valuePage.ToString(CultureInfo.InvariantCulture)));
        }

        return result;
    }
}
