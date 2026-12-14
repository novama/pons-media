using Pons.Sonarr.Serialization;

namespace Pons.Sonarr;

public sealed partial class SonarrClient
{
    /// <inheritdoc />
    private Task<IReadOnlyList<SonarrEpisode>> CoreSetEpisodesMonitoredAsync(IReadOnlyList<int> episodeIds, bool monitored,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(episodeIds);
        var ids = episodeIds.ToArray();
        if (ids.Length == 0 || ids.Any(id => id <= 0) || ids.Distinct().Count() != ids.Length)
        {
            throw new ArgumentException("Supply a nonempty selection of distinct positive episode IDs.", nameof(episodeIds));
        }
        return SetEpisodesMonitoredCoreAsync(ids, monitored, cancellationToken);
    }

    private async Task<IReadOnlyList<SonarrEpisode>> SetEpisodesMonitoredCoreAsync(int[] ids, bool monitored,
        CancellationToken token)
    {
        var before = await CoreQueryEpisodesAsync(new SonarrEpisodeQuery { EpisodeIds = ids }, token).ConfigureAwait(false);
        if (!MatchesSelection(before, ids))
        {
            throw new SonarrException("Sonarr did not return the exact episode selection; no monitoring request was sent.");
        }
        var after = await SendMutationAsync(HttpMethod.Put, "episode/monitor",
            new SonarrMonitoringRequest { EpisodeIds = ids, Monitored = monitored },
            SonarrJsonContext.Default.SonarrMonitoringRequest, Metadata<IReadOnlyList<SonarrEpisode>>(), token)
            .ConfigureAwait(false);
        if (!MatchesSelection(after, ids) || after.Any(item => !item.HasMonitoredValue || item.Monitored != monitored))
        {
            throw new SonarrException("Sonarr did not confirm the selected episode monitoring states; its outcome is unconfirmed.");
        }
        return after;
    }

    private static bool MatchesSelection(IReadOnlyList<SonarrEpisode> episodes, int[] ids) =>
        episodes.Count == ids.Length && episodes.All(episode => episode is not null) &&
        episodes.Select(episode => episode.Id).ToHashSet().SetEquals(ids);
}
