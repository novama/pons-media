using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Reflection;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Logging;
using Polly.Timeout;

namespace Pons.Testing;

public abstract class ClientDiagnosticsContract
{
    protected const string PrivateValue = "private-value-that-must-not-be-recorded";
    protected static CancellationToken Token => TestContext.Current.CancellationToken;
    protected abstract string Provider { get; }
    protected abstract string Operation { get; }
    protected abstract int EventId { get; }
    protected abstract string ResponseJson { get; }
    protected abstract Type ClientType { get; }
    protected abstract void Register(IServiceCollection services);
    protected abstract void RegisterWithoutResilience(IServiceCollection services);
    protected abstract void ConfigureBodyTimeout(IServiceCollection services, TimeSpan timeout);
    protected abstract Task Invoke(IServiceProvider services, CancellationToken cancellationToken);
    protected virtual IAsyncEnumerable<object>? Enumerate(IServiceProvider services, CancellationToken token) => null;
    protected virtual string EnumerationJson => "";
    private string SourceName => "Pons." + Provider;

    protected ServiceProvider Build(Handler handler, Capture logs, LogLevel level = LogLevel.Debug,
        Action<IServiceCollection>? configure = null, bool useStandardResilience = true)
    {
        var services = new ServiceCollection();
        services.AddLogging(builder => builder.SetMinimumLevel(level).AddProvider(logs));
        if (useStandardResilience)
        {
            Register(services);
        }
        else
        {
            RegisterWithoutResilience(services);
        }
        configure?.Invoke(services);
        services.AddHttpClient(SourceName).ConfigurePrimaryHttpMessageHandler(() => handler);
        services.Configure<HttpStandardResilienceOptions>(SourceName + "-standard", options =>
        {
            options.Retry.Delay = TimeSpan.Zero;
            options.Retry.UseJitter = false;
            options.Retry.MaxRetryAttempts = 1;
        });
        return services.BuildServiceProvider();
    }

    protected ActivityListener Listen(Activity parent, ConcurrentQueue<Activity> stopped, bool sample = true) => new()
    {
        ShouldListenTo = source => source.Name == SourceName,
        Sample = (ref ActivityCreationOptions<ActivityContext> options) =>
            sample && options.Parent.TraceId == parent.TraceId ? ActivitySamplingResult.AllDataAndRecorded : ActivitySamplingResult.None,
        ActivityStopped = activity =>
        {
            if (activity.TraceId == parent.TraceId)
            {
                stopped.Enqueue(activity);
            }
        },
    };

    [Fact]
    public async Task Operation_RecordsOneSafeCompletionAndRestoresParent()
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture(SourceName);
        using var handler = new Handler(_ => Reply(ResponseJson));
        using var services = Build(handler, logs);

        var pending = Invoke(services, Token);
        Activity.Current.ShouldBeSameAs(root);
        await pending;

