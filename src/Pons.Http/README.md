# Pons.Http

[![NuGet](https://img.shields.io/nuget/v/Pons.Http?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Pons.Http)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![Platforms Windows | Linux | macOS](https://img.shields.io/badge/Platforms-Windows%20%7C%20Linux%20%7C%20macOS-0078D4)

Focused HTTP infrastructure shared by Pons service clients. It uses only the .NET runtime and does not depend on
any provider package. Applications normally install the provider package they need; NuGet brings in Pons.Http.

- `HttpApiValidation` checks base addresses and timer bounds.
- `HttpApiUri` preserves reverse-proxy prefixes and escapes query names and values, including repeated keys.
- `HttpResponseReader` reads source-generated JSON or bounded byte arrays with separate body deadlines and cancellation.
- `JsonHttpTransport` composes with a factory-managed HttpClient and returns HTTP status plus the successful JSON value.

Service clients retain their own authentication, options, DTOs, pagination, exceptions and retry policy. The transport
does not retry reads or interpret service errors. Callers own requests and HttpClient; the transport owns responses.
The reader's download-limit failures use HttpRequestException with HttpRequestError.ConfigurationLimitExceeded.

`ApiClientAbout` and `ApiReference` provide immutable local metadata for each provider's static
`ClientInfo.About` property. They have no provider or network dependency. See [local About metadata](../../docs/local-about.md).
