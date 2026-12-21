# Releasing Pons packages

Run release preparation from the repository root. Replace the example version with the intended release version.

Publish Pons.Http before dependent clients, and inspect packed dependency versions before tagging. MinVer advances project-reference versions on repository commits; see the architecture decision for the release constraint.

For a coordinated release, all ten package tags must identify the same merge commit. Validate the
proposed version locally without creating tags or publishing packages:

```shell
dotnet restore --locked-mode
dotnet build -c Release --no-restore -p:MinVerVersionOverride=1.3.0
dotnet test -c Release --no-build --no-restore -p:MinVerVersionOverride=1.3.0
dotnet pack -c Release --no-build --no-restore -p:MinVerVersionOverride=1.3.0 -o artifacts/release-1.3.0/packages
bash .github/scripts/test-packages.sh artifacts/release-1.3.0/packages
```

Use a fresh output directory for each candidate. Inspect package and dependency versions, then validate
a consuming application against the packed clients through an isolated local feed. Controlled HTTP tests and package
checks do not replace the consuming application's isolated live-provider checks or verification against published packages.

Each package has its own version and is released on its own by pushing its tag; the release
workflow builds, tests and publishes only that package to nuget.org.

A newly introduced package has no published compatibility baseline. Do not set a baseline override
for it until its first publication; validate existing packages against their published baselines.

1. In a pull request, move the package's `Unreleased` CHANGELOG section to
   `## [x.y.z] - YYYY-MM-DD` and its `PublicAPI.Unshipped.txt` entries to `PublicAPI.Shipped.txt`.
2. After the merge, create the annotated tag `<PackageId>/vx.y.z` on the merge commit and push it.
3. Push at most three tags at a time, ideally one per push: GitHub creates no events, and so
   starts no release, for a push of more than three tags. A tag pushed that way can be deleted
   from GitHub and pushed again while it has no release yet.
4. After a successful publication, update that package's `PackageValidationBaselineVersion` to the published
   version in a follow-up pull request. Keep the previous published baseline while preparing a release, so packing
   never depends on a version that has not reached nuget.org yet.

See [development](development.md) for build and package-consumer prerequisites.
