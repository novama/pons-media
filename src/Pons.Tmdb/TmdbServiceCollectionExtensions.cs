using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Pons.Tmdb.Configuration;

namespace Pons.Tmdb;

/// <summary>Registers the TMDB client.</summary>
public static class TmdbServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        ///     Binds <see cref="TmdbOptions" /> from a configuration section and registers <see cref="TmdbClient" />.
        /// </summary>
        /// <param name="configuration">The configuration that has the section.</param>
        /// <param name="sectionName">The key of the section, such as <c>Tmdb</c>.</param>
        /// <returns>The services, for chaining.</returns>
        /// <remarks><inheritdoc cref="AddTmdb(IServiceCollection, Action{TmdbOptions})" path="/remarks" /></remarks>
        public IServiceCollection AddTmdb(IConfiguration configuration, string sectionName)
        {
            ArgumentNullException.ThrowIfNull(configuration);
            ArgumentException.ThrowIfNullOrWhiteSpace(sectionName);
            return services.AddTmdb(options => configuration.GetSection(sectionName).Bind(options));
        }

        /// <summary>Configures <see cref="TmdbOptions" /> in code and registers <see cref="TmdbClient" />.</summary>
        /// <param name="configure">Sets the options, at least <see cref="TmdbOptions.AccessToken" />.</param>
        /// <returns>The services, for chaining.</returns>
        /// <remarks>
        ///     The options are validated when the host starts (<see cref="OptionsValidationException" /> without an
        ///     access token). The client's <see cref="HttpClient" /> has the standard resilience pipeline: retries with
        ///     backoff for 5xx, 429 and timeouts, a circuit breaker and timeouts per attempt and in total.
        /// </remarks>
        public IServiceCollection AddTmdb(Action<TmdbOptions> configure)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configure);
            services.AddOptions<TmdbOptions>().Configure(configure).ValidateDataAnnotations().ValidateOnStart();
            services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<TmdbOptions>, TmdbOptionsValidator>());
            // Each request would otherwise log four lines at Information; failures and retries still log.
            services.AddHttpClient<TmdbClient>(TmdbClient.HttpClientName).RemoveAllLoggers()
                .AddStandardResilienceHandler(options => options.Retry.DisableForUnsafeHttpMethods());
            services.TryAddTransient<ITmdbClient>(provider => provider.GetRequiredService<TmdbClient>());
            return services;
        }
    }
}
