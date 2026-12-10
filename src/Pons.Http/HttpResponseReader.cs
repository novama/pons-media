using System.Buffers;
using System.Net.Http.Json;
using System.Text.Json.Serialization.Metadata;

namespace Pons.Http;

/// <summary>Reads response bodies with deadlines, caller cancellation and explicit download limits.</summary>
/// <remarks>Methods are thread-safe. The caller owns and disposes the response. Partial reads are never retried.</remarks>
public static class HttpResponseReader
{
    /// <summary>Reads JSON using source-generated metadata and a separate response-body deadline.</summary>
    /// <typeparam name="T">The response type.</typeparam>
    /// <param name="response">The response to read.</param>
    /// <param name="typeInfo">The JSON metadata.</param>
    /// <param name="timeout">A positive deadline within the timer range.</param>
    /// <param name="cancellationToken">Cancels the read.</param>
    /// <returns>The deserialized value, including null for a JSON null.</returns>
    /// <exception cref="OperationCanceledException">The caller canceled or the body deadline elapsed.</exception>
    public static Task<T?> ReadJsonAsync<T>(HttpResponseMessage response, JsonTypeInfo<T> typeInfo, TimeSpan timeout,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(response);
        ArgumentNullException.ThrowIfNull(typeInfo);
        ValidateTimeout(timeout);
        return ReadJsonCoreAsync(response, typeInfo, timeout, cancellationToken);
    }

    /// <summary>Reads at most a specified number of bytes, including bodies without accurate length headers.</summary>
    /// <param name="response">The response to read.</param>
    /// <param name="maximumBytes">The maximum accepted payload, up to Array.MaxLength.</param>
    /// <param name="timeout">A positive deadline within the timer range.</param>
    /// <param name="cancellationToken">Cancels the read.</param>
    /// <returns>The bytes of the body.</returns>
    /// <exception cref="HttpRequestException">The body exceeds the configured limit; HttpRequestError is ConfigurationLimitExceeded.</exception>
    /// <exception cref="OperationCanceledException">The caller canceled or the body deadline elapsed.</exception>
    public static Task<byte[]> ReadBytesAsync(HttpResponseMessage response, int maximumBytes, TimeSpan timeout,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(response);
        ArgumentOutOfRangeException.ThrowIfNegative(maximumBytes);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(maximumBytes, Array.MaxLength);
        ValidateTimeout(timeout);
        return ReadBytesCoreAsync(response, maximumBytes, timeout, cancellationToken);
    }

    private static async Task<T?> ReadJsonCoreAsync<T>(HttpResponseMessage response, JsonTypeInfo<T> typeInfo,
        TimeSpan timeout, CancellationToken cancellationToken)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(timeout);
        return await response.Content.ReadFromJsonAsync(typeInfo, deadline.Token).ConfigureAwait(false);
    }

    private static async Task<byte[]> ReadBytesCoreAsync(HttpResponseMessage response, int maximumBytes,
        TimeSpan timeout, CancellationToken cancellationToken)
    {
        if (response.Content.Headers.ContentLength > maximumBytes)
        {
            throw TooLarge();
        }

        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(timeout);
        using var input = await response.Content.ReadAsStreamAsync(deadline.Token).ConfigureAwait(false);
        using var output = new MemoryStream();
        var buffer = ArrayPool<byte>.Shared.Rent(81920);
        try
        {
            while (true)
            {
                var capacity = (int)Math.Min(buffer.Length, maximumBytes - output.Length + 1);
                var read = await input.ReadAsync(buffer.AsMemory(0, capacity), deadline.Token).ConfigureAwait(false);
                if (read == 0)
                {
                    return output.ToArray();
                }

                if (output.Length + read > maximumBytes)
                {
                    throw TooLarge();
                }

                output.Write(buffer, 0, read);
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }

        HttpRequestException TooLarge() => new(HttpRequestError.ConfigurationLimitExceeded,
            "The response body exceeds the configured byte limit.", statusCode: response.StatusCode);
    }

    private static void ValidateTimeout(TimeSpan timeout)
    {
        if (!HttpApiValidation.IsValidTimeout(timeout))
        {
            throw new ArgumentOutOfRangeException(nameof(timeout), timeout,
                "Use a positive timeout within the timer range.");
        }
    }
}
