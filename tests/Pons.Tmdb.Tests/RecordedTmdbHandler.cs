using System.Net;
using System.Text;

namespace Pons.Tmdb.Tests;

/// <summary>Answers TMDB requests with the bodies recorded in <c>Responses</c>, and 404 for anything else.</summary>
internal sealed class RecordedTmdbHandler : HttpMessageHandler
{
    private const string NotFoundBody =
        """{"success":false,"status_code":34,"status_message":"The resource you requested could not be found."}""";

    private readonly Dictionary<string, string> _routes = new(StringComparer.Ordinal);

    public List<HttpRequestMessage> Requests { get; } = [];

    public HttpStatusCode? ForcedStatus { get; set; }

    public RecordedTmdbHandler Route(string pathAndQuery, string file)
    {
        _routes[pathAndQuery] = file;
        return this;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        Requests.Add(request);
        if (ForcedStatus is { } status)
        {
            return Task.FromResult(Json(status, """{"status_code":7,"status_message":"Invalid API key."}"""));
        }

        var key = request.RequestUri!.PathAndQuery;
        return Task.FromResult(_routes.TryGetValue(key, out var file)
            ? Json(HttpStatusCode.OK, File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Responses", file)))
            : Json(HttpStatusCode.NotFound, NotFoundBody));
    }

    private static HttpResponseMessage Json(HttpStatusCode status, string body) =>
        new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
}
