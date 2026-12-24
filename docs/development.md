# Developing Pons

Run these commands from the repository root.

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

## Updating dependencies

Change central package versions in `Directory.Packages.props`, then regenerate the lock files for the whole solution:

```shell
dotnet restore --force-evaluate
dotnet restore --locked-mode
dotnet build -c Release --no-restore
dotnet test -c Release --no-build
```

Commit the resulting lock files, including those in `tests/`. CI and release builds always restore in locked mode.

### Dependabot lock repair

Dependabot may update the production locks but leave test locks stale through project references ([upstream issue
#13950](https://github.com/dependabot/dependabot-core/issues/13950)). The optional **Dependency Lock Repair** workflow
runs on this repository's NuGet Dependabot pull requests into `main`. It uses the repair helper from the PR base
and attempts a locked restore on the exact PR head. When `NU1004` is the only NuGet error, it regenerates the
solution locks and verifies them with another locked restore.
It rejects changes outside existing `src/` and `tests/` package lock files and uploads a patch, not a commit. A
successful run with already-consistent locks produces no artifact.

To apply a repair, download the `dependency-lock-repair-<sha>` artifact from the workflow run and extract it outside
the checkout. Check out the Dependabot PR locally in a clean working tree. Verify that `git rev-parse HEAD` matches
the artifact's `base-commit.txt` exactly; if the branch has moved, use the artifact for the new head instead. Then run:

```shell
git apply --check /path/to/dependency-locks.patch
git apply /path/to/dependency-locks.patch
git diff
dotnet restore --locked-mode
dotnet build -c Release --no-restore
dotnet test -c Release --no-build
```

Review the dependency graph, update the affected package changelogs, and commit and push the repair to the PR.
The normal required CI checks must pass on that commit. If the PR is behind the base branch, update it and use a
fresh repair artifact rather than applying a stale patch. The repair workflow has read-only repository permissions,
uses no secrets, and must not be made a required check or bypass the normal CI.

Follow the repository [agent and engineering instructions](../AGENTS.md) when changing code or documentation. Package changelogs and public API files live beside each project. See [releasing](releasing.md) for publication.
