# Instructions for AI agents

## Repository facts

- Product: Pons, independent NuGet packages (`Pons.*`), eight clients for public web APIs and a BCL-only Pons.Http foundation. Provider packages reference the foundation, never one another. Each
  package lives in `src/<PackageId>/` with its own README, CHANGELOG and public API files; its
  tests live in `tests/<PackageId>.Tests/`.
- Target framework: `net10.0` only. Language for everything in the repository: English.
- Package versions are central (`Directory.Packages.props`) and restores use the committed lock
  files. After changing a package version, run `dotnet restore --force-evaluate` and commit the
  updated `packages.lock.json` files.
- Package versions come from tags `<PackageId>/v<semver>` (MinVer); release steps are in the
  [release guide](docs/releasing.md).
- Each client exposes its provider-specific interface in the same package; prefer composition over a universal client base class. See docs/adr/0001-shared-http-and-service-clients.md.
- Every client: `IHttpClientFactory` with the standard resilience handler, options validated at
  startup (`ValidateDataAnnotations`, `ValidateOnStart`), registration through one
  `IServiceCollection` extension with `(IConfiguration, sectionName)` and `Action<TOptions>`
  overloads, `System.Text.Json` source generation, one exception type per package for API errors.
- No application-specific defaults: values that identify the caller (user agents, keys, tokens)
  are required options without defaults.
- No secrets in the repository. Tests use recorded or contract-derived responses and make no network calls.

## Commits and pull requests

1. Commit subjects in the imperative, starting with a capital letter, without a trailing period,
   at most 72 characters. A change limited to one package starts with its name without `Pons.`
   (`Tmdb: Fix ...`, `OpenSubtitles: Add ...`). No issue tracker: no ticket keys.
2. No co-author lines or AI attribution in commits, pull requests or release notes.
3. Every change reaches `main` through a pull request, squash-merged once the required checks pass.

## Before you finish a change

1. `dotnet build -c Release` with zero warnings.
2. New public API registered in the package's `PublicAPI.Unshipped.txt` (the build's RS0016
   warnings name each missing entry, and the IDE's code fix adds it).
3. `dotnet test -c Release` green.
4. The package `CHANGELOG.md` updated under `Unreleased`.
5. Badges still true: the static badges at the top of each package `README.md` and of the root
   `README.md` name the target framework and platforms. Update them when those change.

## README documentation

Keep repository/package READMEs focused on purpose, installation, a small working example, essential configuration and useful documentation links. Adapt sections to the local audience; fixture READMEs retain relevant provenance.
Do not include test-run results, coverage/benchmark metrics or unrelated projects as use cases. Keep actual dependencies, required attribution and usage-changing limits. Move detailed usage and maintainer procedures into focused guides.
Use optional, accurate badges near the title when they help identify package versions, target/runtime, supported platforms or the existing CI workflow.
