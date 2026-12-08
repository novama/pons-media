using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Text;
using Pons.OpenSubtitles.Http;

namespace Pons.OpenSubtitles.Tests;

public sealed class OpenSubtitlesSessionTests : IDisposable
{
    private const string Api = "https://api.opensubtitles.com/api/v1/";

    private readonly TokenHandler _handler = new();
    private readonly OpenSubtitlesClient _client;

    public OpenSubtitlesSessionTests() =>
        _client = new OpenSubtitlesClient(() => new HttpClient(_handler, disposeHandler: false), new OpenSubtitlesOptions
        {
            ApiKey = "test-key",
            UserAgent = "PonsTests v1.0",
            Username = "someone",
            Password = "secret",
            MinRequestInterval = TimeSpan.Zero,
        }, TimeProvider.System);

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    public void Dispose() => _client.Dispose();

    [Fact]
    public async Task ManyFirstRequestsAtOnce_LogInOnce()
    {
        await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => _client.GetLanguagesAsync(Token)));

        _handler.Logins.ShouldBe(1);
        _handler.Authorizations.ShouldAllBe(a => a == "Bearer token-1");
    }

    [Fact]
    public async Task ManyRequestsWithAnExpiredToken_LogInAgainOnceAndAllSucceed()
    {
        await _client.LoginAsync(Token);
        _handler.Expire("token-1");

        var answers = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => _client.GetLanguagesAsync(Token)));

        answers.ShouldAllBe(a => a.Count == 1);
        _handler.Logins.ShouldBe(2);
        _handler.Authorizations.Count(a => a == "Bearer token-2").ShouldBe(8);
    }

    [Fact]
    public async Task ATokenRefusedTwice_IsNotRetriedAgain()
    {
        await _client.LoginAsync(Token);
        _handler.Expire("token-1");
        _handler.Expire("token-2");

        var error = await Should.ThrowAsync<OpenSubtitlesException>(() => _client.GetLanguagesAsync(Token));

        error.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        _handler.Logins.ShouldBe(2);
    }

    [Fact]
    public async Task Pacer_SpacesTurnsByTheInterval()
    {
        using var pacer = new RequestPacer(TimeProvider.System, TimeSpan.FromMilliseconds(100));
        var watch = Stopwatch.StartNew();

        await Task.WhenAll(Enumerable.Range(0, 3).Select(_ => pacer.WaitTurnAsync(Token)));

        // Three turns need two full intervals; the timer may fire a little early, never much.
        watch.Elapsed.ShouldBeGreaterThan(TimeSpan.FromMilliseconds(180));
    }

    /// <summary>Logs in with a new token each time and answers 401 to the tokens marked expired.</summary>
    private sealed class TokenHandler : HttpMessageHandler
    {
        private readonly ConcurrentDictionary<string, bool> _expired = new(StringComparer.Ordinal);
        private int _logins;

        public int Logins => Volatile.Read(ref _logins);

        public ConcurrentQueue<string> Authorizations { get; } = new();

        public void Expire(string token) => _expired[token] = true;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            // Let concurrent requests overlap, as they do against the real API.
            await Task.Delay(20, cancellationToken);
            if (request.RequestUri!.AbsoluteUri == Api + "login")
            {
                var login = Interlocked.Increment(ref _logins);
                return Json(HttpStatusCode.OK,
                    $$"""{"user":{"user_id":1},"base_url":"api.opensubtitles.com","token":"token-{{login}}"}""");
            }

            var authorization = request.Headers.Authorization?.ToString() ?? "";
            Authorizations.Enqueue(authorization);
            return _expired.ContainsKey(authorization.Replace("Bearer ", "", StringComparison.Ordinal))
                ? Json(HttpStatusCode.Unauthorized, """{"message":"invalid token"}""")
                : Json(HttpStatusCode.OK, """{"data":[{"language_code":"en","language_name":"English"}]}""");
        }

        private static HttpResponseMessage Json(HttpStatusCode status, string body) =>
            new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
    }
}
