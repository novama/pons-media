using System.Net;

namespace Pons.Tmdb;

/// <summary>The TMDB API rejected a request or returned an invalid response.</summary>
public sealed class TmdbException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="TmdbException" /> class.</summary>
    public TmdbException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="TmdbException" /> class.</summary>
    /// <param name="message">The message.</param>
    public TmdbException(string message) : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="TmdbException" /> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public TmdbException(string message, Exception innerException) : base(message, innerException)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="TmdbException" /> class.</summary>
    /// <param name="statusCode">The HTTP status code of the response.</param>
    /// <param name="message">The message.</param>
    public TmdbException(HttpStatusCode statusCode, string message) : base(message) => StatusCode = statusCode;

    /// <summary>Initializes an exception with separate HTTP and TMDB status codes.</summary>
    /// <param name="statusCode">The HTTP response status.</param>
    /// <param name="apiStatusCode">TMDB's numeric status_code, when supplied.</param>
    /// <param name="message">A message without credentials or private request values.</param>
    public TmdbException(HttpStatusCode statusCode, int? apiStatusCode, string message) : base(message)
    {
        StatusCode = statusCode;
        ApiStatusCode = apiStatusCode;
    }

    /// <summary>Gets the HTTP status code of the response, when there was one.</summary>
    public HttpStatusCode? StatusCode { get; }

    /// <summary>Gets TMDB's numeric status_code for an explicit v3 operation, when supplied.</summary>
    public int? ApiStatusCode { get; }
}
