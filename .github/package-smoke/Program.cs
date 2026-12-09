using System.Net;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Pons.OpenSubtitles;
using Pons.Plex;
using Pons.Tmdb;

var services = new ServiceCollection();
services.AddTmdb(o =>
{
    o.AccessToken = "test";
    o.ResponseBodyTimeout = TimeSpan.FromSeconds(1);
});
services.AddPlex(o =>
{
    o.BaseAddress = new Uri("https://plex.test/");
    o.Token = "test";
    o.ClientIdentifier = "test";
    o.Product = "PackageSmoke";
    o.ResponseBodyTimeout = TimeSpan.FromSeconds(1);
});
services.AddOpenSubtitles(o =>
{
    o.ApiKey = "test";
    o.UserAgent = "PackageSmoke v1";
    o.MinRequestInterval = TimeSpan.Zero;
    o.ResponseBodyTimeout = TimeSpan.FromSeconds(1);
});
services.AddHttpClient(TmdbClient.HttpClientName)
    .ConfigurePrimaryHttpMessageHandler(() => new JsonHandler("{}"));
services.AddHttpClient(PlexClient.HttpClientName)
    .ConfigurePrimaryHttpMessageHandler(() => new JsonHandler("""{"MediaContainer":{}}"""));
services.AddHttpClient(OpenSubtitlesClient.HttpClientName)
    .ConfigurePrimaryHttpMessageHandler(() => new JsonHandler("""{"data":[]}"""));
using var provider = services.BuildServiceProvider(new ServiceProviderOptions
{
    ValidateOnBuild = true,
    ValidateScopes = true,
});
provider.GetRequiredService<IStartupValidator>().Validate();
using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(15));
if (await provider.GetRequiredService<TmdbClient>().GetMovieAsync(1, deadline.Token) is null)
{
    throw new InvalidOperationException("The packed TMDB client returned no movie.");
}

await provider.GetRequiredService<PlexClient>().GetIdentityAsync(deadline.Token);
if ((await provider.GetRequiredService<OpenSubtitlesClient>().GetLanguagesAsync(deadline.Token)).Count != 0)
{
    throw new InvalidOperationException("The packed OpenSubtitles client returned unexpected languages.");
}

var section = new PlexLibrarySection { Locations = [new PlexLocation { Path = "/Movies" }] };
if (section.Contains("/movies/a.mkv", caseSensitive: true) || !section.Contains("/movies/a.mkv"))
{
    throw new InvalidOperationException("The packed path-matching API returned an unexpected result.");
}

var invalid = new ServiceCollection();
invalid.AddOpenSubtitles(o => { o.ApiKey = "test"; o.UserAgent = "PackageSmoke v1"; o.Username = "someone"; });
using var invalidProvider = invalid.BuildServiceProvider();
try
{
    invalidProvider.GetRequiredService<IStartupValidator>().Validate();
    throw new InvalidOperationException("Incomplete credentials passed startup validation.");
}
catch (OptionsValidationException)
{
    Console.WriteLine("Startup rejected incomplete credentials as expected.");
}

Console.WriteLine("Package smoke test passed: all three clients, public APIs and startup validation.");

sealed class JsonHandler(string json) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
    {
        Content = new StringContent(json, Encoding.UTF8, "application/json"),
    });
}
