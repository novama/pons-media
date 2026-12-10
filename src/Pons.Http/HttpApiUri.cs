using System.Text;

namespace Pons.Http;

/// <summary>Builds API addresses without losing reverse-proxy path prefixes.</summary>
public static class HttpApiUri
{
    /// <summary>Returns an HTTP(S) base address with a trailing slash.</summary>
    /// <exception cref="ArgumentException">The address is not a valid API base address.</exception>
    public static Uri WithTrailingSlash(Uri address)
    {
        ArgumentNullException.ThrowIfNull(address);
        if (!HttpApiValidation.IsValidBaseAddress(address))
        {
            throw new ArgumentException("Use an absolute HTTP(S) base address without a query or fragment.",
                nameof(address));
        }

        return address.AbsoluteUri.EndsWith('/') ? address : new Uri(address.AbsoluteUri + "/");
    }

    /// <summary>Adds escaped query names and values to a relative path, preserving repeated keys and omitting nulls.</summary>
    /// <param name="path">A relative path without a query or fragment.</param>
    /// <param name="parameters">The query values in their desired order.</param>
    /// <returns>The relative path and query.</returns>
    public static string WithQuery(string path, params KeyValuePair<string, string?>[] parameters)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(parameters);
        if (path.StartsWith('/') || path.Contains('?', StringComparison.Ordinal) || path.Contains('#', StringComparison.Ordinal) ||
            Uri.TryCreate(path, UriKind.Absolute, out _))
        {
            throw new ArgumentException("Use a relative API path without a query or fragment.", nameof(path));
        }

        var result = new StringBuilder(path);
        var separator = '?';
        foreach (var (name, value) in parameters)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            if (value is null)
            {
                continue;
            }

            result.Append(separator).Append(Uri.EscapeDataString(name)).Append('=')
                .Append(Uri.EscapeDataString(value));
            separator = '&';
        }

        return result.ToString();
    }
}
