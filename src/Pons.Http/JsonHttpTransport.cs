using System.Text.Json.Serialization.Metadata;

namespace Pons.Http;

/// <summary>Sends requests through an injected HTTP pipeline and reads successful JSON responses.</summary>
/// <remarks>
/// Instances are thread-safe when the supplied HttpClient is used safely. The caller owns the client and request;
/// this transport disposes each response. Authentication, retries, error semantics and DTOs belong to the caller.
/// </remarks>
public sealed class JsonHttpTransport
{
    private readonly HttpClient _httpClient;

    /// <summary>Initializes a transport using the supplied factory-managed HTTP client.</summary>
    /// <param name="httpClient">The HTTP client whose configured pipeline sends the requests.</param>
    public JsonHttpTransport(HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        _httpClient = httpClient;
    }

    /// <summary>Sends a request and reads JSON on success; failures return their status without interpreting the body.</summary>
    /// <typeparam name="T">The response type.</typeparam>
    /// <param name="request">The request, owned by the caller.</param>
    /// <param name="typeInfo">Source-generated JSON metadata.</param>
    /// <param name="responseBodyTimeout">The response-body deadline.</param>
    /// <param name="cancellationToken">Cancels the request or body read.</param>
    /// <returns>The status and successful value.</returns>
    public Task<HttpApiResponse<T>> SendAsync<T>(HttpRequestMessage request, JsonTypeInfo<T> typeInfo,
        TimeSpan responseBodyTimeout, CancellationToken cancellationToken = default) where T : class
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(typeInfo);
        if (!HttpApiValidation.IsValidTimeout(responseBodyTimeout))
        {
            throw new ArgumentOutOfRangeException(nameof(responseBodyTimeout));
        }

        return SendCoreAsync(request, typeInfo, responseBodyTimeout, cancellationToken);
    }

    private async Task<HttpApiResponse<T>> SendCoreAsync<T>(HttpRequestMessage request, JsonTypeInfo<T> typeInfo,
        TimeSpan responseBodyTimeout, CancellationToken cancellationToken) where T : class
    {
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead,
            cancellationToken).ConfigureAwait(false);
        var value = response.IsSuccessStatusCode
            ? await HttpResponseReader.ReadJsonAsync(response, typeInfo, responseBodyTimeout, cancellationToken)
                .ConfigureAwait(false)
            : null;
        return new HttpApiResponse<T>(response.StatusCode, value);
    }
}
