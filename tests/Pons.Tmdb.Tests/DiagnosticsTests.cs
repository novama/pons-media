using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.Tmdb.Tests;

public sealed class DiagnosticsTests : ClientDiagnosticsContract
{
    protected override string Provider => "Tmdb";
    protected override string Operation => "SearchMoviesAsync";
    protected override int EventId => 1001;
    protected override string ResponseJson => "{\"page\":1,\"total_pages\":1,\"total_results\":0,\"results\":[]}";
    protected override Type ClientType => typeof(TmdbClient);
    protected override void Register(IServiceCollection services) => services.AddTmdb(o => { o.AccessToken = PrivateValue; });
    protected override void RegisterWithoutResilience(IServiceCollection services) =>
        services.AddTmdb(o => { o.AccessToken = PrivateValue; }, registration => registration.UseStandardResilience = false);
    protected override void ConfigureBodyTimeout(IServiceCollection services, TimeSpan timeout) =>
        services.Configure<TmdbOptions>(options => options.ResponseBodyTimeout = timeout);
    protected override Task Invoke(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<ITmdbClient>().SearchMoviesAsync(PrivateValue, cancellationToken: cancellationToken);
}
