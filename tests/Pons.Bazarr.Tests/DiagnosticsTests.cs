using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.Bazarr.Tests;

public sealed class DiagnosticsTests : ClientDiagnosticsContract
{
    protected override string Provider => "Bazarr";
    protected override string Operation => "GetMoviesAsync";
    protected override int EventId => 6001;
    protected override string ResponseJson => "{\"data\":[],\"total\":0}";
    protected override Type ClientType => typeof(BazarrClient);
    protected override void Register(IServiceCollection services) => services.AddBazarr(o => { o.BaseAddress = new Uri("https://private-server.test/"); o.ApiKey = PrivateValue; });
    protected override void RegisterWithoutResilience(IServiceCollection services) =>
        services.AddBazarr(o => { o.BaseAddress = new Uri("https://private-server.test/"); o.ApiKey = PrivateValue; }, registration => registration.UseStandardResilience = false);
    protected override void ConfigureBodyTimeout(IServiceCollection services, TimeSpan timeout) =>
        services.Configure<BazarrOptions>(options => options.ResponseBodyTimeout = timeout);
    protected override Task Invoke(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IBazarrClient>().GetMoviesAsync(cancellationToken: cancellationToken);
    protected override IAsyncEnumerable<object> Enumerate(IServiceProvider services, CancellationToken token) =>
        services.GetRequiredService<IBazarrClient>().EnumerateMoviesAsync(cancellationToken: token);
    protected override string EnumerationJson => "{\"data\":[{\"radarrId\":1}],\"total\":1}";
}