        Activity.Current.ShouldBeSameAs(root);
        AssertLog(logs, Operation, "Success");
        AssertSpan(stopped, root, Operation, "Success");
    }

    [Fact]
    public async Task ReadRetries_ProduceOneLogicalCompletion()
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture(SourceName);
        using var handler = new Handler(attempt => attempt == 1
            ? Reply(PrivateValue, HttpStatusCode.ServiceUnavailable) : Reply(ResponseJson));
        using var services = Build(handler, logs);

        await Invoke(services, Token);

        handler.Calls.ShouldBe(2);
        AssertLog(logs, Operation, "Success");
        AssertSpan(stopped, root, Operation, "Success");
    }

    [Theory]
    [InlineData("http", "HttpFailure")]
    [InlineData("redirect", "HttpFailure")]
    [InlineData("json", "InvalidResponse")]
    [InlineData("network", "NetworkFailure")]
    [InlineData("timeout", "Timeout")]
    public async Task Failures_RecordOnlySafeOutcomes(string failure, string outcome)
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture(SourceName);
        var networkError = new HttpRequestException(PrivateValue);
        using var handler = new Handler(_ => failure switch
        {
            "http" => Reply(PrivateValue, HttpStatusCode.Forbidden),
            "redirect" => Reply(PrivateValue, HttpStatusCode.TemporaryRedirect),
            "json" => Reply(PrivateValue),
            "network" => throw networkError,
            _ => throw new TimeoutRejectedException(PrivateValue),
        });
        using var services = Build(handler, logs);

        var error = await Record.ExceptionAsync(() => Invoke(services, Token));

        error.ShouldNotBeNull();
        if (failure == "network")
        {
            error.ShouldBeSameAs(networkError);
        }
        AssertLog(logs, Operation, outcome);
        AssertSpan(stopped, root, Operation, outcome);
        stopped.Single().Status.ShouldBe(ActivityStatusCode.Error);
        Activity.Current.ShouldBeSameAs(root);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Cancellation_RemainsCancellationWithoutRecordingAnException(bool useStandardResilience)
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture(SourceName);
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(Token);
        using var handler = new Handler(_ => throw new OperationCanceledException(PrivateValue, cancellation.Token));
        using var services = Build(handler, logs, useStandardResilience: useStandardResilience);
        cancellation.Cancel();

        await Should.ThrowAsync<OperationCanceledException>(() => Invoke(services, cancellation.Token));

        AssertLog(logs, Operation, "Canceled");
        AssertSpan(stopped, root, Operation, "Canceled");
        stopped.Single().Status.ShouldBe(ActivityStatusCode.Unset);
    }

    [Fact]
    public async Task Operation_RemainsOpenUntilBodyReadingCompletes()
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture(SourceName);
        using var content = new DelayedContent(ResponseJson);
        using var handler = new Handler(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = content });
        using var services = Build(handler, logs);

        var pending = Invoke(services, Token);
        await content.Started.Task.WaitAsync(TimeSpan.FromSeconds(10), Token);
        logs.Entries.ShouldBeEmpty();
        stopped.ShouldBeEmpty();
        pending.IsCompleted.ShouldBeFalse();
        Activity.Current.ShouldBeSameAs(root);
        content.Release.TrySetResult();
        await pending;

        AssertLog(logs, Operation, "Success");
        AssertSpan(stopped, root, Operation, "Success");
    }

    [Fact]
    public async Task DefaultInformationLevel_IsQuiet_AndTracingCanBeSampledOut()
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped, sample: false);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture(SourceName);
        using var handler = new Handler(_ => Reply(ResponseJson));
        using var services = Build(handler, logs, LogLevel.Information);

        await Invoke(services, Token);

        logs.Entries.ShouldBeEmpty();
        logs.Scopes.ShouldBeEmpty();
        stopped.ShouldBeEmpty();
        Activity.Current.ShouldBeSameAs(root);
    }

    [Fact]
    public async Task Tracing_DoesNotRequireDebugLogging()
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture(SourceName);
        using var handler = new Handler(_ => Reply(ResponseJson));
        using var services = Build(handler, logs, LogLevel.Information);

        await Invoke(services, Token);

        logs.Entries.ShouldBeEmpty();
        AssertSpan(stopped, root, Operation, "Success");
    }

    [Fact]
    public async Task DebugLogging_DoesNotRequireAnActivityListener()
    {
        using var root = new Activity("test-root").Start();
        using var logs = new Capture(SourceName);
        using var handler = new Handler(_ => Reply(ResponseJson));
        using var services = Build(handler, logs);

        await Invoke(services, Token);

        AssertLog(logs, Operation, "Success");
        Activity.Current.ShouldBeSameAs(root);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task BodyDeadline_IsTimeoutAndDoesNotReplayTheRequest(bool useStandardResilience)
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture(SourceName);
        using var content = new DelayedContent(ResponseJson);
        using var handler = new Handler(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = content });
        using var services = Build(handler, logs, configure: services =>
            ConfigureBodyTimeout(services, TimeSpan.FromMilliseconds(100)), useStandardResilience: useStandardResilience);

        await Should.ThrowAsync<OperationCanceledException>(() => Invoke(services, Token));

        handler.Calls.ShouldBe(1);
        Token.IsCancellationRequested.ShouldBeFalse();
        AssertLog(logs, Operation, "Timeout");
        AssertSpan(stopped, root, Operation, "Timeout");
    }

    [Theory]
    [InlineData("POST", "http")]
    [InlineData("PUT", "network")]
    [InlineData("DELETE", "timeout")]
    [InlineData("PATCH", "http")]
    [InlineData("CONNECT", "http")]
    public async Task DefaultPipeline_DoesNotReplayUnsafeMethods(string method, string failure)
    {
        using var logs = new Capture(SourceName);
        using var handler = new Handler(_ => failure switch
        {
            "network" => throw new HttpRequestException(PrivateValue),
            "timeout" => throw new TimeoutRejectedException(PrivateValue),
            _ => Reply(PrivateValue, HttpStatusCode.ServiceUnavailable),
        });
        using var services = Build(handler, logs);
        using var http = services.GetRequiredService<IHttpClientFactory>().CreateClient(SourceName);
        using var request = new HttpRequestMessage(new HttpMethod(method), "https://private-server.test/private");

        var error = await Record.ExceptionAsync(async () =>
        {
            using var response = await http.SendAsync(request, Token);
        });

        handler.Calls.ShouldBe(1);
        if (failure != "http")
        {
            error.ShouldNotBeNull();
        }
    }

    [Fact]
    public async Task OptOut_PreservesApplicationHandlers_LoggingAndTracing()
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture(SourceName);
        using var handler = new Handler(_ => Reply(ResponseJson));
        var applicationCalls = 0;
        using var services = Build(handler, logs, configure: services => services.AddHttpClient(SourceName)
            .AddHttpMessageHandler(() => new ApplicationHandler(() => applicationCalls++)), useStandardResilience: false);

        await Invoke(services, Token);

        handler.Calls.ShouldBe(1);
        applicationCalls.ShouldBe(1);
        AssertLog(logs, Operation, "Success");
        AssertSpan(stopped, root, Operation, "Success");
    }

    [Theory]
    [InlineData("server", "HttpFailure")]
    [InlineData("network", "NetworkFailure")]
    [InlineData("timeout", "Timeout")]
    public async Task OptOut_DoesNotRetryReads_AndRetainsDiagnosticOutcomes(string failure, string outcome)
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture(SourceName);
        using var handler = new Handler(_ => failure switch
        {
            "network" => throw new HttpRequestException(PrivateValue),
            "timeout" => throw new TimeoutRejectedException(PrivateValue),
            _ => Reply(PrivateValue, HttpStatusCode.ServiceUnavailable),
        });
        using var services = Build(handler, logs, useStandardResilience: false);

        (await Record.ExceptionAsync(() => Invoke(services, Token))).ShouldNotBeNull();

        handler.Calls.ShouldBe(1);
        AssertLog(logs, Operation, outcome);
        AssertSpan(stopped, root, Operation, outcome);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task OptOut_PreservesHttpClientTimeoutAndCallerCancellation(bool cancel)
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture(SourceName);
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(Token);
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var handler = new Handler(_ => Reply(ResponseJson))
        {
            AsyncReply = async token =>
            {
                entered.TrySetResult();
                await Task.Delay(Timeout.InfiniteTimeSpan, token);
                return Reply(ResponseJson);
            },
        };
        using var services = Build(handler, logs, configure: services => services.AddHttpClient(SourceName)
            .ConfigureHttpClient(client => client.Timeout = cancel ? TimeSpan.FromSeconds(10) : TimeSpan.FromMilliseconds(100)),
            useStandardResilience: false);

        var pending = Invoke(services, cancellation.Token);
        await entered.Task.WaitAsync(TimeSpan.FromSeconds(10), Token);
        if (cancel)
        {
            cancellation.Cancel();
        }
        await Should.ThrowAsync<OperationCanceledException>(() => pending);

        handler.Calls.ShouldBe(1);
        AssertLog(logs, Operation, cancel ? "Canceled" : "Timeout");
        AssertSpan(stopped, root, Operation, cancel ? "Canceled" : "Timeout");
    }

    [Fact]
    public void EveryPublicAsyncEntryPoint_HasAnInstrumentedBoundary()
    {
        var methods = ClientType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(method => method.Name.EndsWith("Async", StringComparison.Ordinal)).ToArray();
        methods.ShouldNotBeEmpty();
        foreach (var method in methods)
        {
            ClientType.GetMethods(BindingFlags.NonPublic | BindingFlags.Instance).Any(core =>
                core.Name == "Core" + method.Name && core.GetParameters().Select(p => p.ParameterType)
                    .SequenceEqual(method.GetParameters().Select(p => p.ParameterType))).ShouldBeTrue(method.Name);
        }
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, true)]
    [InlineData(false, false)]
    [InlineData(true, false)]
    public async Task Enumeration_IsLazy_AndDistinguishesAbandonedFromCompleted(bool finish, bool useStandardResilience)
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture(SourceName);
        using var handler = new Handler(_ => Reply(EnumerationJson));
        using var services = Build(handler, logs, useStandardResilience: useStandardResilience);
        var source = Enumerate(services, Token);
        if (source is null)
        {
            return;
        }
        handler.Calls.ShouldBe(0);
        var iterator = source.GetAsyncEnumerator(Token);
        logs.Entries.ShouldBeEmpty();
        stopped.ShouldBeEmpty();
        try
        {
            (await iterator.MoveNextAsync()).ShouldBeTrue();
            Activity.Current.ShouldBeSameAs(root);
            if (finish)
            {
                (await iterator.MoveNextAsync()).ShouldBeFalse();
            }
        }
        finally
        {
            await iterator.DisposeAsync();
        }
        logs.Entries.Count.ShouldBe(1);
        var name = (string)logs.Entries.Single().State["Operation"]!;
        name.StartsWith("Enumerate", StringComparison.Ordinal).ShouldBeTrue();
        AssertLog(logs, name, finish ? "Success" : "Abandoned");
        AssertSpan(stopped, root, name, finish ? "Success" : "Abandoned");
        Activity.Current.ShouldBeSameAs(root);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task EnumerationFailureOrEnumerationTokenCancellation_RecordsOnce(bool cancel)
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture(SourceName);
        using var handler = new Handler(_ => Reply(PrivateValue));
        using var services = Build(handler, logs);
        var source = Enumerate(services, Token);
        if (source is null)
        {
            return;
        }
        using var cancellation = new CancellationTokenSource();
        if (cancel)
        {
            cancellation.Cancel();
        }
        var iterator = source.GetAsyncEnumerator(cancellation.Token);
        try
        {
            var error = await Record.ExceptionAsync(async () => await iterator.MoveNextAsync());
            error.ShouldNotBeNull();
            if (cancel)
            {
                error.ShouldBeAssignableTo<OperationCanceledException>();
            }
        }
        finally
        {
            await iterator.DisposeAsync();
        }
        logs.Entries.Count.ShouldBe(1);
        var name = (string)logs.Entries.Single().State["Operation"]!;
        AssertLog(logs, name, cancel ? "Canceled" : "InvalidResponse");
        AssertSpan(stopped, root, name, cancel ? "Canceled" : "InvalidResponse");
        Activity.Current.ShouldBeSameAs(root);
    }

    protected void AssertLog(Capture logs, string operation, string outcome)
    {
        logs.Entries.Count.ShouldBe(1);
        var entry = logs.Entries.Single();
        entry.Level.ShouldBe(LogLevel.Debug);
        entry.Id.Id.ShouldBe(EventId);
        entry.Id.Name.ShouldBe("OperationCompleted");
        entry.Exception.ShouldBeNull();
        entry.State.Keys.Order(StringComparer.Ordinal).ShouldBe(new[]
        {
            "Provider", "Operation", "Outcome", "DurationMs", "{OriginalFormat}",
        }.Order(StringComparer.Ordinal));
        entry.State["Provider"].ShouldBe(Provider);
        entry.State["Operation"].ShouldBe(operation);
        entry.State["Outcome"].ShouldBe(outcome);
        ((double)entry.State["DurationMs"]!).ShouldBeGreaterThanOrEqualTo(0);
        entry.Text.ShouldNotContain(PrivateValue);
        entry.Text.ShouldNotContain("private-server");
        entry.State.Values.All(value => value?.ToString()?.Contains(PrivateValue, StringComparison.Ordinal) != true)
            .ShouldBeTrue();
        logs.Scopes.ShouldBeEmpty();
    }

    protected void AssertSpan(ConcurrentQueue<Activity> stopped, Activity root, string operation, string outcome)
    {
        stopped.Count.ShouldBe(1);
        var span = stopped.Single();
        span.OperationName.ShouldBe(operation);
        span.Kind.ShouldBe(ActivityKind.Internal);
        span.ParentSpanId.ShouldBe(root.SpanId);
        span.TagObjects.Select(tag => tag.Key).Order(StringComparer.Ordinal).ShouldBe(new[]
        {
            "pons.provider", "pons.operation", "pons.outcome",
        }.Order(StringComparer.Ordinal));
        span.GetTagItem("pons.provider").ShouldBe(Provider);
        span.GetTagItem("pons.operation").ShouldBe(operation);
        span.GetTagItem("pons.outcome").ShouldBe(outcome);
        span.Events.ShouldBeEmpty();
        span.Links.ShouldBeEmpty();
        span.StatusDescription.ShouldBeNull();
        span.TagObjects.All(tag => tag.Value?.ToString()?.Contains(PrivateValue, StringComparison.Ordinal) != true)
            .ShouldBeTrue();
    }

    protected static HttpResponseMessage Reply(string body, HttpStatusCode status = HttpStatusCode.OK) =>
        new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    protected sealed class Handler(Func<int, HttpResponseMessage> reply) : HttpMessageHandler
    {
        internal int Calls { get; private set; }
        internal Func<CancellationToken, Task<HttpResponseMessage>>? AsyncReply { get; init; }
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            return AsyncReply is { } asyncReply ? asyncReply(cancellationToken) : Task.FromResult(reply(Calls));
        }
    }

    protected sealed class Capture(string source) : ILoggerProvider
    {
        internal ConcurrentQueue<Entry> Entries { get; } = new();
        internal ConcurrentQueue<object> Scopes { get; } = new();
        public ILogger CreateLogger(string categoryName) => new Logger(this, categoryName.StartsWith(source + ".", StringComparison.Ordinal));
        public void Dispose() { }
        private sealed class Logger(Capture capture, bool ours) : ILogger
        {
            public bool IsEnabled(LogLevel logLevel) => ours;
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull
            {
                if (ours)
                {
                    capture.Scopes.Enqueue(state);
                }
                return null;
            }
            public void Log<TState>(LogLevel level, EventId eventId, TState state, Exception? exception,
                Func<TState, Exception?, string> formatter)
            {
                if (ours)
                {
                    capture.Entries.Enqueue(new Entry(level, eventId, exception, formatter(state, exception),
                        ((IEnumerable<KeyValuePair<string, object?>>)state!).ToDictionary(pair => pair.Key, pair => pair.Value)));
                }
            }
        }
    }

    protected sealed record Entry(LogLevel Level, EventId Id, Exception? Exception, string Text, Dictionary<string, object?> State);

    private sealed class ApplicationHandler(Action called) : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            called();
            return base.SendAsync(request, cancellationToken);
        }
    }

    private sealed class DelayedContent(string json) : HttpContent
    {
        internal TaskCompletionSource Started { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        protected override bool TryComputeLength(out long length) { length = 0; return false; }
        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) => throw new NotSupportedException();
        protected override Task<Stream> CreateContentReadStreamAsync(CancellationToken cancellationToken) =>
            Task.FromResult<Stream>(new DelayedStream(Encoding.UTF8.GetBytes(json), this));
        private sealed class DelayedStream(byte[] bytes, DelayedContent owner) : MemoryStream(bytes)
        {
            public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
            {
                owner.Started.TrySetResult();
                await owner.Release.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
                return await base.ReadAsync(buffer, cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
