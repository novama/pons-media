using System.Net;

namespace Pons.Bazarr;

/// <summary>The Bazarr server returned an API error or an invalid response.</summary>
public sealed class BazarrException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="BazarrException" /> class.</summary>
    public BazarrException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="BazarrException" /> class.</summary>
    /// <param name="message">The message.</param>
    public BazarrException(string message) : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="BazarrException" /> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public BazarrException(string message, Exception innerException) : base(message, innerException)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="BazarrException" /> class.</summary>
    /// <param name="statusCode">The HTTP status code of the response.</param>
    /// <param name="message">The message.</param>
    public BazarrException(HttpStatusCode statusCode, string message) : base(message) => StatusCode = statusCode;

    /// <summary>Gets the HTTP status code of the response, when there was one.</summary>
    public HttpStatusCode? StatusCode { get; }
}
