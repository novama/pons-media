using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Pons.Radarr.Serialization;

namespace Pons.Radarr;

public sealed partial class RadarrClient
{
    /// <inheritdoc />
    private async Task<IReadOnlyList<RadarrCommand>> CoreGetCommandsAsync(CancellationToken cancellationToken = default)
    {
        var commands = await RequiredAsync("command", Metadata<IReadOnlyList<RadarrCommand>>(), cancellationToken)
            .ConfigureAwait(false);
        if (commands.Any(command => command is null))
        {
            throw new RadarrException("Radarr returned an invalid command entry.");
        }
        return commands;
    }

    /// <inheritdoc />
    private Task<RadarrCommand?> CoreGetCommandAsync(int commandId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(commandId);
        return GetAsync($"command/{Number(commandId)}", Metadata<RadarrCommand>(), true, cancellationToken);
    }

    /// <inheritdoc />
    private Task<RadarrCommand> CoreRescanMovieAsync(int movieId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movieId);
        return RescanCoreAsync(movieId, cancellationToken);
    }

    private async Task<RadarrCommand> RescanCoreAsync(int id, CancellationToken token)
    {
        var result = await SendMutationAsync(HttpMethod.Post, "command", new RadarrRescanRequest { MovieId = id },
            RadarrJsonContext.Default.RadarrRescanRequest, Metadata<RadarrCommand>(), token).ConfigureAwait(false);
        if (result.Id is not > 0 || !string.Equals(result.Name, "RescanMovie", StringComparison.OrdinalIgnoreCase))
        {
            throw new RadarrException("Radarr did not identify the submitted rescan; its outcome is unconfirmed.");
        }
        return result;
    }

    private async Task<TResponse> SendMutationAsync<TRequest, TResponse>(HttpMethod method, string endpoint,
        TRequest body, JsonTypeInfo<TRequest> requestMetadata, JsonTypeInfo<TResponse> responseMetadata,
        CancellationToken token) where TResponse : class
    {
        using var request = new HttpRequestMessage(method, new Uri(_baseAddress, "api/v3/" + endpoint));
        request.Headers.Add("X-Api-Key", _apiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Content = JsonContent.Create(body, requestMetadata);
        try
        {
            var response = await _transport.SendAsync(request, responseMetadata, _bodyTimeout, token).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                throw new RadarrException(response.StatusCode, "Radarr returned HTTP " +
                    ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture) + ".");
            }
            return response.Value ?? throw new RadarrException("Radarr answered without a mutation result; its outcome is unconfirmed.");
        }
        catch (JsonException error)
        {
            throw new RadarrException("Radarr returned invalid mutation JSON; its outcome is unconfirmed.", error);
        }
    }
}
