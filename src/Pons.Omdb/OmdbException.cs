using System.Net;

namespace Pons.Omdb;

/// <summary>OMDb rejected a request or returned an invalid response; provider text is not copied into messages.</summary>
public sealed class OmdbException : Exception
{
    /// <summary>Creates an API exception.</summary>
    public OmdbException() { }

    /// <summary>Creates an API exception with a safe message.</summary>
    /// <param name="message">The message.</param>
    public OmdbException(string message) : base(message) { }

    /// <summary>Creates an API exception with an underlying cause.</summary>
    /// <param name="message">The safe message.</param>
    /// <param name="innerException">The cause.</param>
    public OmdbException(string message, Exception innerException) : base(message, innerException) { }

    /// <summary>Creates an API exception with an HTTP status.</summary>
    /// <param name="statusCode">The received status.</param>
    /// <param name="message">The safe message.</param>
    public OmdbException(HttpStatusCode statusCode, string message) : base(message) => StatusCode = statusCode;

    internal OmdbException(HttpStatusCode statusCode, string message, string errorCode) : this(statusCode, message) =>
        ErrorCode = errorCode;

    /// <summary>Gets the HTTP status, including successful HTTP statuses carrying a provider-level rejection.</summary>
    public HttpStatusCode? StatusCode { get; }

    /// <summary>Gets a bounded client code: AuthenticationFailed, QuotaExceeded, SearchTooBroad or ProviderError.</summary>
    /// <remarks>Recognized authentication and quota rejections can carry a non-success HTTP status.
    /// Null means no safe provider code could be assigned.</remarks>
    public string? ErrorCode { get; }
}
