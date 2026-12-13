using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.OpenSubtitles.Tests;

public sealed class DiagnosticsTests : ClientDiagnosticsContract
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task LoginRejection_RecordsOnlyTheOuterOperationWithoutCredentialsOrException(bool useStandardResilience)
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture("Pons.OpenSubtitles");
        using var handler = new Handler(_ => Reply(PrivateValue, HttpStatusCode.Unauthorized));
        using var services = Build(handler, logs, configure: services => services.Configure<OpenSubtitlesOptions>(options =>
        {
            options.Username = PrivateValue;
            options.Password = PrivateValue;
        }), useStandardResilience: useStandardResilience);

        var error = await Should.ThrowAsync<OpenSubtitlesException>(() => Invoke(services, Token));

        error.LoginRefused.ShouldBeTrue();
        handler.Calls.ShouldBe(1);
        AssertLog(logs, Operation, "HttpFailure");
        AssertSpan(stopped, root, Operation, "HttpFailure");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AuthenticationRenewal_IsIncludedInOneLogicalOperation(bool useStandardResilience)
    {
        using var root = new Activity("test-root").Start();
        var stopped = new ConcurrentQueue<Activity>();
        using var listener = Listen(root, stopped);
        ActivitySource.AddActivityListener(listener);
        using var logs = new Capture("Pons.OpenSubtitles");
        using var handler = new Handler(attempt => attempt switch
        {
            1 or 3 => Reply("{\"token\":\"" + PrivateValue + "\"}"),
            2 => Reply(PrivateValue, HttpStatusCode.Unauthorized),
            _ => Reply(ResponseJson),
        });
        using var services = Build(handler, logs, configure: services => services.Configure<OpenSubtitlesOptions>(options =>
        {
            options.Username = PrivateValue;
            options.Password = PrivateValue;
        }), useStandardResilience: useStandardResilience);

        await Invoke(services, Token);

        handler.Calls.ShouldBe(4);
        AssertLog(logs, Operation, "Success");
        AssertSpan(stopped, root, Operation, "Success");
    }

    protected override string Provider => "OpenSubtitles";
    protected override string Operation => "SearchAsync";
    protected override int EventId => 2001;
    protected override string ResponseJson => "{\"page\":1,\"total_pages\":1,\"total_count\":0,\"data\":[]}";
    protected override Type ClientType => typeof(OpenSubtitlesClient);
    protected override void Register(IServiceCollection services) => services.AddOpenSubtitles(o => { o.ApiKey = PrivateValue; o.UserAgent = PrivateValue + "/1"; o.MinRequestInterval = TimeSpan.Zero; });
    protected override void RegisterWithoutResilience(IServiceCollection services) =>
        services.AddOpenSubtitles(o => { o.ApiKey = PrivateValue; o.UserAgent = PrivateValue + "/1"; o.MinRequestInterval = TimeSpan.Zero; }, registration => registration.UseStandardResilience = false);
    protected override void ConfigureBodyTimeout(IServiceCollection services, TimeSpan timeout) =>
        services.Configure<OpenSubtitlesOptions>(options => options.ResponseBodyTimeout = timeout);
    protected override Task Invoke(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IOpenSubtitlesClient>().SearchAsync(new SubtitleSearch { Query = PrivateValue, Languages = ["en"] }, cancellationToken);
    protected override IAsyncEnumerable<object> Enumerate(IServiceProvider services, CancellationToken token) =>
        services.GetRequiredService<IOpenSubtitlesClient>().EnumerateSubtitlesAsync(new SubtitleSearch { Query = PrivateValue, Languages = ["en"] }, cancellationToken: token);
    protected override string EnumerationJson => "{\"page\":1,\"total_pages\":1,\"total_count\":1,\"data\":[{\"id\":\"private-value-that-must-not-be-recorded\",\"attributes\":{}}]}";
}
