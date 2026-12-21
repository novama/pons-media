using System.Net;
using Microsoft.Extensions.Options;

namespace Pons.Omdb.Tests;

public sealed class ResponseBodyTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("id", HttpStatusCode.OK)]
    [InlineData("search")]
    [InlineData("title")]
    [InlineData("id", HttpStatusCode.Unauthorized)]
    public async Task ResponseBody_Stalls_IsTimedOut(string operation, HttpStatusCode status = HttpStatusCode.OK)
    {
        using var stream = new BlockingStream();
        using var handler = new BodyHandler(stream, status);
        using var http = new HttpClient(handler);
        var options = new OmdbOptions
        {
            BaseAddress = new Uri("https://example.test/"),
            ApiKey = "key",
            ResponseBodyTimeout = TimeSpan.FromMilliseconds(50),
        };
        var client = new OmdbClient(http, Options.Create(options));
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(Token);
        deadline.CancelAfter(TimeSpan.FromSeconds(5));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Submit(client, operation, deadline.Token));

        deadline.IsCancellationRequested.ShouldBeFalse();
        stream.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData("id", HttpStatusCode.OK)]
    [InlineData("search")]
    [InlineData("title")]
    [InlineData("id", HttpStatusCode.Unauthorized)]
    public async Task ResponseBody_CallerCancels_ReadIsCanceled(string operation, HttpStatusCode status = HttpStatusCode.OK)
    {
        using var stream = new BlockingStream();
        using var handler = new BodyHandler(stream, status);
        using var http = new HttpClient(handler);
        var options = new OmdbOptions
        {
            BaseAddress = new Uri("https://example.test/"),
            ApiKey = "key",
            ResponseBodyTimeout = TimeSpan.FromSeconds(10),
        };
        var client = new OmdbClient(http, Options.Create(options));
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(Token);
        var pending = Submit(client, operation, deadline.Token);
        await stream.ReadStarted.Task.WaitAsync(TimeSpan.FromSeconds(5), Token);

        await deadline.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending);
        stream.Disposed.ShouldBeTrue();
    }

    private static Task Submit(OmdbClient client, string operation, CancellationToken token) => operation switch
    {
        "id" => client.GetByImdbIdAsync("tt1234567", cancellationToken: token),
        "search" => client.SearchAsync(new OmdbSearchQuery { Title = "Example" }, token),
        "title" => client.GetByTitleAsync(new OmdbTitleQuery { Title = "Example" }, token),
        _ => throw new ArgumentException("Unknown test operation.", nameof(operation)),
    };

    private sealed class BodyHandler(Stream stream, HttpStatusCode status) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StreamContent(stream),
            });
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
}
