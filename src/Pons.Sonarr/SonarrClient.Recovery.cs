using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json.Serialization.Metadata;
using Pons.Http;
using Pons.Sonarr.Serialization;

namespace Pons.Sonarr;

public sealed partial class SonarrClient
{
    private Task<IReadOnlyList<SonarrSeries>> CoreGetSeriesByTvdbIdAsync(int tvdbId, CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tvdbId);
        return RequiredAsync(HttpApiUri.WithQuery("series", [new("tvdbId", Number(tvdbId))]),
            Metadata<IReadOnlyList<SonarrSeries>>(), token);
    }

    private Task CoreMarkHistoryItemFailedAsync(int historyId, CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(historyId);
        return MarkHistoryItemFailedCoreAsync(historyId, token);
    }

    private async Task MarkHistoryItemFailedCoreAsync(int historyId, CancellationToken token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post,
            new Uri(_baseAddress, $"api/v3/history/failed/{Number(historyId)}"));
        request.Headers.Add("X-Api-Key", _apiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token)
            .ConfigureAwait(false);
        // This endpoint acknowledges by status; an empty body and an empty JSON object are both valid.
        if (!response.IsSuccessStatusCode)
        {
            throw new SonarrException(response.StatusCode, "Sonarr returned HTTP " +
                ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture) + ".");
        }
    }

    private Task<SonarrCommand> CoreSearchEpisodesAsync(IReadOnlyList<int> episodeIds, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(episodeIds);
        var snapshot = episodeIds.ToArray();
        if (snapshot.Length == 0 || snapshot.Any(id => id <= 0) || snapshot.Distinct().Count() != snapshot.Length)
        {
            throw new ArgumentException("Select distinct positive identifiers.", nameof(episodeIds));
        }
        return SubmitSearchAsync(new SonarrSearchRequest { EpisodeIds = snapshot },
            SonarrJsonContext.Default.SonarrSearchRequest, "EpisodeSearch", token);
    }

    private Task<SonarrCommand> CoreSearchSeasonAsync(int seriesId, int seasonNumber, CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        ArgumentOutOfRangeException.ThrowIfNegative(seasonNumber);
        return SubmitSearchAsync(new SonarrSeasonSearchRequest { SeriesId = seriesId, SeasonNumber = seasonNumber },
            SonarrJsonContext.Default.SonarrSeasonSearchRequest, "SeasonSearch", token);
    }

    private async Task<SonarrCommand> SubmitSearchAsync<TRequest>(TRequest body,
        JsonTypeInfo<TRequest> requestMetadata, string expectedName,
        CancellationToken token)
    {
        var result = await SendMutationAsync(HttpMethod.Post, "command", body, requestMetadata,
            Metadata<SonarrCommand>(), token).ConfigureAwait(false);
        if (result.Id is not > 0 || !string.Equals(result.Name, expectedName, StringComparison.OrdinalIgnoreCase))
        {
            throw new SonarrException("Sonarr did not identify the submitted search; its outcome is unconfirmed.");
        }
        return result;
    }
}
