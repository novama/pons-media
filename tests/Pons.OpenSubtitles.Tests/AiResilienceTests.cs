using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;

namespace Pons.OpenSubtitles.Tests;

public sealed class AiResilienceTests
{
    [Theory]
    [InlineData("translate")]
    [InlineData("transcribe")]
    [InlineData("detect_language_text")]
    [InlineData("detect_language_audio")]
    [InlineData("detect_language")]
    [InlineData("download")]
    public async Task PaidPost_TransientFailure_IsNotRetriedByTheRegisteredPipeline(string operation)
    {
        const string api = "https://api.opensubtitles.com/api/v1/";
        using var handler = new RecordedOpenSubtitlesHandler()
            .Route(HttpMethod.Post, api + "login", "login.json")
            .Answer(HttpMethod.Post, api + "ai/" + operation, HttpStatusCode.ServiceUnavailable, "{}");
        var services = new ServiceCollection();
        services.AddOpenSubtitles(o =>
        {
            o.ApiKey = "key";
            o.UserAgent = "Tests v1";
            o.Username = "user";
            o.Password = "password";
            o.MinRequestInterval = TimeSpan.Zero;
        });
        services.AddHttpClient(OpenSubtitlesClient.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);
        services.Configure<HttpStandardResilienceOptions>(OpenSubtitlesClient.HttpClientName + "-standard", o =>
        {
            o.Retry.Delay = TimeSpan.Zero;
            o.Retry.UseJitter = false;
            o.Retry.MaxRetryAttempts = 1;
        });
        using var provider = services.BuildServiceProvider();
        var client = provider.GetRequiredService<IOpenSubtitlesClient>();
        var file = new AiFile { FileName = "example.srt", Content = new byte[] { 1 } };
        var media = new AiTranscriptionRequest { Api = "provider", Language = "en", File = file };
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        deadline.CancelAfter(TimeSpan.FromSeconds(5));
        Func<Task> submit = operation switch
        {
            "translate" => () => client.TranslateAsync(new AiTranslationRequest
            {
                Api = "provider",
                TranslateTo = "de",
                File = file,
            }, deadline.Token),
            "transcribe" => () => client.TranscribeAsync(media, deadline.Token),
            "detect_language_text" => () => client.DetectSubtitleLanguageAsync(file, deadline.Token),
            "detect_language_audio" => () => client.DetectAudioLanguageAsync(media, deadline.Token),
            "detect_language" => () => client.DetectLanguageAsync(new AiLanguageDetectionRequest { File = file },
                deadline.Token),
            _ => () => client.StartAiDownloadAsync(new AiDownloadRequest { File = file }, deadline.Token),
        };

        var error = await Should.ThrowAsync<OpenSubtitlesException>(submit);

        error.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        handler.Requests.Count.ShouldBe(2); // exactly one login and one submission
    }
}
