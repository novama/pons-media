using Pons.Http;

namespace Pons.Bazarr;

public sealed partial class BazarrClient
{
    /// <inheritdoc />
    public Task<BazarrHistoryStatistics> GetHistoryStatisticsAsync(BazarrHistoryStatisticsQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        query ??= new BazarrHistoryStatisticsQuery();
        if (query.TimeFrame is { } frame && frame is not ("week" or "month" or "trimester" or "year"))
        {
            throw new ArgumentException("TimeFrame must be week, month, trimester or year.", nameof(query));
        }

        foreach (var value in new[] { query.Action, query.Provider, query.Language })
        {
            if (value is not null && string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Statistic filters must be nonempty when supplied.", nameof(query));
            }
        }

        return RequiredAsync(HttpApiUri.WithQuery("history/stats",
            [new("timeFrame", query.TimeFrame), new("action", query.Action),
             new("provider", query.Provider), new("language", query.Language)]),
            Metadata<BazarrHistoryStatistics>(), cancellationToken);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<BazarrLanguage>> GetLanguagesAsync(bool? history = null,
        CancellationToken cancellationToken = default) =>
        RequiredAsync(HttpApiUri.WithQuery("system/languages", [new("history", Flag(history))]),
            Metadata<IReadOnlyList<BazarrLanguage>>(), cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<BazarrTag>> GetMovieTagsAsync(CancellationToken cancellationToken = default) =>
        ReadEnvelopeAsync<IReadOnlyList<BazarrTag>>("movies/tags", cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<BazarrTag>> GetSeriesTagsAsync(CancellationToken cancellationToken = default) =>
        ReadEnvelopeAsync<IReadOnlyList<BazarrTag>>("series/tags", cancellationToken);
}
