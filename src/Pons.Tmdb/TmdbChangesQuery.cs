using System.Globalization;
using Pons.Tmdb.Serialization;

namespace Pons.Tmdb;

/// <summary>Query parameters for TMDB v3 requests.</summary>
/// <remarks>Values apply only to this catalog request.</remarks>
public sealed record TmdbChangesQuery
{
    /// <summary>Gets end date.</summary>
    public DateOnly? EndDate { get; init; }

    /// <summary>Gets page.</summary>
    public int? Page { get; init; }

    /// <summary>Gets start date.</summary>
    public DateOnly? StartDate { get; init; }

    internal IReadOnlyList<KeyValuePair<string, string>> ToParameters(string? _)
    {
        var result = new List<KeyValuePair<string, string>>();
        if (EndDate is { } valueEndDate)
        {
            result.Add(new("end_date", valueEndDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        }

        if (Page is { } valuePage)
        {
            TmdbRequestValidation.Page(valuePage, nameof(Page));
            result.Add(new("page", valuePage.ToString(CultureInfo.InvariantCulture)));
        }

        if (StartDate is { } valueStartDate)
        {
            result.Add(new("start_date", valueStartDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        }

        TmdbRequestValidation.DateRange(StartDate, EndDate);
        return result;
    }
}
