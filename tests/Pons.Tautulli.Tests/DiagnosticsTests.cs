using Microsoft.Extensions.DependencyInjection;
using System.Collections.Concurrent;
using System.Diagnostics;
using Pons.Testing;

namespace Pons.Tautulli.Tests;

public sealed class DiagnosticsTests : ClientDiagnosticsContract
{
    [Theory]
    [InlineData("{}", "InvalidResponse")]
    [InlineData("{\"response\":{\"result\":\"success\",\"data\":null}}", "InvalidResponse")]
    [InlineData("{\"response\":{\"result\":\"error\"}}", "ApiFailure")]
    public async Task HttpSuccess_DistinguishesApiRefusalFromIncompleteData(string json, string outcome)
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture("Pons.Tautulli");
        using var handler = new Handler(_ => Reply(json));
        using var services = Build(handler, logs);

        await Should.ThrowAsync<TautulliException>(() => Invoke(services, Token));

        AssertLog(logs, Operation, outcome);
        AssertSpan(stopped, root, Operation, outcome);
    }

    protected override string Provider => "Tautulli";
    protected override string Operation => "GetActivityAsync";
    protected override int EventId => 7001;
    protected override string ResponseJson => "{\"response\":{\"result\":\"success\",\"data\":{\"stream_count\":0,\"sessions\":[]}}}";
    protected override Type ClientType => typeof(TautulliClient);
    protected override void Register(IServiceCollection services) => services.AddTautulli(o => { o.BaseAddress = new Uri("https://private-server.test/"); o.ApiKey = PrivateValue; });
    protected override void RegisterWithoutResilience(IServiceCollection services) =>
        services.AddTautulli(o => { o.BaseAddress = new Uri("https://private-server.test/"); o.ApiKey = PrivateValue; }, registration => registration.UseStandardResilience = false);
    protected override void ConfigureBodyTimeout(IServiceCollection services, TimeSpan timeout) =>
        services.Configure<TautulliOptions>(options => options.ResponseBodyTimeout = timeout);
    protected override Task Invoke(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<ITautulliClient>().GetActivityAsync(cancellationToken);
}
