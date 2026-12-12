namespace Pons.OpenSubtitles;

/// <summary>Filters a discovery list; omitted values use the server defaults.</summary>
/// <remarks>Collections and upload buffers must not be modified while an operation uses them.</remarks>
public sealed record SubtitleDiscoveryQuery
{
    /// <summary>Gets one language code, or <c>all</c>.</summary>
    public string? Language { get; init; }

    /// <summary>Gets <c>movie</c> or <c>tvshow</c>.</summary>
    public string? Type { get; init; }

    internal string ToQueryString()
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        if (Language is not null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(Language);
            if (Language.Contains(',', StringComparison.Ordinal))
            {
                throw new ArgumentException("Discovery accepts one language per request.", nameof(Language));
            }

            values["language"] = Language.Trim().ToLowerInvariant();
        }

        if (Serialization.QueryValidation.Choice(Type, nameof(Type), "movie", "tvshow") is { } type)
        {
            values["type"] = type;
        }

        return Serialization.QueryValidation.Build(values);
    }
}
