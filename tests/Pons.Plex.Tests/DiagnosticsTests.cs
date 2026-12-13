using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.Plex.Tests;

public sealed class DiagnosticsTests : ClientDiagnosticsContract
{
    protected override string Provider => "Plex";
    protected override string Operation => "SearchAsync";
    protected override int EventId => 3001;
    protected override string ResponseJson => "{\"MediaContainer\":{\"Hub\":[]}}";
    protected override Type ClientType => typeof(PlexClient);
    protected override void Register(IServiceCollection services) => services.AddPlex(o => { o.BaseAddress = new Uri("https://private-server.test/"); o.Token = PrivateValue; o.ClientIdentifier = PrivateValue; o.Product = PrivateValue; });
    protected override void RegisterWithoutResilience(IServiceCollection services) =>
        services.AddPlex(o => { o.BaseAddress = new Uri("https://private-server.test/"); o.Token = PrivateValue; o.ClientIdentifier = PrivateValue; o.Product = PrivateValue; }, registration => registration.UseStandardResilience = false);
    protected override void ConfigureBodyTimeout(IServiceCollection services, TimeSpan timeout) =>
        services.Configure<PlexOptions>(options => options.ResponseBodyTimeout = timeout);
    protected override Task Invoke(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IPlexClient>().SearchAsync(PrivateValue, cancellationToken: cancellationToken);
}
