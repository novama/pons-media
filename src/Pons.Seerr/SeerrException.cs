using System.Net;

namespace Pons.Seerr;

/// <summary>The Seerr server returned an API error or an invalid response.</summary>
public sealed class SeerrException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="SeerrException" /> class.</summary>
    public SeerrException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SeerrException" /> class.</summary>
    /// <param name="message">The message.</param>
    public SeerrException(string message) : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SeerrException" /> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public SeerrException(string message, Exception innerException) : base(message, innerException)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SeerrException" /> class.</summary>
    /// <param name="statusCode">The HTTP status code of the response.</param>
    /// <param name="message">The message.</param>
    public SeerrException(HttpStatusCode statusCode, string message) : base(message) => StatusCode = statusCode;

    /// <summary>Gets the HTTP status code of the response, when there was one.</summary>
    public HttpStatusCode? StatusCode { get; }
}
