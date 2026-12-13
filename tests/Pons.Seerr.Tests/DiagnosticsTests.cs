using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.Seerr.Tests;

public sealed class DiagnosticsTests : ClientDiagnosticsContract
{
    protected override string Provider => "Seerr";
    protected override string Operation => "SearchAsync";
    protected override int EventId => 8001;
    protected override string ResponseJson => "{\"page\":1,\"totalPages\":1,\"totalResults\":0,\"results\":[]}";
    protected override Type ClientType => typeof(SeerrClient);
    protected override void Register(IServiceCollection services) => services.AddSeerr(o => { o.BaseAddress = new Uri("https://private-server.test/"); o.ApiKey = PrivateValue; });
    protected override void ConfigureBodyTimeout(IServiceCollection services, TimeSpan timeout) =>
        services.Configure<SeerrOptions>(options => options.ResponseBodyTimeout = timeout);
    protected override Task Invoke(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<ISeerrClient>().SearchAsync(PrivateValue, cancellationToken: cancellationToken);
}
