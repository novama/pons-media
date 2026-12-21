using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly;

namespace Pons.Internal;

// Linked only into provider packages. Registration settings are consumed before any handler is built.
internal static class ClientResilienceRegistration
{
    internal static readonly HttpRequestOptionsKey<bool> InteractiveReleaseSearch = new("Pons.InteractiveReleaseSearch");
    private static readonly TimeSpan ReleaseSearchTimeout = TimeSpan.FromSeconds(90);

    internal static void ConfigureInteractiveReleaseSearch(HttpStandardResilienceOptions options)
    {
        var shouldHandle = options.Retry.ShouldHandle;
        options.Retry.ShouldHandle = args => IsInteractiveSearch(args.Context)
            ? ValueTask.FromResult(false)
            : shouldHandle(args);
        options.AttemptTimeout.TimeoutGenerator = args => ValueTask.FromResult(IsInteractiveSearch(args.Context)
            ? ReleaseSearchTimeout : options.AttemptTimeout.Timeout);
        options.TotalRequestTimeout.TimeoutGenerator = args => ValueTask.FromResult(IsInteractiveSearch(args.Context)
            ? ReleaseSearchTimeout : options.TotalRequestTimeout.Timeout);
    }

    private static bool IsInteractiveSearch(Polly.ResilienceContext context) =>
        context.GetRequestMessage()?.Options.TryGetValue(InteractiveReleaseSearch, out var enabled) == true && enabled;
    internal static bool TryRegister(IServiceCollection services, string clientName, bool useStandardResilience)
    {
        var existing = services.FirstOrDefault(descriptor => descriptor.ServiceType == typeof(Registration) &&
            descriptor.ImplementationInstance is Registration registration && registration.ClientName == clientName);
        if (existing?.ImplementationInstance is Registration previous)
        {
            if (previous.UseStandardResilience != useStandardResilience)
            {
                throw new InvalidOperationException(
                    $"HttpClient '{clientName}' was already registered by Pons with " +
                    $"UseStandardResilience={previous.UseStandardResilience}. " +
                    "Register it once, or use matching registration options. " +
                    "Use Configure<TOptions> to adjust connection settings.");
            }
            return false;
        }
        services.AddSingleton(new Registration(clientName, useStandardResilience));
        return true;
    }

    internal static void Configure(IHttpClientBuilder client, bool useStandardResilience,
        Action<HttpStandardResilienceOptions>? configureSafety = null)
    {
        if (!useStandardResilience)
        {
            return;
        }
        client.AddStandardResilienceHandler(options =>
        {
            options.Retry.DisableForUnsafeHttpMethods();
            configureSafety?.Invoke(options);
        });
    }

    private sealed record Registration(string ClientName, bool UseStandardResilience);
}
