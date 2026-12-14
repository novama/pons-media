using Pons.Seerr.Serialization;

namespace Pons.Seerr;

public sealed partial class SeerrClient
{
    /// <inheritdoc />
    private Task<SeerrMediaRequest> CoreCreateRequestAsync(SeerrCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(request.MediaId, nameof(request));
        if (request.TvdbId is { } tvdbId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tvdbId, nameof(request));
        }
        ValidateTarget(request.MediaType, request.ServerId, request.ProfileId, request.LanguageProfileId,
            request.UserId, request.RootFolder, nameof(request));
        if (request.MediaType == "tv" && request.Seasons is null || request.MediaType == "movie" && request.Seasons is not null)
        {
            throw new ArgumentException("TV requests require explicit seasons or All; movie requests cannot select seasons.", nameof(request));
        }
        return MutateAsync(HttpMethod.Post, "request", request, SeerrJsonContext.Default.SeerrCreateRequest, cancellationToken);
    }

    /// <inheritdoc />
    private Task<SeerrMediaRequest> CoreUpdateRequestAsync(int requestId, SeerrUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(requestId);
        ArgumentNullException.ThrowIfNull(request);
        ValidateTarget(request.MediaType, request.ServerId, request.ProfileId, request.LanguageProfileId,
            request.UserId, request.RootFolder, nameof(request));
        if (request.MediaType == "tv")
        {
            if (request.Seasons is null || request.Seasons.Count == 0 || request.Seasons.Any(n => n < 0) ||
                request.Seasons.Distinct().Count() != request.Seasons.Count)
            {
                throw new ArgumentException("TV updates require distinct nonnegative season numbers.", nameof(request));
            }
        }
        else if (request.Seasons is not null)
        {
            throw new ArgumentException("Movie updates cannot select seasons.", nameof(request));
        }
        return MutateAsync(HttpMethod.Put, $"request/{Number(requestId)}", request,
            SeerrJsonContext.Default.SeerrUpdateRequest, cancellationToken);
    }

    /// <inheritdoc />
    private Task CoreDeleteRequestAsync(int requestId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(requestId);
        return DeleteRequestCoreAsync(requestId, cancellationToken);
    }

    /// <inheritdoc />
    private Task<SeerrMediaRequest> CoreApproveRequestAsync(int requestId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(requestId);
        return ActAsync(requestId, "approve", cancellationToken);
    }

    /// <inheritdoc />
    private Task<SeerrMediaRequest> CoreDeclineRequestAsync(int requestId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(requestId);
        return ActAsync(requestId, "decline", cancellationToken);
    }

    /// <inheritdoc />
    private Task<SeerrMediaRequest> CoreRetryRequestAsync(int requestId, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(requestId);
        return ActAsync(requestId, "retry", cancellationToken);
    }

    private async Task DeleteRequestCoreAsync(int id, CancellationToken token)
    {
        using var request = Request(HttpMethod.Delete, $"request/{Number(id)}");
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token)
            .ConfigureAwait(false);
        EnsureSuccess(response.StatusCode);
    }

    private static void ValidateTarget(string mediaType, int? serverId, int? profileId, int? languageProfileId,
        int? userId, string? rootFolder, string argumentName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(mediaType, argumentName);
        Choice(mediaType, argumentName, "movie", "tv");
        if (serverId is { } server)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(server, argumentName);
        }
        foreach (var value in new[] { profileId, languageProfileId, userId })
        {
            if (value is { } id)
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, argumentName);
            }
        }
        OptionalText(rootFolder, argumentName);
    }
}
