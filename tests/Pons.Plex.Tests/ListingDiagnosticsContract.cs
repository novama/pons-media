using Microsoft.Extensions.DependencyInjection;
using Pons.Testing;

namespace Pons.Plex.Tests;

public abstract class ListingDiagnosticsContract : ClientDiagnosticsContract
{
    protected override string Provider => "Plex";
    protected override int EventId => 3001;
    protected override string ResponseJson => """{"MediaContainer":{"Metadata":[],"totalSize":0}}""";
    protected override Type ClientType => typeof(PlexClient);
    protected override void Register(IServiceCollection services) => services.AddPlex(Configure);
    protected override void RegisterWithoutResilience(IServiceCollection services) =>
        services.AddPlex(Configure, registration => registration.UseStandardResilience = false);
    protected override void ConfigureBodyTimeout(IServiceCollection services, TimeSpan timeout) =>
        services.Configure<PlexOptions>(options => options.ResponseBodyTimeout = timeout);

    protected override Task Invoke(IServiceProvider services, CancellationToken cancellationToken)
    {
        var client = services.GetRequiredService<IPlexClient>();
        return Operation switch
        {
            "QuerySectionItemsAsync" => client.QuerySectionItemsAsync(123,
                new() { IncludeGuids = true, Type = PlexMetadataType.Episode }, cancellationToken),
            "GetChildrenAsync" => client.GetChildrenAsync(PrivateValue, new() { IncludeGuids = true }, cancellationToken),
            _ => client.GetAllLeavesAsync(PrivateValue, new() { IncludeGuids = true }, cancellationToken),
        };
    }

    private static void Configure(PlexOptions options)
    {
        options.BaseAddress = new Uri("https://private-server.test/");
        options.Token = PrivateValue;
        options.ClientIdentifier = PrivateValue;
        options.Product = PrivateValue;
    }
}
