using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace Pons.Seerr.Tests;

internal sealed class SeerrTestHandler(string body, HttpStatusCode status = HttpStatusCode.OK) : HttpMessageHandler
{
    internal int Calls { get; private set; }
    internal string? Path { get; private set; }
    internal string? Body { get; private set; }
    internal HttpMethod? Method { get; private set; }
    internal bool Disposed { get; private set; }

    internal static SeerrClient Client(HttpClient http) => new(http, Options.Create(new SeerrOptions
    {
        BaseAddress = new Uri("https://example.test/proxy"),
        ApiKey = "test-key",
    }));

    internal static async Task<string> Fixture(string name)
    {
        using var document = JsonDocument.Parse(await File.ReadAllTextAsync(
            System.IO.Path.Combine(AppContext.BaseDirectory, "Responses", "contract.json"), TestContext.Current.CancellationToken));
        return document.RootElement.GetProperty(name).GetRawText();
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Calls++;
        Path = request.RequestUri!.PathAndQuery;
        Method = request.Method;
        request.Headers.GetValues("X-Api-Key").Single().ShouldBe("test-key");
        request.Headers.Accept.Single().MediaType.ShouldBe("application/json");
        Body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
        return new HttpResponseMessage(status) { Content = new TrackedContent(body, () => Disposed = true) };
    }

    private sealed class TrackedContent(string content, Action dispose) : StringContent(content)
    {
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                dispose();
            }
            base.Dispose(disposing);
        }
    }
}
