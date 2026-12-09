namespace Pons.OpenSubtitles.Http;

/// <summary>Paces each HTTP attempt, including retries, through the application's shared pacer.</summary>
internal sealed class RequestPacingHandler(RequestPacer pacer) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        await pacer.WaitTurnAsync(cancellationToken).ConfigureAwait(false);
        return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
    }
}
