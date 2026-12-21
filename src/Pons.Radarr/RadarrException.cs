using System.Net;

namespace Pons.Radarr;

/// <summary>The Radarr server returned an API error or an invalid response.</summary>
public sealed class RadarrException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="RadarrException" /> class.</summary>
    public RadarrException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="RadarrException" /> class.</summary>
    /// <param name="message">The message.</param>
    public RadarrException(string message) : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="RadarrException" /> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public RadarrException(string message, Exception innerException) : base(message, innerException)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="RadarrException" /> class.</summary>
    /// <param name="statusCode">The HTTP status code of the response.</param>
    /// <param name="message">The message.</param>
    public RadarrException(HttpStatusCode statusCode, string message) : base(message) => StatusCode = statusCode;

    internal RadarrException(HttpStatusCode statusCode, string message, string? errorCode)
        : this(statusCode, message) => ErrorCode = errorCode;

    /// <summary>Gets a recognized add validation code, such as AlreadyAdded or InvalidRootFolder.</summary>
    public string? ErrorCode { get; }

    /// <summary>Gets the HTTP status code of the response, when there was one.</summary>
    public HttpStatusCode? StatusCode { get; }
}
