using System.Collections.Concurrent;
using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Logging;

namespace Pons.Plex.Tests;

public sealed class ResilienceLoggingTests
{
    [Theory]
    [InlineData(LogLevel.Information)]
    [InlineData(LogLevel.Warning)]
    public async Task ApplicationPollyFilter_SuppressesHealthyAttemptsButRetainsRetryWarnings(LogLevel minimum)
    {
        using var capture = new Capture();
        using var handler = new Handler();
        var services = new ServiceCollection();
        services.AddLogging(builder => builder.SetMinimumLevel(LogLevel.Information)
            .AddFilter("Polly", minimum).AddProvider(capture));
        services.AddPlex(options =>
        {
            options.BaseAddress = new Uri("https://example.test/");
            options.Token = "test-token";
            options.ClientIdentifier = "tests";
            options.Product = "Tests";
        });
        services.AddHttpClient(PlexClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        services.Configure<HttpStandardResilienceOptions>(PlexClient.HttpClientName + "-standard", options =>
        {
            options.Retry.Delay = TimeSpan.Zero;
            options.Retry.UseJitter = false;
            options.Retry.MaxRetryAttempts = 1;
        });
        using var provider = services.BuildServiceProvider();

        await provider.GetRequiredService<IPlexClient>().GetIdentityAsync(TestContext.Current.CancellationToken);

        handler.Calls.ShouldBe(2);
        capture.Entries.Any(entry => entry.Level == LogLevel.Information && entry.Id.Name == "ExecutionAttempt")
            .ShouldBe(minimum == LogLevel.Information);
        capture.Entries.Any(entry => entry.Level == LogLevel.Warning && entry.EventName == "OnRetry").ShouldBeTrue();
        capture.Entries.All(entry => entry.Level >= minimum).ShouldBeTrue();
    }

    private sealed class Handler : HttpMessageHandler
    {
        internal int Calls { get; private set; }
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            return Task.FromResult(new HttpResponseMessage(Calls == 1 ? HttpStatusCode.ServiceUnavailable : HttpStatusCode.OK)
            {
                Content = new StringContent("""{"MediaContainer":{"machineIdentifier":"example"}}"""),
            });
        }
    }

    private sealed class Capture : ILoggerProvider
    {
        internal ConcurrentQueue<Entry> Entries { get; } = new();
        public ILogger CreateLogger(string categoryName) => new Logger(this, categoryName == "Polly");
        public void Dispose() { }

        private sealed class Logger(Capture capture, bool polly) : ILogger
        {
            public bool IsEnabled(LogLevel logLevel) => polly;
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
                Func<TState, Exception?, string> formatter)
            {
                if (polly)
                {
                    var fields = (IEnumerable<KeyValuePair<string, object?>>)state!;
                    capture.Entries.Enqueue(new Entry(logLevel, eventId,
                        fields.FirstOrDefault(field => field.Key == "EventName").Value as string));
                }
            }
        }
    }

    private sealed record Entry(LogLevel Level, EventId Id, string? EventName);
}
