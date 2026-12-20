using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json.Serialization.Metadata;
using Pons.Http;
using Pons.Radarr.Serialization;

namespace Pons.Radarr;

public sealed partial class RadarrClient
{
    private Task<IReadOnlyList<RadarrMovie>> CoreGetMoviesByTmdbIdAsync(int tmdbId, CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tmdbId);
        return RequiredAsync(HttpApiUri.WithQuery("movie", [new("tmdbId", Number(tmdbId))]),
            Metadata<IReadOnlyList<RadarrMovie>>(), token);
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
            throw new RadarrException(response.StatusCode, "Radarr returned HTTP " +
                ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture) + ".");
        }
    }

    private Task<RadarrCommand> CoreSearchMoviesAsync(IReadOnlyList<int> movieIds, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(movieIds);
        var snapshot = movieIds.ToArray();
        if (snapshot.Length == 0 || snapshot.Any(id => id <= 0) || snapshot.Distinct().Count() != snapshot.Length)
        {
            throw new ArgumentException("Select distinct positive identifiers.", nameof(movieIds));
        }
        return SubmitSearchAsync(new RadarrSearchRequest { MovieIds = snapshot },
            RadarrJsonContext.Default.RadarrSearchRequest, "MoviesSearch", token);
    }

    private async Task<RadarrCommand> SubmitSearchAsync<TRequest>(TRequest body,
        JsonTypeInfo<TRequest> requestMetadata, string expectedName,
        CancellationToken token)
    {
        var result = await SendMutationAsync(HttpMethod.Post, "command", body, requestMetadata,
            Metadata<RadarrCommand>(), token).ConfigureAwait(false);
        if (result.Id is not > 0 || !string.Equals(result.Name, expectedName, StringComparison.OrdinalIgnoreCase))
        {
            throw new RadarrException("Radarr did not identify the submitted search; its outcome is unconfirmed.");
        }
        return result;
    }
}
