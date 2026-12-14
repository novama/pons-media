namespace Pons.Seerr;

public sealed partial class SeerrClient
{
    /// <inheritdoc />
    private async Task<IReadOnlyList<SeerrJob>> CoreGetJobsAsync(CancellationToken cancellationToken = default)
    {
        var jobs = await ReadAsync<IReadOnlyList<SeerrJob>>("settings/jobs", cancellationToken).ConfigureAwait(false);
        if (jobs.Any(job => job is null))
        {
            throw new SeerrException("Seerr returned an invalid job entry.");
        }
        return jobs;
    }

    /// <inheritdoc />
    private Task<SeerrJob> CoreRunJobAsync(string jobId, CancellationToken cancellationToken = default)
    {
        ValidateJobId(jobId);
        return JobActionAsync(jobId, "run", cancellationToken);
    }

    /// <inheritdoc />
    private Task<SeerrJob> CoreCancelJobAsync(string jobId, CancellationToken cancellationToken = default)
    {
        ValidateJobId(jobId);
        return JobActionAsync(jobId, "cancel", cancellationToken);
    }

    private async Task<SeerrJob> JobActionAsync(string id, string action, CancellationToken token)
    {
        var job = await SendAsync(HttpMethod.Post, $"settings/jobs/{Uri.EscapeDataString(id)}/{action}",
            Metadata<SeerrJob>(), null, false, token).ConfigureAwait(false);
        if (job is null || !string.Equals(job.Id, id, StringComparison.Ordinal))
        {
            throw new SeerrException("Seerr did not identify the selected job; its outcome is unconfirmed.");
        }
        return job;
    }

    private static void ValidateJobId(string jobId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(jobId);
        if (jobId.Any(char.IsControl) || jobId.Contains('/', StringComparison.Ordinal) ||
            jobId.Contains('\\', StringComparison.Ordinal) || jobId is "." or "..")
        {
            throw new ArgumentException("Job IDs cannot contain path separators, control characters or dot segments.", nameof(jobId));
        }
    }
}
