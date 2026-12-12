namespace Pons.Tmdb.Serialization;

internal static class TmdbRequestValidation
{
    internal static void PathSegment(string value, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, name);
        if (value is "." or ".." || value.IndexOfAny(['/', '\\']) >= 0 || value.Any(char.IsControl))
        {
            throw new ArgumentException("Supply one nonempty path segment without control characters.", name);
        }
    }

    internal static void Page(int value, string name)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, name);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 500, name);
    }

    internal static void Choice(string value, string name, params ReadOnlySpan<string> choices)
    {
        foreach (var choice in choices)
        {
            if (string.Equals(value, choice, StringComparison.Ordinal))
            {
                return;
            }
        }

        throw new ArgumentException("The value is not supported by this operation.", name);
    }

    internal static void Finite(double value, string name)
    {
        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(name, "A finite number is required.");
        }
    }

    internal static void DateRange(DateOnly? start, DateOnly? end)
    {
        if (start is { } from && end is { } to && (to < from || to.DayNumber - from.DayNumber > 14))
        {
            throw new ArgumentException("A change range must be ordered and at most 14 days long.");
        }
    }

    internal static string BuildQuery(IEnumerable<KeyValuePair<string, string>> query) =>
        string.Join('&', query.OrderBy(p => p.Key, StringComparer.Ordinal)
            .Select(p => Uri.EscapeDataString(p.Key) + "=" + Uri.EscapeDataString(p.Value)));
}
