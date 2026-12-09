using System.Net;
using System.Net.Http.Json;
using Pons.OpenSubtitles.Serialization;

namespace Pons.OpenSubtitles.Http;

/// <summary>
/// The session of an account: logs in when a request needs it, keeps the token and the address the login returned,
/// forgets a refused token so the next request logs in again, and logs out. Logins are spaced by at least one second,
/// and only one runs at a time; requests waiting for it share its token.
/// </summary>
internal sealed class OpenSubtitlesSession : IDisposable
{
    private const string RefusedMessage = "OpenSubtitles refused the user name or password; fix them and restart.";
    private static readonly TimeSpan LoginInterval = TimeSpan.FromSeconds(1);

    private readonly OpenSubtitlesTransport _transport;
    private readonly OpenSubtitlesOptions _options;
    private readonly RequestPacer _logins;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private SessionState _state;
    private bool _loginRefused;

    /// <summary>Initializes a new instance of the <see cref="OpenSubtitlesSession" /> class.</summary>
    /// <param name="transport">Sends the login and logout.</param>
    /// <param name="options">The settings, with the account.</param>
    /// <param name="time">The clock, for spacing logins.</param>
    public OpenSubtitlesSession(OpenSubtitlesTransport transport, OpenSubtitlesOptions options, TimeProvider time)
    {
        _transport = transport;
        _options = options;
        _logins = new RequestPacer(time, LoginInterval);
        _state = LoggedOut;
    }

    /// <summary>Gets the state now, without logging in.</summary>
    public SessionState Current => Volatile.Read(ref _state);

    private SessionState LoggedOut => new(null, WithSlash(_options.BaseAddress), null);

    /// <summary>Logs in if the settings have an account and there is no token yet.</summary>
    /// <param name="cancellationToken">Cancels the login.</param>
    /// <returns>The state to send the request with.</returns>
    /// <exception cref="OpenSubtitlesException">The login failed.</exception>
    public async ValueTask<SessionState> EnsureAsync(CancellationToken cancellationToken)
    {
        var state = Current;
        if (!_options.HasAccount || state.Token is not null)
        {
            return state;
        }

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            // Another request may have logged in while this one waited.
            state = Current;
            if (state.Token is not null)
            {
                return state;
            }

            if (_loginRefused)
            {
                throw new OpenSubtitlesException(HttpStatusCode.Unauthorized, RefusedMessage) { LoginRefused = true };
            }

            await _logins.WaitTurnAsync(cancellationToken).ConfigureAwait(false);
            state = await LogInAsync(cancellationToken).ConfigureAwait(false);
            Volatile.Write(ref _state, state);
            return state;
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>Forgets a token the API refused, unless another request already replaced it.</summary>
    /// <param name="token">The refused token.</param>
    /// <param name="cancellationToken">Cancels the wait for a login in progress.</param>
    /// <returns>A task that completes when the token is forgotten.</returns>
    public async Task ForgetAsync(string token, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var state = Current;
            if (state.Token == token)
            {
                Volatile.Write(ref _state, state with { Token = null });
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>Logs out, if logged in: the API destroys the token.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>A task that completes when the session is closed.</returns>
    /// <exception cref="OpenSubtitlesException">The API refused the logout for a reason other than an expired token.</exception>
    public async Task LogOutAsync(CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var state = Current;
            if (state.Token is not { } token)
            {
                return;
            }

            using var request = _transport.CreateRequest(HttpMethod.Delete, new Uri(state.BaseAddress, "logout"), null,
                token);
            using var response = await _transport.SendAsync(request, cancellationToken).ConfigureAwait(false);
            // A refused token is already gone.
            if (!response.IsSuccessStatusCode && response.StatusCode != HttpStatusCode.Unauthorized)
            {
                using var bodyTimeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                bodyTimeout.CancelAfter(_options.ResponseBodyTimeout);
                throw await OpenSubtitlesTransport.ErrorAsync(response, "logout", false, bodyTimeout.Token)
                    .ConfigureAwait(false);
            }

            Volatile.Write(ref _state, LoggedOut);
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _gate.Dispose();
        _logins.Dispose();
    }

    /// <summary>The address later requests go to: the login's <c>base_url</c> (a host or an address), else the configured one.</summary>
    /// <param name="baseUrl">The login's <c>base_url</c>.</param>
    /// <param name="configured">The configured address.</param>
    /// <returns>The address, ending with a slash.</returns>
    internal static Uri ResolveBaseAddress(string? baseUrl, Uri configured)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            return WithSlash(configured);
        }

        if (Uri.TryCreate(baseUrl, UriKind.Absolute, out var absolute) && absolute.Scheme is "https" or "http")
        {
            return WithSlash(absolute.AbsolutePath is "/" or "" ? new Uri(absolute, configured.AbsolutePath) : absolute);
        }

        var builder = new UriBuilder(configured) { Host = baseUrl.Trim().TrimEnd('/') };
        return WithSlash(builder.Uri);
    }

    /// <summary>Gives the address with a trailing slash, so relative paths are added to it.</summary>
    /// <param name="uri">The address.</param>
    /// <returns>The address, ending with a slash.</returns>
    internal static Uri WithSlash(Uri uri) =>
        uri.AbsoluteUri.EndsWith('/') ? uri : new Uri(uri.AbsoluteUri + "/");

    private async Task<SessionState> LogInAsync(CancellationToken cancellationToken)
    {
        var body = new LoginRequest(_options.Username!, _options.Password!);
        using var request = _transport.CreateRequest(HttpMethod.Post, new Uri(WithSlash(_options.BaseAddress), "login"),
            JsonContent.Create(body, OpenSubtitlesJsonContext.Default.LoginRequest), null);
        using var response = await _transport.SendAsync(request, cancellationToken).ConfigureAwait(false);
        using var bodyTimeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        bodyTimeout.CancelAfter(_options.ResponseBodyTimeout);
        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            _loginRefused = true;
            throw new OpenSubtitlesException(response.StatusCode, RefusedMessage) { LoginRefused = true };
        }

        if (!response.IsSuccessStatusCode)
        {
            throw await OpenSubtitlesTransport.ErrorAsync(response, "login", false, bodyTimeout.Token)
                .ConfigureAwait(false);
        }

        var login = await OpenSubtitlesTransport.ReadAsync(response, OpenSubtitlesJsonContext.Default.OpenSubtitlesLogin,
            "login", bodyTimeout.Token).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(login.Token))
        {
            throw new OpenSubtitlesException("OpenSubtitles answered the login without a token.");
        }

        return new SessionState(login.Token, ResolveBaseAddress(login.BaseUrl, _options.BaseAddress), login.User);
    }
}
