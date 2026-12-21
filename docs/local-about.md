# Local client About metadata

Every provider package exposes a static `<Provider>ClientInfo.About` property. It requires no client,
dependency injection, credentials or network access. All provider properties return the same immutable
`Pons.Http.ApiClientAbout` shape; providers still have independent client interfaces and packages.

```csharp
using Pons.Radarr;

var about = RadarrClientInfo.About;
Console.WriteLine($"{about.PackageId} {about.PackageVersion}: {about.ApiVersion}");
Console.WriteLine(about.CoverageSummary);
Console.WriteLine(about.LastReferenceReview);
```

The other entry points are `TmdbClientInfo`, `PlexClientInfo`, `OpenSubtitlesClientInfo`,
`SonarrClientInfo`, `BazarrClientInfo`, `TautulliClientInfo`, `SeerrClientInfo` and `OmdbClientInfo`, in their corresponding
`Pons.<Provider>` namespaces. Installing one provider does not install the other providers.

| Property | Meaning |
| --- | --- |
| ProviderName, PackageId | Display name and NuGet package identifier |
| PackageVersion | Installed assembly's informational version without build metadata; determined at build time by MinVer |
| ApiVersion, ApiBasePath | Targeted API identifier/version and base path, when established |
| DocumentationVersion | Documentation/specification label, distinct from the application and API versions; null if unavailable |
| PinnedProviderRelease | Reference application release, where pinned; null for an unpinned reference |
| LastReferenceReview | Last actual reference review date, not a full live-test date or a package build date |
| CoverageSummary | Concise supported scope, without claiming full API coverage |
| Capabilities | Curated capability-group identifiers, not an exhaustive endpoint inventory |
| OfficialReferences | Named official documentation or provider implementation links |
| ApiNotes | Link to the detailed repository API notes; these notes may advance after installation |

Capabilities use identifiers such as `catalog.read`, `monitoring.write` or `jobs.cancel`. They describe
operations exposed by the library. They do not probe a server's version, permissions, configuration,
readiness or cancellation guarantees. A capability can have provider-specific limits documented in the
API notes. Use the provider's existing status methods when connected-server information is needed.

The objects contain no credentials, connection addresses or user state. Collections are defensively
copied and exposed as read-only collections. Changing a record with `with` produces a separate value;
it does not change the package's shared metadata.

## Maintaining the metadata

`metadata/api-clients.json` is the source of truth for reference versions, review dates, scope,
capability groups and official references. The installed package version is obtained from the provider
assembly rather than copied into that file or into repository documentation.

After changing the canonical file, run from the repository root:

```powershell
./scripts/Update-ApiMetadata.ps1
./scripts/Update-ApiMetadata.ps1 -Check
```

The generator uses no network access. It updates the checked-in `*ClientInfo.g.cs` declarations and the
marked introduction, metadata table and official-reference blocks in all provider `docs/*-api.md` files.
Edit those blocks through the canonical file. Other reference categories and detailed operation notes
remain hand-maintained. Do not advance a review date for a formatting change or assume a rolling
reference has a pinned revision.

Each provider's tests compare its compiled About value and the marked documentation blocks with the
canonical file. Stale versions, dates, scope, capabilities or reference links fail the normal test suite.
The generator's `-Check` mode additionally checks the generated declarations themselves. No transient
test-run history, live-server inventory or claim of full live coverage belongs in local About metadata.
