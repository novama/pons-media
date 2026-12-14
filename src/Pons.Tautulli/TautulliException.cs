using System.Net;

namespace Pons.Tautulli;

/// <summary>The Tautulli server returned an API error or an invalid response.</summary>
public sealed class TautulliException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="TautulliException" /> class.</summary>
    public TautulliException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="TautulliException" /> class.</summary>
    /// <param name="message">The message.</param>
    public TautulliException(string message) : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="TautulliException" /> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public TautulliException(string message, Exception innerException) : base(message, innerException)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="TautulliException" /> class.</summary>
    /// <param name="statusCode">The HTTP status code of the response.</param>
    /// <param name="message">The message.</param>
    public TautulliException(HttpStatusCode statusCode, string message) : base(message) => StatusCode = statusCode;

    /// <summary>Gets the HTTP status code of the response, when there was one.</summary>
    public HttpStatusCode? StatusCode { get; }

    // HTTP 200 can carry either an explicit API refusal or an incomplete envelope.
    internal bool IsInvalidResponse { get; init; }
}
