using System.Net;

namespace Pons.Plex;

/// <summary>The Plex Media Server answered with an error, or with a body that could not be read.</summary>
public sealed class PlexException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="PlexException" /> class.</summary>
    public PlexException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PlexException" /> class.</summary>
    /// <param name="message">The message.</param>
    public PlexException(string message) : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PlexException" /> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public PlexException(string message, Exception innerException) : base(message, innerException)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PlexException" /> class.</summary>
    /// <param name="statusCode">The HTTP status code of the response.</param>
    /// <param name="message">The message.</param>
    public PlexException(HttpStatusCode statusCode, string message) : base(message) => StatusCode = statusCode;

    /// <summary>Gets the HTTP status code of the response, when there was one.</summary>
    public HttpStatusCode? StatusCode { get; }
}
