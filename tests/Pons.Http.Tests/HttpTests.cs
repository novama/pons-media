using System.Net;
using System.Text.Json.Serialization;

namespace Pons.Http.Tests;

public sealed class HttpTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("http://example.test/proxy", true)]
    [InlineData("https://example.test/proxy/", true)]
    [InlineData("file:///media", false)]
    [InlineData("/relative", false)]
    [InlineData("https://example.test/?key=secret", false)]
    [InlineData("https://example.test/#fragment", false)]
    public void BaseAddresses_AreValidated(string address, bool expected) =>
        HttpApiValidation.IsValidBaseAddress(new Uri(address, UriKind.RelativeOrAbsolute)).ShouldBe(expected);

    [Fact]
    public void UriComposition_PreservesPrefixEscapesValuesAndRepeatedKeys()
    {
        var root = HttpApiUri.WithTrailingSlash(new Uri("https://example.test/proxy"));
        var path = HttpApiUri.WithQuery("api/movies", new("id[]", "1"), new("id[]", "2"),
            new("term", "A & B+/雪"), new("omit", null));
        new Uri(root, path).PathAndQuery.ShouldBe(
            "/proxy/api/movies?id%5B%5D=1&id%5B%5D=2&term=A%20%26%20B%2B%2F%E9%9B%AA");
    }

    [Theory]
    [InlineData("https://other.test/")]
    [InlineData("/root")]
    [InlineData("path?query")]
    [InlineData("path#fragment")]
    public void InvalidQueryPaths_AreRejected(string path) =>
        Assert.Throws<ArgumentException>(() => HttpApiUri.WithQuery(path));

    [Fact]
    public void TimingBounds_MatchTimers()
    {
        HttpApiValidation.IsValidTimeout(TimeSpan.Zero).ShouldBeFalse();
        HttpApiValidation.IsValidTimeout(Timeout.InfiniteTimeSpan).ShouldBeFalse();
        HttpApiValidation.IsValidTimeout(TimeSpan.FromMilliseconds(uint.MaxValue - 1)).ShouldBeTrue();
        HttpApiValidation.IsValidTimeout(TimeSpan.FromMilliseconds(uint.MaxValue)).ShouldBeFalse();
        HttpApiValidation.IsValidRequestInterval(TimeSpan.Zero).ShouldBeTrue();
        HttpApiValidation.IsValidRequestInterval(TimeSpan.FromTicks(-1)).ShouldBeFalse();
    }

    [Theory]
    [InlineData(0, 0, false)]
    [InlineData(3, 3, false)]
    [InlineData(4, 3, true)]
    public async Task StreamWithoutLength_IsBounded(int size, int limit, bool tooLarge)
    {
        using var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StreamContent(new NonSeekableStream(new byte[size])),
        };
        response.Content.Headers.ContentLength.ShouldBeNull();
        if (tooLarge)
        {
            var error = await Assert.ThrowsAsync<HttpRequestException>(() =>
                HttpResponseReader.ReadBytesAsync(response, limit, TimeSpan.FromSeconds(2), Token));
            error.HttpRequestError.ShouldBe(HttpRequestError.ConfigurationLimitExceeded);
        }
        else
        {
            (await HttpResponseReader.ReadBytesAsync(response, limit, TimeSpan.FromSeconds(2), Token))
                .Length.ShouldBe(size);
        }
    }

    [Fact]
    public async Task DeclaredOversizedBody_IsRejected()
    {
        using var response = new HttpResponseMessage { Content = new ByteArrayContent(new byte[4]) };
        await Assert.ThrowsAsync<HttpRequestException>(() =>
            HttpResponseReader.ReadBytesAsync(response, 3, TimeSpan.FromSeconds(2), Token));
    }

    [Fact]
    public async Task Transport_DeserializesAndDisposesResponse()
    {
        using var stream = new MemoryStream("{\"name\":\"example\"}"u8.ToArray());
        using var handler = new Handler(new HttpResponseMessage { Content = new StreamContent(stream) });
        using var http = new HttpClient(handler);
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://example.test/");
        var result = await new JsonHttpTransport(http).SendAsync(request, TestJsonContext.Default.Payload,
            TimeSpan.FromSeconds(2), Token);
        result.IsSuccessStatusCode.ShouldBeTrue();
        result.Value!.Name.ShouldBe("example");
        stream.CanRead.ShouldBeFalse();
    }

    [Fact]
    public async Task Transport_DoesNotParseErrorBodies()
    {
        using var handler = new Handler(new HttpResponseMessage(HttpStatusCode.Unauthorized)
        {
            Content = new StringContent("not JSON"),
        });
        using var http = new HttpClient(handler);
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://example.test/");
        var result = await new JsonHttpTransport(http).SendAsync(request, TestJsonContext.Default.Payload,
            TimeSpan.FromSeconds(2), Token);
        result.IsSuccessStatusCode.ShouldBeFalse();
        result.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        result.Value.ShouldBeNull();
    }

    private sealed class Handler(HttpResponseMessage response) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(response);
    }

    private sealed class NonSeekableStream(byte[] bytes) : Stream
    {
        private readonly MemoryStream _inner = new(bytes);
        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) =>
            _inner.ReadAsync(buffer, cancellationToken);
        protected override void Dispose(bool disposing) { _inner.Dispose(); base.Dispose(disposing); }
        public override int Read(byte[] buffer, int offset, int count) => _inner.Read(buffer, offset, count);
        public override void Flush() => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }
}

internal sealed record Payload(string Name);

[JsonSerializable(typeof(Payload))]
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
internal sealed partial class TestJsonContext : JsonSerializerContext;
