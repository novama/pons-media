using System.Text.Json;
using Pons.Sonarr.Serialization;

namespace Pons.Sonarr;

public sealed partial class SonarrClient
{
    /// <inheritdoc />
    public Task<SonarrSeries> SetSeriesMonitoredAsync(int seriesId, bool monitored,
        CancellationToken cancellationToken = default) =>
        _diagnostics.RunAsync(nameof(SetSeriesMonitoredAsync), (Client: this, seriesId, monitored, cancellationToken),
            static args => args.Client.CoreSetSeriesMonitoredAsync(args.seriesId, args.monitored, args.cancellationToken),
            cancellationToken);

    private async Task<SonarrSeries> CoreSetSeriesMonitoredAsync(int seriesId, bool monitored, CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        var before = await RequiredAsync($"series/{Number(seriesId)}", Metadata<SonarrSeries>(), token).ConfigureAwait(false);
        if (before.Id != seriesId)
        {
            throw new SonarrException("Sonarr did not identify the selected series; no monitoring request was sent.");
        }

        IReadOnlyList<SonarrSeries> result;
        try
        {
            result = await SendMutationAsync(HttpMethod.Put, "series/editor",
                new SonarrSeriesMonitoringRequest([seriesId], monitored),
                SonarrJsonContext.Default.SonarrSeriesMonitoringRequest, Metadata<IReadOnlyList<SonarrSeries>>(), token)
                .ConfigureAwait(false);
        }
        catch (SonarrException error) when (error.InnerException is JsonException)
        {
            throw new SonarrException("Sonarr returned invalid mutation JSON; its outcome is unconfirmed.");
        }
        if (result.Count != 1 || result[0] is not { } series || series.Id != seriesId || series.MonitoredState != monitored)
        {
            throw new SonarrException("Sonarr did not confirm the selected series monitoring state; its outcome is unconfirmed.");
        }
        return series;
    }
}
