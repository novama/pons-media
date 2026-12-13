using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.Sonarr.Tests;

public sealed class DiagnosticsTests : ClientDiagnosticsContract
{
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
