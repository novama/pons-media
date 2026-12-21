using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Pons.Http;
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
        CancellationToken token, bool isMediaAddition = false) where TResponse : class
    {
        using var request = new HttpRequestMessage(method, new Uri(_baseAddress, "api/v3/" + endpoint));
        request.Headers.Add("X-Api-Key", _apiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Content = JsonContent.Create(body, requestMetadata);
        try
        {
            if (isMediaAddition)
            {
                return await SendAddMediaAsync(request, responseMetadata, token).ConfigureAwait(false);
            }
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
            if (isMediaAddition)
            {
                throw new RadarrException("Radarr returned invalid mutation JSON; its outcome is unconfirmed.");
            }
            throw new RadarrException("Radarr returned invalid mutation JSON; its outcome is unconfirmed.", error);
        }
    }

    private async Task<T> SendAddMediaAsync<T>(HttpRequestMessage request, JsonTypeInfo<T> metadata,
        CancellationToken token) where T : class
    {
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token)
            .ConfigureAwait(false);
        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            var code = await ReadAddValidationCodeAsync(response, token).ConfigureAwait(false);
            throw new RadarrException(response.StatusCode, "Radarr rejected the add request (HTTP 400).", code);
        }
        if (!response.IsSuccessStatusCode)
        {
            throw new RadarrException(response.StatusCode, "Radarr returned HTTP " +
                ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture) + ".");
        }
        return await HttpResponseReader.ReadJsonAsync(response, metadata, _bodyTimeout, token).ConfigureAwait(false)
            ?? throw new RadarrException("Radarr answered without an added item; its outcome is unconfirmed.");
    }

    private async Task<string?> ReadAddValidationCodeAsync(HttpResponseMessage response, CancellationToken token)
    {
        try
        {
            var bytes = await HttpResponseReader.ReadBytesAsync(response, 8192, _bodyTimeout, token).ConfigureAwait(false);
            var errors = JsonSerializer.Deserialize(bytes, Metadata<RadarrAddValidationError[]>()) ?? [];
            if (errors.Any(error => error is not null &&
                string.Equals(error.PropertyName, "TmdbId", StringComparison.OrdinalIgnoreCase) &&
                (string.Equals(error.ErrorCode, "MovieExistsValidator", StringComparison.Ordinal) ||
                 string.Equals(error.ErrorMessage, "This movie has already been added", StringComparison.Ordinal))))
            {
                return "AlreadyAdded";
            }
            return errors.Any(error => string.Equals(error?.PropertyName, "RootFolderPath", StringComparison.OrdinalIgnoreCase))
                ? "InvalidRootFolder" : null;
        }
        catch (Exception error) when (error is JsonException or IOException or HttpRequestException)
        {
            return null;
        }
    }
}
