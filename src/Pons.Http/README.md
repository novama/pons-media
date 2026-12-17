# Pons.Http

[![NuGet](https://img.shields.io/nuget/v/Pons.Http?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Pons.Http)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![Platforms Windows | Linux | macOS](https://img.shields.io/badge/Platforms-Windows%20%7C%20Linux%20%7C%20macOS-0078D4)

Small BCL-only HTTP building blocks: address/query helpers, source-generated JSON reading, response-body deadlines, bounded downloads and composable JSON transport.

Provider packages bring this dependency automatically. Install it directly when composing your own HTTP client.

## Requirements

.NET 10.

## Installation

```shell
dotnet add package Pons.Http
```

## Quick start

```csharp
using Pons.Http;

var root = HttpApiUri.WithTrailingSlash(new Uri("https://api.example.invalid/v1"));
var query = HttpApiUri.WithQuery("items", new KeyValuePair<string, string?>("q", "example"));
var address = new Uri(root, query);
```

## Usage

- `HttpApiValidation` validates addresses and timer bounds; `HttpApiUri` preserves prefixes and escapes queries.
- `HttpResponseReader` reads generated JSON metadata or bounded bytes with cancellation and body deadlines.
- `JsonHttpTransport` composes with a supplied HttpClient and owns its responses. The caller retains ownership of requests and HttpClient.
- Provider authentication, DTOs, pagination, errors and retry policies belong to the client using the transport. Partial reads are not retried.
- `ApiClientAbout` and `ApiReference` represent immutable local metadata.

## Documentation

[Local metadata and its contract](https://github.com/novama/pons-media/blob/main/docs/local-about.md).

## Support and license

Report issues in the [repository](https://github.com/novama/pons-media/issues). MIT license; see [LICENSE](https://github.com/novama/pons-media/blob/main/LICENSE).
