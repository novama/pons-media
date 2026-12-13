using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.Seerr.Tests;

public sealed class DiagnosticsTests : ClientDiagnosticsContract
{
    [Theory]
    [InlineData("movie", "GetMovieAsync")]
    [InlineData("tv", "GetTvAsync")]
    [InlineData("season", "GetSeasonAsync")]
    public async Task AmbiguousCatalog500_IsOneHttpFailureDespiteRetries(string resource, string operation)
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture("Pons.Seerr");
        using var handler = new Handler(_ => Reply("""{"message":"Unable to retrieve item."}""",
            HttpStatusCode.InternalServerError));
        using var services = Build(handler, logs);
        var client = services.GetRequiredService<ISeerrClient>();
        Func<Task> read = resource switch
        {
            "movie" => () => client.GetMovieAsync(7, cancellationToken: Token),
            "tv" => () => client.GetTvAsync(7, cancellationToken: Token),
            _ => () => client.GetSeasonAsync(7, 1, cancellationToken: Token),
        };

        var error = await Should.ThrowAsync<SeerrException>(read);

        error.StatusCode.ShouldBe(HttpStatusCode.InternalServerError);
        handler.Calls.ShouldBe(2);
        AssertLog(logs, operation, "HttpFailure");
        AssertSpan(stopped, root, operation, "HttpFailure");
    }

    protected override string Provider => "Seerr";
    protected override string Operation => "SearchAsync";
    protected override int EventId => 8001;
    protected override string ResponseJson => "{\"page\":1,\"totalPages\":1,\"totalResults\":0,\"results\":[]}";
    protected override Type ClientType => typeof(SeerrClient);
    protected override void Register(IServiceCollection services) => services.AddSeerr(o => { o.BaseAddress = new Uri("https://private-server.test/"); o.ApiKey = PrivateValue; });
    protected override void RegisterWithoutResilience(IServiceCollection services) =>
        services.AddSeerr(o => { o.BaseAddress = new Uri("https://private-server.test/"); o.ApiKey = PrivateValue; }, registration => registration.UseStandardResilience = false);
    protected override void ConfigureBodyTimeout(IServiceCollection services, TimeSpan timeout) =>
        services.Configure<SeerrOptions>(options => options.ResponseBodyTimeout = timeout);
    protected override Task Invoke(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<ISeerrClient>().SearchAsync(PrivateValue, cancellationToken: cancellationToken);
}
