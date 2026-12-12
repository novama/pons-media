using System.Globalization;

namespace Pons.OpenSubtitles.Serialization;

internal static class QueryValidation
{
    internal static void Positive(int? value, string name)
    {
        if (value is { } number)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(number, name);
        }
    }

    internal static string? Choice(string? value, string name, params ReadOnlySpan<string> choices)
    {
        if (value is null)
        {
            return null;
        }

        var normalized = value.Trim().ToLowerInvariant();
        foreach (var choice in choices)
        {
            if (string.Equals(normalized, choice, StringComparison.Ordinal))
            {
                return normalized;
            }
        }

        throw new ArgumentException("The value is not supported by this endpoint.", name);
    }

    internal static string Build(IEnumerable<KeyValuePair<string, string>> values) =>
        string.Join('&', values.OrderBy(p => p.Key, StringComparer.Ordinal)
            .Select(p => p.Key + "=" + Uri.EscapeDataString(p.Value)));

    internal static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    internal static void FileName(string value)
        => PathSegment(value, nameof(value));

    internal static void PathSegment(string value, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, name);
        if (value is "." or ".." || value.IndexOfAny(['/', '\\']) >= 0 || value.Any(char.IsControl))
        {
            throw new ArgumentException("Supply one path segment without separators or control characters.", name);
        }
    }
}
