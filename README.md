# Pons Media

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![C# 14](https://img.shields.io/badge/C%23-14-239120)
![Platforms Windows | Linux | macOS](https://img.shields.io/badge/Platforms-Windows%20%7C%20Linux%20%7C%20macOS-0078D4)
[![CI/CD GitHub Actions](https://img.shields.io/badge/CI%2FCD-GitHub%20Actions-2088FF?logo=githubactions)](https://github.com/novama/pons-media/actions)

*Pons* is Latin for bridge. Pons is a set of small, resilient .NET clients for public web APIs:
each one is the bridge between your application and one service. Every client is built on
`IHttpClientFactory` with the standard resilience pipeline (Polly), registers with one call on
`IServiceCollection`, validates its options at startup and covers the endpoints it names, not the
whole API. This repository holds the Pons clients for movie, TV, subtitle and media server
services. Each
package is versioned and released on its own; install only what you need.

| Package | What it gives you | NuGet |
| --- | --- | --- |
| [`Pons.Tmdb`](src/Pons.Tmdb/README.md) | The Movie Database (TMDB) API v3: read-only catalog, discovery, people, watch providers, public lists and change feeds | [![Pons.Tmdb](https://img.shields.io/nuget/v/Pons.Tmdb?label=)](https://www.nuget.org/packages/Pons.Tmdb) |
| [`Pons.OpenSubtitles`](src/Pons.OpenSubtitles/README.md) | OpenSubtitles.com REST API: search, discovery, download conversion, quotas, languages/formats, filename parsing and AI jobs | [![Pons.OpenSubtitles](https://img.shields.io/nuget/v/Pons.OpenSubtitles?label=)](https://www.nuget.org/packages/Pons.OpenSubtitles) |
| [`Pons.Plex`](src/Pons.Plex/README.md) | Plex Media Server API: server identity, library sections and their folders, section scans (whole or one folder), items, metadata refresh, search | [![Pons.Plex](https://img.shields.io/nuget/v/Pons.Plex?label=)](https://www.nuget.org/packages/Pons.Plex) |
| [`Pons.Radarr`](src/Pons.Radarr/README.md) | Movies/catalog, files, quality rules, queues/history, commands and explicit monitoring/rescans | [![Pons.Radarr](https://img.shields.io/nuget/v/Pons.Radarr?label=)](https://www.nuget.org/packages/Pons.Radarr) |
| [`Pons.Sonarr`](src/Pons.Sonarr/README.md) | Series/catalog, episodes/files, quality rules, queues/history, commands and explicit monitoring/rescans | [![Pons.Sonarr](https://img.shields.io/nuget/v/Pons.Sonarr?label=)](https://www.nuget.org/packages/Pons.Sonarr) |
| [`Pons.Bazarr`](src/Pons.Bazarr/README.md) | Read-only subtitles, series, language/tag catalogs, profiles, provider status, jobs/tasks, coordination flags, wanted subtitles and history statistics | [![Pons.Bazarr](https://img.shields.io/nuget/v/Pons.Bazarr?label=)](https://www.nuget.org/packages/Pons.Bazarr) |
| [`Pons.Tautulli`](src/Pons.Tautulli/README.md) | Read-only Plex activity, viewing history, library/user data and watch-time statistics | [![Pons.Tautulli](https://img.shields.io/nuget/v/Pons.Tautulli?label=)](https://www.nuget.org/packages/Pons.Tautulli) |
| [`Pons.Seerr`](src/Pons.Seerr/README.md) | Seerr discovery, media/request status, users/quotas, service selections and explicit request/job management | [![Pons.Seerr](https://img.shields.io/nuget/v/Pons.Seerr?label=)](https://www.nuget.org/packages/Pons.Seerr) |
| [`Pons.Http`](src/Pons.Http/README.md) | Shared HTTP composition, URI validation, JSON deadlines and bounded downloads | [![Pons.Http](https://img.shields.io/nuget/v/Pons.Http?label=)](https://www.nuget.org/packages/Pons.Http) |

The eight provider packages depend on the small, BCL-only `Pons.Http` foundation and never on one another. Each exposes a provider-specific interface for dependency injection and consumer tests. See the [architecture decision](docs/adr/0001-shared-http-and-service-clients.md).

API contracts and client behavior are documented in `docs/`:
[TMDB](docs/tmdb-api.md), [OpenSubtitles](docs/opensubtitles-api.md), [Plex Media Server](docs/plex-api.md),
[Radarr](docs/radarr-api.md), [Sonarr](docs/sonarr-api.md), [Bazarr](docs/bazarr-api.md) and
[Tautulli](docs/tautulli-api.md) and [Seerr](docs/seerr-api.md). All eight pages follow the shared
[API documentation conventions](docs/api-documentation-conventions.md) for titles, contract metadata,
grouped references and section order. Metadata contains one latest reference-check date. Fixture provenance stays
with the test fixtures; individual run results stay in CI logs or local artifacts.

Pons is not affiliated with or endorsed by the services it calls. Applications that use a package
must follow that service's terms of use; each package README says what they require (for TMDB, an
attribution).

Every client exposes local `ClientInfo.About` metadata without credentials or network calls.
See [local About metadata](docs/local-about.md) for supported fields and how its canonical source
also generates the API documentation metadata.

Pons offers [safe Debug operation logging and lightweight tracing](docs/observability.md).
Applications opt in through logging filters or activity listeners; no logging sinks or telemetry
exporters are configured by the libraries.

Each provider supports [startup-only resilience registration options](docs/resilience-registration.md).
Existing registrations keep standard resilience enabled; applications can opt out without an experimental
removal API and install their own named-client policy.

## Building

```shell
dotnet build -c Release
dotnet test -c Release
dotnet pack -c Release -o artifacts
bash .github/scripts/test-packages.sh artifacts
```

Requires the .NET SDK pinned in `global.json`. The tests use recorded or contract-derived responses and make no network
calls.

The package smoke test installs the newly packed libraries into an isolated consumer and NuGet cache. It checks
dependency injection, startup validation, public APIs and JSON handling with fake HTTP responses. The script needs
Bash (Git Bash on Windows); dependency restore may access nuget.org, but no service API is called. Use an artifacts
directory with exactly one `.nupkg` per package. CI runs this check after packing on its primary operating system.

## Releasing

Publish Pons.Http before dependent clients, and inspect packed dependency versions before tagging. MinVer advances project-reference versions on repository commits; see the architecture decision for the release constraint.

For a coordinated release, all nine package tags must identify the same merge commit. Validate the
proposed version locally without creating tags or publishing packages:

```shell
dotnet restore --locked-mode
dotnet build -c Release --no-restore -p:MinVerVersionOverride=1.2.0
dotnet test -c Release --no-build --no-restore -p:MinVerVersionOverride=1.2.0
dotnet pack -c Release --no-build --no-restore -p:MinVerVersionOverride=1.2.0 -o artifacts/release-1.2.0/packages
bash .github/scripts/test-packages.sh artifacts/release-1.2.0/packages
```

Use a fresh output directory for each candidate. Inspect package and dependency versions, then validate
Avistar against the packed clients through an isolated local feed. Controlled HTTP tests and package
checks do not replace Avistar's copy-based live-provider rehearsal or verification against published packages.

Each package has its own version and is released on its own by pushing its tag; the release
workflow builds, tests and publishes only that package to nuget.org.

1. In a pull request, move the package's `Unreleased` CHANGELOG section to
   `## [x.y.z] - YYYY-MM-DD` and its `PublicAPI.Unshipped.txt` entries to `PublicAPI.Shipped.txt`.
2. After the merge, create the annotated tag `<PackageId>/vx.y.z` on the merge commit and push it.
3. Push at most three tags at a time, ideally one per push: GitHub creates no events, and so
   starts no release, for a push of more than three tags. A tag pushed that way can be deleted
   from GitHub and pushed again while it has no release yet.
4. After a successful publication, update that package's `PackageValidationBaselineVersion` to the published
   version in a follow-up pull request. Keep the previous published baseline while preparing a release, so packing
   never depends on a version that has not reached nuget.org yet.

## Support and contributions

Pons is maintained by one person. Bug reports and questions are welcome as GitHub issues and are
answered on a best-effort basis. Pull requests from outside the project are not accepted for now.
To report a security problem, see [SECURITY.md](SECURITY.md).

Conventions, layout and release process: see [AGENTS.md](AGENTS.md).

## License

MIT. See [LICENSE](LICENSE).
