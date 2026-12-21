using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.Omdb.Tests;

public sealed class DiagnosticsTests : ClientDiagnosticsContract
{
    protected override string Provider => "Omdb";
    protected override string Operation => "SearchAsync";
    protected override int EventId => 9001;
    protected override string ResponseJson =>
        """{"Response":"True","Search":[{"Title":"private-value-that-must-not-be-recorded","imdbID":"tt1234567"}],"totalResults":"1"}""";
    protected override Type ClientType => typeof(OmdbClient);
    protected override void Register(IServiceCollection services) =>
        services.AddOmdb(o => { o.BaseAddress = new Uri("https://private-server.test/"); o.ApiKey = PrivateValue; });
    protected override void RegisterWithoutResilience(IServiceCollection services) =>
        services.AddOmdb(o => { o.BaseAddress = new Uri("https://private-server.test/"); o.ApiKey = PrivateValue; },
            registration => registration.UseStandardResilience = false);
    protected override void ConfigureBodyTimeout(IServiceCollection services, TimeSpan timeout) =>
        services.Configure<OmdbOptions>(options => options.ResponseBodyTimeout = timeout);
    protected override Task Invoke(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IOmdbClient>().SearchAsync(
            new OmdbSearchQuery { Title = PrivateValue }, cancellationToken);

    [Theory]
    [InlineData("id", false)]
    [InlineData("id", true)]
    [InlineData("title", false)]
    [InlineData("title", true)]
    public async Task DetailOperations_KeepPrivateValuesOutOfLogsAndSpans(string operation, bool rejected)
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture("Pons.Omdb");
        using var handler = new Handler(_ => Reply(rejected
            ? "{\"Response\":\"False\",\"Error\":\"" + PrivateValue + "\"}"
            : "{\"Response\":\"True\",\"Title\":\"" + PrivateValue + "\",\"imdbID\":\"tt1234567\"}"));
        using var services = Build(handler, logs);
        var client = services.GetRequiredService<IOmdbClient>();
        Func<Task> invoke = operation == "id"
            ? () => client.GetByImdbIdAsync("tt1234567", cancellationToken: Token)
            : () => client.GetByTitleAsync(new OmdbTitleQuery { Title = PrivateValue }, Token);

        if (rejected)
        {
            var error = await Should.ThrowAsync<OmdbException>(invoke);
            error.Message.ShouldNotContain(PrivateValue);
        }
        else
        {
            await invoke();
        }

        var name = operation == "id" ? "GetByImdbIdAsync" : "GetByTitleAsync";
        AssertLog(logs, name, rejected ? "ApiFailure" : "Success");
        AssertSpan(stopped, root, name, rejected ? "ApiFailure" : "Success");
        handler.Calls.ShouldBe(1);
        logs.Entries.Single().Text.ShouldNotContain("tt1234567");
    }
}
