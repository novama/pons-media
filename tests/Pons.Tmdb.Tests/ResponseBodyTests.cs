using System.Net;
using Microsoft.Extensions.Options;

namespace Pons.Tmdb.Tests;

public sealed class ResponseBodyTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task V3ResponseBody_Stalls_IsTimedOutOrCanceledAndDisposed(bool cancelCaller, bool errorResponse)
    {
        using var stream = new BlockingStream();
        using var handler = new BodyHandler(stream, errorResponse);
        using var http = new HttpClient(handler);
        var client = new TmdbClient(http, Options.Create(new TmdbOptions
        {
            AccessToken = "token",
            ResponseBodyTimeout = cancelCaller ? TimeSpan.FromSeconds(10) : TimeSpan.FromMilliseconds(50),
        }));
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(Token);
        var operation = client.GetMovieWithOptionsAsync(42, cancellationToken: cancellation.Token);
        await stream.ReadStarted.Task.WaitAsync(TimeSpan.FromSeconds(5), Token);
        if (cancelCaller)
        {
            await cancellation.CancelAsync();
        }

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => operation);

        cancellation.IsCancellationRequested.ShouldBe(cancelCaller);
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
        var options = new TmdbOptions
        {
            AccessToken = "token",
            ResponseBodyTimeout = TimeSpan.FromMilliseconds(50),
        };
        var client = new TmdbClient(http, Options.Create(options));
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(Token);
        deadline.CancelAfter(TimeSpan.FromSeconds(5));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.GetMovieAsync(1, deadline.Token));

        deadline.IsCancellationRequested.ShouldBeFalse();
        stream.Disposed.ShouldBeTrue();
    }

    [Fact]
    public async Task ResponseBody_CallerCancels_ReadIsCanceled()
    {
        using var stream = new BlockingStream();
        using var handler = new BodyHandler(stream, false);
        using var http = new HttpClient(handler);
        var options = new TmdbOptions
        {
            AccessToken = "token",
            ResponseBodyTimeout = TimeSpan.FromSeconds(10),
        };
        var client = new TmdbClient(http, Options.Create(options));
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(Token);
        var operation = client.GetMovieAsync(1, deadline.Token);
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
