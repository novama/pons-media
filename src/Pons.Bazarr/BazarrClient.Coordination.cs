using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using Pons.Bazarr.Serialization;

namespace Pons.Bazarr;

public sealed partial class BazarrClient
{
    /// <inheritdoc />
    private async Task<IReadOnlyList<BazarrScheduledTask>> CoreGetScheduledTasksAsync(CancellationToken cancellationToken = default)
    {
        var tasks = await ReadEnvelopeAsync<IReadOnlyList<BazarrScheduledTask>>("system/tasks", cancellationToken)
            .ConfigureAwait(false);
        if (tasks.Any(task => task is null))
        {
            throw new BazarrException("Bazarr returned an invalid scheduler task entry.");
        }
        return tasks;
    }

    /// <inheritdoc />
    private async Task<BazarrCoordinationSettings> CoreGetCoordinationSettingsAsync(CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(_baseAddress, "api/system/settings"));
        request.Headers.Add("X-Api-Key", _apiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        try
        {
            // Deserialize directly into a whitelist. Never retain the secret-bearing settings document.
            var response = await _transport.SendAsync(request, BazarrJsonContext.Default.BazarrCoordinationWire,
                _bodyTimeout, cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                throw new BazarrException(response.StatusCode, "Bazarr returned HTTP " +
                    ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture) + ".");
            }
            var settings = response.Value ?? throw new BazarrException("Bazarr answered without coordination settings.");
            return new BazarrCoordinationSettings
            {
                UseRadarr = settings.General?.UseRadarr,
                UseSonarr = settings.General?.UseSonarr,
                DownloadOnlyMonitoredMovies = settings.Radarr?.OnlyMonitored,
                DownloadOnlyMonitoredEpisodes = settings.Sonarr?.OnlyMonitored,
                SyncOnlyMonitoredMovies = settings.Radarr?.SyncOnlyMonitoredMovies,
                SyncOnlyMonitoredSeries = settings.Sonarr?.SyncOnlyMonitoredSeries,
                SyncOnlyMonitoredEpisodes = settings.Sonarr?.SyncOnlyMonitoredEpisodes,
            };
        }
        catch (JsonException)
        {
            // Even parser paths can expose secret field names in this particular response.
            throw new BazarrException("Bazarr returned invalid coordination settings.");
        }
    }
}
