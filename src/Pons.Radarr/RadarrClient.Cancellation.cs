using System.Globalization;
using System.Net.Http.Headers;

namespace Pons.Radarr;

public sealed partial class RadarrClient
{
    /// <inheritdoc />
    private Task CoreCancelQueuedCommandAsync(int commandId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(commandId);
        return CancelQueuedCommandCoreAsync(commandId, cancellationToken);
    }

    private async Task CancelQueuedCommandCoreAsync(int id, CancellationToken token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Delete, new Uri(_baseAddress, $"api/v3/command/{Number(id)}"));
        request.Headers.Add("X-Api-Key", _apiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token)
            .ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            throw new RadarrException(response.StatusCode, "Radarr returned HTTP " +
                ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture) + ".");
        }
    }
}
