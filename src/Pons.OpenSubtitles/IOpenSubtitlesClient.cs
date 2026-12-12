namespace Pons.OpenSubtitles;

/// <summary>Describes the operations supported by the OpenSubtitles client.</summary>
public partial interface IOpenSubtitlesClient : IDisposable
{
    /// <summary>Gets the account that logged in, once logged in.</summary>
    OpenSubtitlesUser? User { get; }

    /// <summary>Logs in with the account of the settings, if not logged in yet.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The account; <see langword="null" /> when the settings have no account.</returns>
    /// <exception cref="OpenSubtitlesException">The login failed (<see cref="OpenSubtitlesException.LoginRefused" /> for wrong credentials).</exception>
    Task<OpenSubtitlesUser?> LoginAsync(CancellationToken cancellationToken = default);

    /// <summary>Logs out, if logged in: the API destroys the token. A later request logs in again.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>A task that completes when the session is closed.</returns>
    /// <exception cref="OpenSubtitlesException">The API refused the logout for a reason other than an expired token.</exception>
    Task LogoutAsync(CancellationToken cancellationToken = default);

    /// <summary>Gets the account and its download quota today, without spending a download. Needs an account.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The account and its quota.</returns>
    /// <exception cref="OpenSubtitlesException">The API refused the request, as it does without an account.</exception>
    Task<OpenSubtitlesUserInfo> GetUserInfoAsync(CancellationToken cancellationToken = default);

    /// <summary>Gets the languages subtitles can be in, with the codes <see cref="SubtitleSearch.Languages" /> takes.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The languages.</returns>
    /// <exception cref="OpenSubtitlesException">The API refused the request.</exception>
    Task<IReadOnlyList<SubtitleLanguage>> GetLanguagesAsync(CancellationToken cancellationToken = default);

    /// <summary>Searches movies, series and episodes by title or id, with how many subtitles each has.</summary>
    /// <param name="search">What to search.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The features found.</returns>
    /// <exception cref="ArgumentException">The search has nothing to search by.</exception>
    /// <exception cref="OpenSubtitlesException">The API refused the request.</exception>
    Task<IReadOnlyList<Feature>> SearchFeaturesAsync(FeatureSearch search,
        CancellationToken cancellationToken = default);

    /// <summary>Reads what the name of a video file tells: title, year, season, episode, resolution, source, group.</summary>
    /// <param name="fileName">The file name, such as <c>Breaking.Bad.S05E14.720p.HDTV.x264-EVOLVE.mkv</c>.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>What the API's guessit found.</returns>
    /// <exception cref="OpenSubtitlesException">The API refused the request.</exception>
    Task<FileNameGuess> GuessFileNameAsync(string fileName, CancellationToken cancellationToken = default);

    /// <summary>Searches subtitles.</summary>
    /// <param name="search">What to search.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>A page of results.</returns>
    /// <exception cref="ArgumentException">A search parameter or parameter combination is invalid.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The search page is below one.</exception>
    /// <exception cref="OpenSubtitlesException">The API refused the request.</exception>
    Task<SubtitlePage> SearchAsync(SubtitleSearch search, CancellationToken cancellationToken = default);

    /// <summary>Asks for the download link of a subtitle file. This is what counts against the download quota.</summary>
    /// <param name="fileId">The <see cref="SubtitleFile.FileId" />.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The link and the quota left.</returns>
    /// <exception cref="OpenSubtitlesException">
    ///     The API refused it; <see cref="OpenSubtitlesException.QuotaExceeded" /> when the quota is used up.
    /// </exception>
    Task<SubtitleDownload> GetDownloadAsync(int fileId, CancellationToken cancellationToken = default);

    /// <summary>Fetches the file of a download link (UTF-8 text).</summary>
    /// <param name="download">The answer of <see cref="GetDownloadAsync" />.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The bytes of the file.</returns>
    /// <exception cref="OpenSubtitlesException">The link did not give a file, or the file exceeds 10 MiB.</exception>
    Task<byte[]> DownloadFileAsync(SubtitleDownload download, CancellationToken cancellationToken = default);
}
