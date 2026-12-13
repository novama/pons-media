using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;

namespace Pons.Internal;

// Linked only into provider packages. Registration settings are consumed before any handler is built.
internal static class ClientResilienceRegistration
{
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
}
