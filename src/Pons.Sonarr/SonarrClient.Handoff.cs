using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Pons.Http;
using Pons.Sonarr.Serialization;

namespace Pons.Sonarr;

public sealed partial class SonarrClient
{
    /// <inheritdoc />
    private async Task<IReadOnlyList<SonarrCommand>> CoreGetCommandsAsync(CancellationToken cancellationToken = default)
    {
        var commands = await RequiredAsync("command", Metadata<IReadOnlyList<SonarrCommand>>(), cancellationToken)
            .ConfigureAwait(false);
        if (commands.Any(command => command is null))
        {
            throw new SonarrException("Sonarr returned an invalid command entry.");
        }
        return commands;
    }

    /// <inheritdoc />
    private Task<SonarrCommand?> CoreGetCommandAsync(int commandId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(commandId);
        return GetAsync($"command/{Number(commandId)}", Metadata<SonarrCommand>(), true, cancellationToken);
    }

    /// <inheritdoc />
    private Task<SonarrCommand> CoreRescanSeriesAsync(int seriesId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seriesId);
        return RescanCoreAsync(seriesId, cancellationToken);
    }

    private async Task<SonarrCommand> RescanCoreAsync(int id, CancellationToken token)
    {
        var result = await SendMutationAsync(HttpMethod.Post, "command", new SonarrRescanRequest { SeriesId = id },
            SonarrJsonContext.Default.SonarrRescanRequest, Metadata<SonarrCommand>(), token).ConfigureAwait(false);
        if (result.Id is not > 0 || !string.Equals(result.Name, "RescanSeries", StringComparison.OrdinalIgnoreCase))
        {
            throw new SonarrException("Sonarr did not identify the submitted rescan; its outcome is unconfirmed.");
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
                throw new SonarrException(response.StatusCode, "Sonarr returned HTTP " +
                    ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture) + ".");
            }
            return response.Value ?? throw new SonarrException("Sonarr answered without a mutation result; its outcome is unconfirmed.");
        }
        catch (JsonException error)
        {
            if (isMediaAddition)
            {
                throw new SonarrException("Sonarr returned invalid mutation JSON; its outcome is unconfirmed.");
            }
            throw new SonarrException("Sonarr returned invalid mutation JSON; its outcome is unconfirmed.", error);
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
            throw new SonarrException(response.StatusCode, "Sonarr rejected the add request (HTTP 400).", code);
        }
        if (!response.IsSuccessStatusCode)
        {
            throw new SonarrException(response.StatusCode, "Sonarr returned HTTP " +
                ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture) + ".");
        }
        return await HttpResponseReader.ReadJsonAsync(response, metadata, _bodyTimeout, token).ConfigureAwait(false)
            ?? throw new SonarrException("Sonarr answered without an added item; its outcome is unconfirmed.");
    }

    private async Task<string?> ReadAddValidationCodeAsync(HttpResponseMessage response, CancellationToken token)
    {
        try
        {
            var bytes = await HttpResponseReader.ReadBytesAsync(response, 8192, _bodyTimeout, token).ConfigureAwait(false);
            var errors = JsonSerializer.Deserialize(bytes, Metadata<SonarrAddValidationError[]>()) ?? [];
            if (errors.Any(error => error is not null &&
                string.Equals(error.PropertyName, "TvdbId", StringComparison.OrdinalIgnoreCase) &&
                (string.Equals(error.ErrorCode, "SeriesExistsValidator", StringComparison.Ordinal) ||
                 string.Equals(error.ErrorMessage, "This series has already been added", StringComparison.Ordinal))))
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
