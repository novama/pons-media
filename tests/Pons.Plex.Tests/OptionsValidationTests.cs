using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Pons.Plex.Tests;

public sealed class OptionsValidationTests
{
    [Theory]
    [InlineData("relative")]
    [InlineData("ftp://api.test/")]
    [InlineData("https://api.test/?query=1")]
    [InlineData("https://api.test/#fragment")]
    public void BaseAddress_Invalid_FailsValidation(string address)
    {
        using var provider = Services(o => o.BaseAddress = new Uri(address, UriKind.RelativeOrAbsolute))
            .BuildServiceProvider();

        Should.Throw<OptionsValidationException>(() => provider.GetRequiredService<PlexClient>())
            .Message.ShouldContain("BaseAddress");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(4294967295L)]
    public void BodyTimeout_OutsideTimerRange_FailsValidation(long milliseconds)
    {
        using var provider = Services(o => o.ResponseBodyTimeout = TimeSpan.FromMilliseconds(milliseconds))
            .BuildServiceProvider();

        Should.Throw<OptionsValidationException>(() => provider.GetRequiredService<PlexClient>())
            .Message.ShouldContain("ResponseBodyTimeout");
    }

    private static ServiceCollection Services(Action<PlexOptions> configure)
    {
        var services = new ServiceCollection();
        services.AddPlex(o => { o.BaseAddress = new Uri("https://plex.test/"); o.Token = "token"; o.ClientIdentifier = "client"; o.Product = "Tests"; configure(o); });
        return services;
    }
}
