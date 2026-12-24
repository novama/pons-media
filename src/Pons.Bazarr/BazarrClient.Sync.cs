using System.Globalization;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using Pons.Http;

namespace Pons.Bazarr;

public sealed partial class BazarrClient
{
    private static readonly HttpRequestOptionsKey<bool> LibrarySync = new("Pons.Bazarr.LibrarySync");
    private static readonly TimeSpan SyncTimeout = TimeSpan.FromSeconds(90);

    /// <inheritdoc />
    public Task SyncMovieAsync(int radarrId, CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SyncMovieAsync), (Client: this, radarrId, cancellationToken),
            static args => args.Client.CoreSyncMovieAsync(args.radarrId, args.cancellationToken), cancellationToken);

    /// <inheritdoc />
    public Task SyncSeriesAsync(int sonarrSeriesId, CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SyncSeriesAsync), (Client: this, sonarrSeriesId, cancellationToken),
            static args => args.Client.CoreSyncSeriesAsync(args.sonarrSeriesId, args.cancellationToken), cancellationToken);

    internal static void ConfigureSyncTimeout(HttpStandardResilienceOptions options)
    {
        options.AttemptTimeout.TimeoutGenerator = args => ValueTask.FromResult(
            IsLibrarySync(args.Context) ? SyncTimeout : options.AttemptTimeout.Timeout);
        options.TotalRequestTimeout.TimeoutGenerator = args => ValueTask.FromResult(
            IsLibrarySync(args.Context) ? SyncTimeout : options.TotalRequestTimeout.Timeout);
    }

    private static bool IsLibrarySync(ResilienceContext context) =>
        context.GetRequestMessage()?.Options.TryGetValue(LibrarySync, out var sync) == true && sync;

    private Task CoreSyncMovieAsync(int radarrId, CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(radarrId);
        return SyncAsync("movies", "radarrid", radarrId, token);
    }

    private Task CoreSyncSeriesAsync(int sonarrSeriesId, CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sonarrSeriesId);
        return SyncAsync("series", "seriesid", sonarrSeriesId, token);
    }

    private async Task SyncAsync(string endpoint, string idKey, int mediaId, CancellationToken token)
    {
        var path = HttpApiUri.WithQuery(endpoint, [new(idKey, Number(mediaId)), new("action", "sync")]);
        using var request = CreateRequest(HttpMethod.Patch, path);
        request.Options.Set(LibrarySync, true);
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token)
            .ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            throw new BazarrException(response.StatusCode, "Bazarr returned HTTP " +
                ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture) + ".");
        }
    }
}
