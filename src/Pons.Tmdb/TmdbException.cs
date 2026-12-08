using System.Net;

namespace Pons.Tmdb;

/// <summary>The TMDB API answered with an error other than "not found".</summary>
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

    /// <summary>Gets the HTTP status code of the response, when there was one.</summary>
    public HttpStatusCode? StatusCode { get; }
}
