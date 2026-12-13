using Pons.Radarr.Serialization;

namespace Pons.Radarr;

public sealed partial class RadarrClient
{
    /// <inheritdoc />
    private Task<RadarrMovie> CoreSetMovieMonitoredAsync(int movieId, bool monitored, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movieId);
        return SetMovieMonitoredCoreAsync(movieId, monitored, cancellationToken);
    }

    /// <inheritdoc />
    private Task<IReadOnlyList<RadarrMovie>> CoreSetMoviesMonitoredAsync(IReadOnlyList<int> movieIds, bool monitored,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(movieIds);
        var ids = movieIds.ToArray();
        if (ids.Length == 0 || ids.Any(id => id <= 0) || ids.Distinct().Count() != ids.Length)
        {
            throw new ArgumentException("Supply a nonempty selection of distinct positive movie IDs.", nameof(movieIds));
        }
        return SetMoviesMonitoredCoreAsync(ids, monitored, cancellationToken);
    }

    private async Task<RadarrMovie> SetMovieMonitoredCoreAsync(int id, bool monitored, CancellationToken token) =>
        (await SetMoviesMonitoredCoreAsync([id], monitored, token).ConfigureAwait(false)).Single();

    private async Task<IReadOnlyList<RadarrMovie>> SetMoviesMonitoredCoreAsync(int[] ids, bool monitored, CancellationToken token)
    {
        // The pinned API has no movie-ID batch read. Check only the selected identities before the single write.
        foreach (var id in ids)
        {
            var before = await RequiredAsync($"movie/{Number(id)}", Metadata<RadarrMovie>(), token).ConfigureAwait(false);
            if (before.Id != id)
            {
                throw new RadarrException("Radarr did not identify a selected movie; no monitoring request was sent.");
            }
        }
        var movies = await SendMutationAsync(HttpMethod.Put, "movie/editor",
            new RadarrMonitoringRequest { MovieIds = ids, Monitored = monitored },
            RadarrJsonContext.Default.RadarrMonitoringRequest, Metadata<IReadOnlyList<RadarrMovie>>(), token)
            .ConfigureAwait(false);
        if (movies.Count != ids.Length || movies.Any(movie => movie is null) ||
            !movies.Select(movie => movie.Id).ToHashSet().SetEquals(ids) ||
            movies.Any(movie => movie.MonitoredState != monitored))
        {
            throw new RadarrException("Radarr did not confirm the selected movie monitoring states; its outcome is unconfirmed.");
        }
        return movies;
    }
}
