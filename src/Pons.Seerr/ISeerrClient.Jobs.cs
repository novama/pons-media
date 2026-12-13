namespace Pons.Seerr;

public partial interface ISeerrClient
{
    /// <summary>Reads recurring background jobs and their server-reported execution state.</summary>
    /// <param name="cancellationToken">Cancels the request and body read.</param>
    /// <returns>The unpaginated job array; missing running values remain unknown.</returns>
    Task<IReadOnlyList<SeerrJob>> GetJobsAsync(CancellationToken cancellationToken = default);

    /// <summary>Explicitly asks Seerr to invoke one background job.</summary>
    /// <remarks>The job can scan/synchronize libraries or perform other provider work. The reply is an
    /// immediate snapshot, not completion. The default pipeline does not replay this POST.</remarks>
    /// <param name="jobId">A nonblank opaque job ID without path separators, control characters or dot segments.</param>
    /// <param name="cancellationToken">Cancels waiting without undoing server-side work.</param>
    /// <returns>The identified job snapshot returned after invocation.</returns>
    Task<SeerrJob> RunJobAsync(string jobId, CancellationToken cancellationToken = default);

    /// <summary>Explicitly asks Seerr to invoke a job's cancellation handler, when it has one.</summary>
    /// <remarks>The pinned server also returns success when a job has no cancellation handler.
    /// The reply does not establish that running work stopped or effects were undone. No POST replay is automatic.</remarks>
    /// <param name="jobId">A nonblank opaque job ID without path separators, control characters or dot segments.</param>
    /// <param name="cancellationToken">Cancels waiting, not an automatic job-cancellation trigger.</param>
    /// <returns>The identified immediate job snapshot.</returns>
    Task<SeerrJob> CancelJobAsync(string jobId, CancellationToken cancellationToken = default);
}
