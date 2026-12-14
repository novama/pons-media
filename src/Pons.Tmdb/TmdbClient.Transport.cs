using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Pons.Http;
using Pons.Tmdb.Serialization;

namespace Pons.Tmdb;

public sealed partial class TmdbClient
{
    private async Task<T> GetV3Async<T>(string path, string endpoint,
        IReadOnlyList<KeyValuePair<string, string>> parameters,
        JsonTypeInfo<T> typeInfo, CancellationToken cancellationToken)
        where T : class
    {
        var query = TmdbRequestValidation.BuildQuery(parameters);
        if (query.Length > 0)
        {
            path += "?" + query;
        }

        using var request = new HttpRequestMessage(HttpMethod.Get,
            new Uri(HttpApiUri.WithTrailingSlash(_options.BaseAddress), path));
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.AccessToken);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead,
            cancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            int? apiStatusCode = null;
            try
            {
                using var error = await HttpResponseReader.ReadJsonAsync(response,
                    TmdbJsonContext.Default.JsonDocument, _options.ResponseBodyTimeout, cancellationToken)
                    .ConfigureAwait(false);
                if (error is not null)
                {
                    apiStatusCode = ReadApiStatusCode(error.RootElement);
                }
            }
            catch (JsonException)
            {
                // Proxies can return HTML or an empty error body; the HTTP failure still matters.
            }

            // Private request values must not appear in exception messages.
            throw new TmdbException(response.StatusCode, apiStatusCode,
                $"TMDB answered {(int)response.StatusCode} for 'GET {endpoint}'.");
        }

        try
        {
            using var document = await HttpResponseReader.ReadJsonAsync(response,
                TmdbJsonContext.Default.JsonDocument, _options.ResponseBodyTimeout, cancellationToken)
                .ConfigureAwait(false)
                ?? throw new TmdbException($"TMDB answered an empty body for '{endpoint}'.");
            cancellationToken.ThrowIfCancellationRequested();
            if (document.RootElement.ValueKind == JsonValueKind.Object &&
                document.RootElement.TryGetProperty("success", out var success) && success.ValueKind == JsonValueKind.False)
            {
                throw new TmdbException(response.StatusCode, ReadApiStatusCode(document.RootElement),
                    $"TMDB rejected '{endpoint}'.");
            }

            return document.RootElement.Deserialize(typeInfo)
                ?? throw new TmdbException($"TMDB answered a null value for '{endpoint}'.");
        }
        catch (JsonException e)
        {
            throw new TmdbException($"TMDB answered invalid JSON for '{endpoint}'.", e);
        }
    }

    private static int? ReadApiStatusCode(JsonElement root) =>
        root.ValueKind == JsonValueKind.Object && root.TryGetProperty("status_code", out var code) &&
        code.ValueKind == JsonValueKind.Number && code.TryGetInt32(out var value) ? value : null;
}
