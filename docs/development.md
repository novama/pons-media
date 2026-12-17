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

Follow the repository [agent and engineering instructions](../AGENTS.md) when changing code or documentation. Package changelogs and public API files live beside each project. See [releasing](releasing.md) for publication.
