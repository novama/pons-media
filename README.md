# Pons

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![Platforms Windows | Linux | macOS](https://img.shields.io/badge/Platforms-Windows%20%7C%20Linux%20%7C%20macOS-0078D4)
[![CI](https://github.com/novama/pons-media/actions/workflows/ci.yml/badge.svg)](https://github.com/novama/pons-media/actions/workflows/ci.yml)

Independent .NET clients for media, subtitle and library services. Install the provider package you need; each exposes a typed interface, validated configuration, optional resilience and documented API scope.

## Packages

| Package | Scope | NuGet |
| --- | --- | --- |
| [Pons.Tmdb](src/Pons.Tmdb/README.md) | TMDB API v3: read-only movie, TV, people, discovery, watch-provider and change-feed access | [![NuGet](https://img.shields.io/nuget/v/Pons.Tmdb?label=)](https://www.nuget.org/packages/Pons.Tmdb) |
| [Pons.OpenSubtitles](src/Pons.OpenSubtitles/README.md) | OpenSubtitles REST API v1: subtitle search, discovery, downloads, account information and explicit AI jobs | [![NuGet](https://img.shields.io/nuget/v/Pons.OpenSubtitles?label=)](https://www.nuget.org/packages/Pons.OpenSubtitles) |
| [Pons.Plex](src/Pons.Plex/README.md) | Plex Media Server: server identity, library sections, catalog metadata, search and explicit scan/refresh operations | [![NuGet](https://img.shields.io/nuget/v/Pons.Plex?label=)](https://www.nuget.org/packages/Pons.Plex) |
| [Pons.Radarr](src/Pons.Radarr/README.md) | Radarr API v3: movies, files, quality rules, download activity and explicit monitoring, rescans and recovery operations | [![NuGet](https://img.shields.io/nuget/v/Pons.Radarr?label=)](https://www.nuget.org/packages/Pons.Radarr) |
| [Pons.Sonarr](src/Pons.Sonarr/README.md) | Sonarr API v3: series, episodes, files, quality rules, download activity and explicit monitoring, rescans and recovery operations | [![NuGet](https://img.shields.io/nuget/v/Pons.Sonarr?label=)](https://www.nuget.org/packages/Pons.Sonarr) |
| [Pons.Bazarr](src/Pons.Bazarr/README.md) | Read-only Bazarr: subtitles, library records, language profiles, provider/task status, wanted items and history | [![NuGet](https://img.shields.io/nuget/v/Pons.Bazarr?label=)](https://www.nuget.org/packages/Pons.Bazarr) |
| [Pons.Tautulli](src/Pons.Tautulli/README.md) | Read-only Tautulli API v2: Plex activity, history, libraries, users and watch-time statistics | [![NuGet](https://img.shields.io/nuget/v/Pons.Tautulli?label=)](https://www.nuget.org/packages/Pons.Tautulli) |
| [Pons.Seerr](src/Pons.Seerr/README.md) | Seerr: discovery, media/request status, users, service selections and explicit request and background-job management | [![NuGet](https://img.shields.io/nuget/v/Pons.Seerr?label=)](https://www.nuget.org/packages/Pons.Seerr) |
| [Pons.Omdb](src/Pons.Omdb/README.md) | OMDb: paginated movie/series title search and details by title or IMDb ID | [![NuGet](https://img.shields.io/nuget/v/Pons.Omdb?label=)](https://www.nuget.org/packages/Pons.Omdb) |
| [Pons.Http](src/Pons.Http/README.md) | BCL-only HTTP composition and response reading | [![NuGet](https://img.shields.io/nuget/v/Pons.Http?label=)](https://www.nuget.org/packages/Pons.Http) |

Provider packages depend on Pons.Http, never on one another. Each package covers the operations documented for that client.

## Requirements

Packages target .NET 10. Building this repository requires the SDK selected by `global.json`.

## Quick start

Install a provider package, for example:

```shell
dotnet add package Pons.Tmdb
```

Follow that package's README to supply credentials, register the client and make the first request. Keep credentials in application secrets or environment configuration.

## Documentation

- [Client usage and API contracts](docs/clients.md)
- [Resilience configuration](docs/resilience-registration.md)
- [Logging and tracing](docs/observability.md)
- [Local client metadata](docs/local-about.md)

## Development

See [development](docs/development.md) for build and local package checks, and [releasing](docs/releasing.md) for the package release process.

## Support and contributions

Bug reports and questions are welcome through [issues](https://github.com/novama/pons-media/issues) and are answered on a best-effort basis. Outside pull requests are not accepted. For private security reports, see [SECURITY.md](SECURITY.md).

Pons is not affiliated with the services it calls. Follow each provider's terms and required attribution, including the TMDB notice in its package README.

## License

MIT. See [LICENSE](LICENSE).
