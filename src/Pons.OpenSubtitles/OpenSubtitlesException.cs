using System.Net;

namespace Pons.OpenSubtitles;

/// <summary>The OpenSubtitles API refused a request or answered something that cannot be read.</summary>
public sealed class OpenSubtitlesException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="OpenSubtitlesException" /> class.</summary>
    public OpenSubtitlesException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="OpenSubtitlesException" /> class.</summary>
    /// <param name="message">The message.</param>
    public OpenSubtitlesException(string message) : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="OpenSubtitlesException" /> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public OpenSubtitlesException(string message, Exception innerException) : base(message, innerException)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="OpenSubtitlesException" /> class.</summary>
    /// <param name="statusCode">The HTTP status code of the response.</param>
    /// <param name="message">The message.</param>
    public OpenSubtitlesException(HttpStatusCode statusCode, string message) : base(message) => StatusCode = statusCode;

    /// <summary>Gets the HTTP status code of the response, when there was one.</summary>
    public HttpStatusCode? StatusCode { get; }

    /// <summary>Gets whether the user name or password was refused; the client does not try them again.</summary>
    public bool LoginRefused { get; init; }

    /// <summary>Gets whether the download quota is used up; downloads work again after <see cref="QuotaResetsAt" />.</summary>
    public bool QuotaExceeded { get; init; }

    /// <summary>Gets when the download quota is renewed, when the API said it.</summary>
    public DateTimeOffset? QuotaResetsAt { get; init; }
}
