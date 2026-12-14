using Pons.Http;

namespace Pons.Sonarr;

public sealed partial class SonarrClient
{
    /// <inheritdoc />
    private Task<IReadOnlyList<SonarrEpisode>> CoreQueryEpisodesAsync(SonarrEpisodeQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var selectors = (query.SeriesId.HasValue ? 1 : 0) + (query.EpisodeIds.Count > 0 ? 1 : 0) +
            (query.EpisodeFileId.HasValue ? 1 : 0);
        if (selectors != 1)
        {
            throw new ArgumentException("Choose exactly one of SeriesId, EpisodeIds or EpisodeFileId.", nameof(query));
        }
        if (query.SeriesId is { } seriesId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId, nameof(query));
        }
        if (query.EpisodeFileId is { } fileId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(fileId, nameof(query));
        }
        if (query.SeasonNumber is { } season)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(season, nameof(query));
            if (!query.SeriesId.HasValue)
            {
                throw new ArgumentException("SeasonNumber requires SeriesId.", nameof(query));
            }
        }
        var values = new List<KeyValuePair<string, string?>>
        {
            new("seriesId", query.SeriesId is { } series ? Number(series) : null),
            new("seasonNumber", query.SeasonNumber is { } number ? Number(number) : null),
        };
        AddIds(values, "episodeIds", query.EpisodeIds, nameof(query));
        values.Add(new("episodeFileId", query.EpisodeFileId is { } file ? Number(file) : null));
        values.Add(new("includeSeries", Flag(query.IncludeSeries)));
        values.Add(new("includeEpisodeFile", Flag(query.IncludeEpisodeFile)));
        values.Add(new("includeImages", Flag(query.IncludeImages)));
        return RequiredAsync(HttpApiUri.WithQuery("episode", [.. values]),
            Metadata<IReadOnlyList<SonarrEpisode>>(), cancellationToken);
    }
}
