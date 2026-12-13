using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Pons.Plex.Configuration;

namespace Pons.Plex;

/// <summary>Registers the Plex Media Server client.</summary>
public static class PlexServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        ///     Binds <see cref="PlexOptions" /> from a configuration section and registers <see cref="PlexClient" />.
        /// </summary>
        /// <param name="configuration">The configuration that has the section.</param>
        /// <param name="sectionName">The key of the section, such as <c>Plex</c>.</param>
        /// <returns>The services, for chaining.</returns>
        /// <remarks><inheritdoc cref="AddPlex(IServiceCollection, Action{PlexOptions})" path="/remarks" /></remarks>
        public IServiceCollection AddPlex(IConfiguration configuration, string sectionName)
        {
            ArgumentNullException.ThrowIfNull(configuration);
            ArgumentException.ThrowIfNullOrWhiteSpace(sectionName);
            return services.AddPlex(options => configuration.GetSection(sectionName).Bind(options));
        }

        /// <summary>Configures <see cref="PlexOptions" /> in code and registers <see cref="PlexClient" />.</summary>
        /// <param name="configure">Sets the options: the address, the token, the client id and the product.</param>
        /// <returns>The services, for chaining.</returns>
        /// <remarks>
        ///     The options are validated when the host starts (<see cref="OptionsValidationException" /> when one is
        ///     missing). The client's <see cref="HttpClient" /> (named <see cref="PlexClient.HttpClientName" />) has the
        ///     standard resilience pipeline: retries with backoff for 5xx, 429 and timeouts, a circuit breaker and
        ///     timeouts per attempt and in total.
        /// </remarks>
        public IServiceCollection AddPlex(Action<PlexOptions> configure)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configure);
            services.AddOptions<PlexOptions>().Configure(configure).ValidateDataAnnotations().ValidateOnStart();
            services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<PlexOptions>, PlexOptionsValidator>());
            // Each request would otherwise log four lines at Information; failures and retries still log.
            services.AddHttpClient<PlexClient>(PlexClient.HttpClientName).RemoveAllLoggers()
                .AddStandardResilienceHandler(options => options.Retry.DisableForUnsafeHttpMethods());
            services.TryAddTransient<IPlexClient>(provider => provider.GetRequiredService<PlexClient>());
            return services;
        }
    }
}
