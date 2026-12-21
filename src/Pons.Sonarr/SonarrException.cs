using System.Net;

namespace Pons.Sonarr;

/// <summary>The Sonarr server returned an API error or an invalid response.</summary>
public sealed class SonarrException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="SonarrException" /> class.</summary>
    public SonarrException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SonarrException" /> class.</summary>
    /// <param name="message">The message.</param>
    public SonarrException(string message) : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SonarrException" /> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public SonarrException(string message, Exception innerException) : base(message, innerException)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SonarrException" /> class.</summary>
    /// <param name="statusCode">The HTTP status code of the response.</param>
    /// <param name="message">The message.</param>
    public SonarrException(HttpStatusCode statusCode, string message) : base(message) => StatusCode = statusCode;

    internal SonarrException(HttpStatusCode statusCode, string message, string? errorCode)
        : this(statusCode, message) => ErrorCode = errorCode;

    /// <summary>Gets a recognized add validation code, such as AlreadyAdded or InvalidRootFolder.</summary>
    public string? ErrorCode { get; }

    /// <summary>Gets the HTTP status code of the response, when there was one.</summary>
    public HttpStatusCode? StatusCode { get; }
}
