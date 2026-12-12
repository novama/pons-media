using System.Net;
using Microsoft.Extensions.Options;

namespace Pons.OpenSubtitles.Tests;

public sealed class DownloadFileTests
{
    private const int Limit = 10 * 1024 * 1024;

    [Fact]
    public async Task DownloadAiFile_OversizedDeclaredLength_IsRejectedWithoutReadingTheBody()
    {
        using var stream = new FileStreamStub(0);
        using var handler = new FileHandler(stream, 100_000_001);
        using var http = new HttpClient(handler);
        using var client = new OpenSubtitlesClient(new Factory(http), Options.Create(new OpenSubtitlesOptions
        {
            ApiKey = "key",
            UserAgent = "Tests v1",
            Username = "user",
            Password = "password",
            MinRequestInterval = TimeSpan.Zero,
        }), TimeProvider.System);

        await Should.ThrowAsync<OpenSubtitlesException>(() => client.DownloadAiFileAsync(42, "file.srt",
            TestContext.Current.CancellationToken));

        stream.BytesRead.ShouldBe(0);
        stream.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData(1)]
    [InlineData(Limit + 1)]
    public async Task DownloadFile_OverLimit_IsRejectedEvenWithoutAnAccurateLength(int? declaredLength)
    {
        using var stream = new FileStreamStub(Limit + 81920);
        using var handler = new FileHandler(stream, declaredLength);
        using var http = new HttpClient(handler);
        using var client = Client(http);

        await Should.ThrowAsync<OpenSubtitlesException>(() => client.DownloadFileAsync(
            new SubtitleDownload { Link = new Uri("https://file.test/subtitle") }, TestContext.Current.CancellationToken));

        stream.BytesRead.ShouldBeLessThanOrEqualTo(Limit + 1);
        stream.Disposed.ShouldBeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(Limit)]
    public async Task DownloadFile_WithinLimit_IsRead(int length)
    {
        using var stream = new FileStreamStub(length);
        using var handler = new FileHandler(stream, null);
        using var http = new HttpClient(handler);
        using var client = Client(http);

        var bytes = await client.DownloadFileAsync(new SubtitleDownload { Link = new Uri("https://file.test/subtitle") },
            TestContext.Current.CancellationToken);

        bytes.Length.ShouldBe(length);
        stream.Disposed.ShouldBeTrue();
    }

    private static OpenSubtitlesClient Client(HttpClient http) => new(new Factory(http),
        Options.Create(new OpenSubtitlesOptions
        {
            ApiKey = "key",
            UserAgent = "Tests v1",
            MinRequestInterval = TimeSpan.Zero,
        }), TimeProvider.System);

    private sealed class Factory(HttpClient http) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => http;
    }

    private sealed class FileHandler(Stream stream, int? declaredLength) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            if (request.RequestUri!.AbsolutePath.EndsWith("/login", StringComparison.Ordinal))
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("""{"token":"test-token"}"""),
                });
            }

            var content = new StreamContent(stream);
            content.Headers.ContentLength = declaredLength;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = content });
        }
    }

    private sealed class FileStreamStub(int length) : Stream
    {
        public int BytesRead { get; private set; }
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

        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var count = Math.Min(buffer.Length, length - BytesRead);
            buffer.Span[..count].Clear();
            BytesRead += count;
            return ValueTask.FromResult(count);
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
