using System.Net;
using Microsoft.Extensions.Options;

namespace Pons.OpenSubtitles.Tests;

public sealed class ResponseBodyTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("login")]
    [InlineData("logout")]
    [InlineData("download")]
    [InlineData("ai-file")]
    public async Task SessionOrFileBody_Stalls_IsTimedOut(string stage)
    {
        using var stream = new BlockingStream();
        using var handler = new SessionBodyHandler(stream, stage);
        using var http = new HttpClient(handler);
        using var client = new OpenSubtitlesClient(new Factory(http), Options.Create(new OpenSubtitlesOptions
        {
            ApiKey = "key",
            UserAgent = "Tests v1",
            MinRequestInterval = TimeSpan.Zero,
            Username = "someone",
            Password = "password",
            ResponseBodyTimeout = TimeSpan.FromMilliseconds(50),
        }), TimeProvider.System);
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(Token);
        deadline.CancelAfter(TimeSpan.FromSeconds(5));
        if (stage == "logout")
        {
            await client.LoginAsync(deadline.Token);
        }

        Func<Task> operation = stage switch
        {
            "login" => () => client.LoginAsync(deadline.Token),
            "logout" => () => client.LogoutAsync(deadline.Token),
            "ai-file" => () => client.DownloadAiFileAsync(42, "example.srt", deadline.Token),
            _ => () => client.DownloadFileAsync(new SubtitleDownload { Link = new Uri("https://file.test/subtitle") },
                deadline.Token),
        };

        await Assert.ThrowsAnyAsync<OperationCanceledException>(operation);

        deadline.IsCancellationRequested.ShouldBeFalse();
        stream.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ResponseBody_Stalls_IsTimedOut(bool errorResponse)
    {
        using var stream = new BlockingStream();
        using var handler = new BodyHandler(stream, errorResponse);
        using var http = new HttpClient(handler);
        var options = new OpenSubtitlesOptions
        {
            ApiKey = "key",
            UserAgent = "Tests v1",
            MinRequestInterval = TimeSpan.Zero,
            ResponseBodyTimeout = TimeSpan.FromMilliseconds(50),
        };
        using var client = new OpenSubtitlesClient(new Factory(http), Options.Create(options), TimeProvider.System);
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(Token);
        deadline.CancelAfter(TimeSpan.FromSeconds(5));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.GetLanguagesAsync(deadline.Token));

        deadline.IsCancellationRequested.ShouldBeFalse();
        stream.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task ResponseBody_CallerCancels_ReadIsCanceled()
    {
        using var stream = new BlockingStream();
        using var handler = new BodyHandler(stream, false);
        using var http = new HttpClient(handler);
        var options = new OpenSubtitlesOptions
        {
            ApiKey = "key",
            UserAgent = "Tests v1",
            MinRequestInterval = TimeSpan.Zero,
            ResponseBodyTimeout = TimeSpan.FromSeconds(10),
        };
        using var client = new OpenSubtitlesClient(new Factory(http), Options.Create(options), TimeProvider.System);
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(Token);
        var operation = client.GetLanguagesAsync(deadline.Token);
        await stream.ReadStarted.Task.WaitAsync(TimeSpan.FromSeconds(5), Token);

        await deadline.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => operation);
        stream.Disposed.ShouldBeTrue();
    }

    private sealed class BodyHandler(Stream stream, bool error) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(error ? HttpStatusCode.BadRequest : HttpStatusCode.OK)
            {
                Content = new StreamContent(stream),
            });
    }

    private sealed class SessionBodyHandler(Stream stream, string stage) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            if (stage != "login" && request.RequestUri!.AbsolutePath.EndsWith("/login", StringComparison.Ordinal))
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("""{"token":"token"}""", System.Text.Encoding.UTF8, "application/json"),
                });
            }

            return Task.FromResult(new HttpResponseMessage(stage == "logout"
                ? HttpStatusCode.BadRequest : HttpStatusCode.OK)
            { Content = new StreamContent(stream) });
        }
    }

    private sealed class BlockingStream : Stream
    {
        public TaskCompletionSource ReadStarted { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public bool Disposed { get; private set; }
        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override async ValueTask<int> ReadAsync(Memory<byte> buffer,
            CancellationToken cancellationToken = default)
        {
            ReadStarted.TrySetResult();
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
            return 0;
        }

        protected override void Dispose(bool disposing)
        {
            Disposed = true;
            base.Dispose(disposing);
        }

        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override void Flush() => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }

    private sealed class Factory(HttpClient http) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => http;
    }
}
