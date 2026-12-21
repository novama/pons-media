using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.Radarr.Tests;

public sealed class DiagnosticsTests : ClientDiagnosticsContract
{
    [Fact]
    public async Task GrabRelease_DoesNotRecordTheGuidOrResponse()
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture("Pons.Radarr");
        using var handler = new Handler(_ => Reply(
            "{\"guid\":\"" + PrivateValue + "\",\"downloadUrl\":\"" + PrivateValue + "\"}",
            System.Net.HttpStatusCode.NotFound));
        using var services = Build(handler, logs);

        var error = await Should.ThrowAsync<RadarrException>(() =>
            services.GetRequiredService<IRadarrClient>().GrabReleaseAsync(PrivateValue, 3, Token));

        error.ToString().ShouldNotContain(PrivateValue);
        AssertLog(logs, nameof(IRadarrClient.GrabReleaseAsync), "HttpFailure");
        AssertSpan(stopped, root, nameof(IRadarrClient.GrabReleaseAsync), "HttpFailure");
        handler.Calls.ShouldBe(1);
    }

    [Theory]
    [InlineData("read", false)]
    [InlineData("read", true)]
    [InlineData("failed", false)]
    [InlineData("failed", true)]
    [InlineData("search", false)]
    [InlineData("search", true)]
    public async Task RecoveryOperations_RecordOnlySafeFields(string operation, bool rejected)
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture("Pons.Radarr");
        var body = operation switch
        {
            "read" => "[{\"id\":1987654321,\"title\":\"" + PrivateValue + "\"}]",
            "failed" => "{}",
            "search" => "{\"id\":1987654321,\"name\":\"MoviesSearch\",\"message\":\"" + PrivateValue + "\"}",
            _ => "{\"id\":1987654321,\"name\":\"SeasonSearch\",\"message\":\"" + PrivateValue + "\"}",
        };
        using var handler = new Handler(_ => rejected ? Reply(PrivateValue, System.Net.HttpStatusCode.Conflict) : Reply(body));
        using var services = Build(handler, logs);
        var client = services.GetRequiredService<IRadarrClient>();
        var name = operation switch
        {
            "read" => nameof(IRadarrClient.GetMoviesByTmdbIdAsync),
            "failed" => nameof(IRadarrClient.MarkHistoryItemFailedAsync),
            "search" => nameof(IRadarrClient.SearchMoviesAsync),
            _ => throw new ArgumentException("Unknown test operation.", nameof(operation)),
        };
        Func<Task> invoke = () => operation switch
        {
            "read" => client.GetMoviesByTmdbIdAsync(1987654321, Token),
            "failed" => client.MarkHistoryItemFailedAsync(1987654321, Token),
            "search" => client.SearchMoviesAsync([1987654321], Token),
            _ => throw new ArgumentException("Unknown test operation.", nameof(operation)),
        };

        if (rejected)
        {
            await Should.ThrowAsync<RadarrException>(invoke);
        }
        else
        {
            await invoke();
        }

        handler.Calls.ShouldBe(1);
        AssertLog(logs, name, rejected ? "HttpFailure" : "Success");
        AssertSpan(stopped, root, name, rejected ? "HttpFailure" : "Success");
        logs.Entries.Single().Text.ShouldNotContain("1987654321");
        Activity.Current.ShouldBeSameAs(root);
    }

    [Fact]
    public async Task SuccessfulHttpWithUnconfirmedMonitoring_IsNotLoggedAsSuccess()
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture("Pons.Radarr");
        using var handler = new Handler(attempt => Reply(attempt == 1 ? "{\"id\":7}" : "[{\"id\":7}]"));
        using var services = Build(handler, logs);

        await Should.ThrowAsync<RadarrException>(() =>
            services.GetRequiredService<IRadarrClient>().SetMovieMonitoredAsync(7, false, Token));

        handler.Calls.ShouldBe(2);
        AssertLog(logs, "SetMovieMonitoredAsync", "InvalidResponse");
        AssertSpan(stopped, root, "SetMovieMonitoredAsync", "InvalidResponse");
    }

    protected override string Provider => "Radarr";
    protected override string Operation => "LookupMoviesAsync";
    protected override int EventId => 4001;
    protected override string ResponseJson => "[]";
    protected override Type ClientType => typeof(RadarrClient);
    protected override void Register(IServiceCollection services) => services.AddRadarr(o => { o.BaseAddress = new Uri("https://private-server.test/"); o.ApiKey = PrivateValue; });
    protected override void RegisterWithoutResilience(IServiceCollection services) =>
        services.AddRadarr(o => { o.BaseAddress = new Uri("https://private-server.test/"); o.ApiKey = PrivateValue; }, registration => registration.UseStandardResilience = false);
    protected override void ConfigureBodyTimeout(IServiceCollection services, TimeSpan timeout) =>
        services.Configure<RadarrOptions>(options => options.ResponseBodyTimeout = timeout);
    protected override Task Invoke(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IRadarrClient>().LookupMoviesAsync(PrivateValue, cancellationToken);
    protected override IAsyncEnumerable<object> Enumerate(IServiceProvider services, CancellationToken token) =>
        services.GetRequiredService<IRadarrClient>().EnumerateQueueAsync(cancellationToken: token);
    protected override string EnumerationJson => "{\"records\":[{\"id\":1}],\"page\":1,\"pageSize\":50,\"totalRecords\":1}";
}
