using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Pons.OpenSubtitles.Tests;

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

        Should.Throw<OptionsValidationException>(() => provider.GetRequiredService<OpenSubtitlesClient>())
            .Message.ShouldContain("BaseAddress");
    }

    [Theory]
    [InlineData("someone", null)]
    [InlineData(null, "password")]
    [InlineData(" ", "password")]
    public void Credentials_Incomplete_FailValidation(string? username, string? password)
    {
        using var provider = Services(o => { o.Username = username; o.Password = password; }).BuildServiceProvider();

        var error = Should.Throw<OptionsValidationException>(() => provider.GetRequiredService<OpenSubtitlesClient>());

        error.Message.ShouldContain("Username and Password");
    }

    [Fact]
    public void UserAgent_Malformed_FailsValidation()
    {
        using var provider = Services(o => o.UserAgent = "invalid (").BuildServiceProvider();

        Should.Throw<OptionsValidationException>(() => provider.GetRequiredService<OpenSubtitlesClient>())
            .Message.ShouldContain("UserAgent");
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4294967295L)]
    public void Interval_OutsideTimerRange_FailsValidation(long milliseconds)
    {
        using var provider = Services(o => o.MinRequestInterval = TimeSpan.FromMilliseconds(milliseconds))
            .BuildServiceProvider();

        Should.Throw<OptionsValidationException>(() => provider.GetRequiredService<OpenSubtitlesClient>())
            .Message.ShouldContain("MinRequestInterval");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(4294967295L)]
    public void BodyTimeout_OutsideTimerRange_FailsValidation(long milliseconds)
    {
        using var provider = Services(o => o.ResponseBodyTimeout = TimeSpan.FromMilliseconds(milliseconds))
            .BuildServiceProvider();

        Should.Throw<OptionsValidationException>(() => provider.GetRequiredService<OpenSubtitlesClient>())
            .Message.ShouldContain("ResponseBodyTimeout");
    }

    [Fact]
    public void AnonymousAccess_WithZeroPacing_IsValid()
    {
        using var provider = Services(o => o.MinRequestInterval = TimeSpan.Zero).BuildServiceProvider();

        provider.GetRequiredService<OpenSubtitlesClient>().ShouldNotBeNull();
    }

    private static ServiceCollection Services(Action<OpenSubtitlesOptions> configure)
    {
        var services = new ServiceCollection();
        services.AddOpenSubtitles(o => { o.ApiKey = "key"; o.UserAgent = "Tests v1"; configure(o); });
        return services;
    }
}
