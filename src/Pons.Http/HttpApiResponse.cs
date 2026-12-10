using System.Net;

namespace Pons.Http;

/// <summary>An immutable HTTP result whose status can be interpreted by a service-specific client.</summary>
/// <typeparam name="T">The deserialized successful response body.</typeparam>
public sealed class HttpApiResponse<T> where T : class
{
    internal HttpApiResponse(HttpStatusCode statusCode, T? value)
    {
        StatusCode = statusCode;
        Value = value;
    }

    /// <summary>Gets the server's HTTP status code.</summary>
    public HttpStatusCode StatusCode { get; }

    /// <summary>Gets the successful response body, or null for a refusal or JSON null.</summary>
    public T? Value { get; }

    /// <summary>Gets whether the status is in the successful 200–299 range.</summary>
    public bool IsSuccessStatusCode => (int)StatusCode is >= 200 and <= 299;
}
