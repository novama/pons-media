using System.Net;
using System.Text;

namespace Pons.OpenSubtitles.Tests;

/// <summary>A request as the handler saw it.</summary>
internal sealed record SeenRequest(HttpMethod Method, Uri Uri, Dictionary<string, string> Headers, string? Body);

/// <summary>Answers with the bodies in <c>Responses</c> by method and address, and 404 for anything else.</summary>
internal sealed class RecordedOpenSubtitlesHandler : HttpMessageHandler
{
    private readonly Dictionary<string, Queue<(HttpStatusCode Status, string Body)>> _routes = new(StringComparer.Ordinal);

    public List<SeenRequest> Requests { get; } = [];

    /// <summary>Adds an answer; several answers for one request are given in order, the last one repeated.</summary>
    public RecordedOpenSubtitlesHandler Route(HttpMethod method, string uri, string file,
        HttpStatusCode status = HttpStatusCode.OK) =>
        Answer(method, uri, status, File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Responses", file)));

    public RecordedOpenSubtitlesHandler Answer(HttpMethod method, string uri, HttpStatusCode status, string body)
    {
        var key = $"{method} {uri}";
        if (!_routes.TryGetValue(key, out var answers))
        {
            _routes[key] = answers = new Queue<(HttpStatusCode, string)>();
        }

        answers.Enqueue((status, body));
        return this;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var headers = request.Headers.ToDictionary(h => h.Key, h => string.Join(" ", h.Value), StringComparer.OrdinalIgnoreCase);
        var body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
        Requests.Add(new SeenRequest(request.Method, request.RequestUri!, headers, body));

        var key = $"{request.Method} {request.RequestUri!.AbsoluteUri}";
        if (!_routes.TryGetValue(key, out var answers))
        {
            return Json(HttpStatusCode.NotFound, """{"message":"not found"}""");
        }

        var (status, text) = answers.Count > 1 ? answers.Dequeue() : answers.Peek();
        return Json(status, text);
    }

    private static HttpResponseMessage Json(HttpStatusCode status, string body) =>
        new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
}
