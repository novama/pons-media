using System.Net;
using System.Text;

namespace Pons.Plex.Tests;

/// <summary>Answers with the bodies in <c>Responses</c> by method and path, and 404 for anything else.</summary>
internal sealed class RecordedPlexHandler : HttpMessageHandler
{
    private readonly Dictionary<string, (HttpStatusCode Status, string Body)> _routes = new(StringComparer.Ordinal);

    public List<HttpRequestMessage> Requests { get; } = [];

    public RecordedPlexHandler Route(HttpMethod method, string pathAndQuery, string file) =>
        Answer(method, pathAndQuery, HttpStatusCode.OK,
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Responses", file)));

    public RecordedPlexHandler Answer(HttpMethod method, string pathAndQuery, HttpStatusCode status, string body = "")
    {
        _routes[$"{method} {pathAndQuery}"] = (status, body);
        return this;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        Requests.Add(request);
        var key = $"{request.Method} {request.RequestUri!.PathAndQuery}";
        var (status, body) = _routes.TryGetValue(key, out var answer) ? answer : (HttpStatusCode.NotFound, "");
        return Task.FromResult(new HttpResponseMessage(status)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        });
    }
}
