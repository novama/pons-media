using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.Radarr.Tests;

public sealed class DiagnosticsTests : ClientDiagnosticsContract
{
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
