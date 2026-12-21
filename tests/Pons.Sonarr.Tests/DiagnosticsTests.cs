using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.Sonarr.Tests;

public sealed class DiagnosticsTests : ClientDiagnosticsContract
{
    [Fact]
    public async Task GrabRelease_DoesNotRecordTheGuidOrResponse()
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture("Pons.Sonarr");
        using var handler = new Handler(_ => Reply(
            "{\"guid\":\"" + PrivateValue + "\",\"downloadUrl\":\"" + PrivateValue + "\"}",
            System.Net.HttpStatusCode.NotFound));
        using var services = Build(handler, logs);

        var error = await Should.ThrowAsync<SonarrException>(() =>
            services.GetRequiredService<ISonarrClient>().GrabReleaseAsync(PrivateValue, 3, Token));

        error.ToString().ShouldNotContain(PrivateValue);
        AssertLog(logs, nameof(ISonarrClient.GrabReleaseAsync), "HttpFailure");
        AssertSpan(stopped, root, nameof(ISonarrClient.GrabReleaseAsync), "HttpFailure");
        handler.Calls.ShouldBe(1);
    }

    [Theory]
    [InlineData("read", false)]
    [InlineData("read", true)]
    [InlineData("failed", false)]
    [InlineData("failed", true)]
    [InlineData("search", false)]
    [InlineData("search", true)]
    [InlineData("season", false)]
    [InlineData("season", true)]
    public async Task RecoveryOperations_RecordOnlySafeFields(string operation, bool rejected)
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture("Pons.Sonarr");
        var body = operation switch
        {
            "read" => "[{\"id\":1987654321,\"title\":\"" + PrivateValue + "\"}]",
            "failed" => "{}",
            "search" => "{\"id\":1987654321,\"name\":\"EpisodeSearch\",\"message\":\"" + PrivateValue + "\"}",
            _ => "{\"id\":1987654321,\"name\":\"SeasonSearch\",\"message\":\"" + PrivateValue + "\"}",
        };
        using var handler = new Handler(_ => rejected ? Reply(PrivateValue, System.Net.HttpStatusCode.Conflict) : Reply(body));
        using var services = Build(handler, logs);
        var client = services.GetRequiredService<ISonarrClient>();
        var name = operation switch
        {
            "read" => nameof(ISonarrClient.GetSeriesByTvdbIdAsync),
            "failed" => nameof(ISonarrClient.MarkHistoryItemFailedAsync),
            "search" => nameof(ISonarrClient.SearchEpisodesAsync),
            _ => nameof(ISonarrClient.SearchSeasonAsync),
        };
        Func<Task> invoke = () => operation switch
        {
            "read" => client.GetSeriesByTvdbIdAsync(1987654321, Token),
            "failed" => client.MarkHistoryItemFailedAsync(1987654321, Token),
            "search" => client.SearchEpisodesAsync([1987654321], Token),
            _ => client.SearchSeasonAsync(1987654321, 0, Token),
        };

        if (rejected)
        {
            await Should.ThrowAsync<SonarrException>(invoke);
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

    protected override string Provider => "Sonarr";
    protected override string Operation => "LookupSeriesAsync";
    protected override int EventId => 5001;
    protected override string ResponseJson => "[]";
    protected override Type ClientType => typeof(SonarrClient);
    protected override void Register(IServiceCollection services) => services.AddSonarr(o => { o.BaseAddress = new Uri("https://private-server.test/"); o.ApiKey = PrivateValue; });
    protected override void RegisterWithoutResilience(IServiceCollection services) =>
        services.AddSonarr(o => { o.BaseAddress = new Uri("https://private-server.test/"); o.ApiKey = PrivateValue; }, registration => registration.UseStandardResilience = false);
    protected override void ConfigureBodyTimeout(IServiceCollection services, TimeSpan timeout) =>
        services.Configure<SonarrOptions>(options => options.ResponseBodyTimeout = timeout);
    protected override Task Invoke(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<ISonarrClient>().LookupSeriesAsync(PrivateValue, cancellationToken);
    protected override IAsyncEnumerable<object> Enumerate(IServiceProvider services, CancellationToken token) =>
        services.GetRequiredService<ISonarrClient>().EnumerateQueueAsync(cancellationToken: token);
    protected override string EnumerationJson => "{\"records\":[{\"id\":1}],\"page\":1,\"pageSize\":50,\"totalRecords\":1}";
}
