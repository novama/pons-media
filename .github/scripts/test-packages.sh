#!/usr/bin/env bash
# =============================================================================
# Package Smoke Test
#
# Purpose:  Restore and exercise the freshly packed clients from an isolated
#           consumer, without calling the external APIs.
# Used by:  CI after packing, and local cross-platform validation.
# Requires: Bash and the .NET SDK selected by global.json. NuGet restore may
#           access nuget.org for dependencies; Pons packages come only from the
#           supplied artifacts directory.
# =============================================================================

set -euo pipefail
shopt -s nullglob

if (( $# > 1 )); then
  echo "Usage: bash .github/scripts/test-packages.sh [artifacts-directory]" >&2
  exit 2
fi

repository=$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/../.." && pwd)
artifacts=$(cd -- "${1:-artifacts}" && pwd)
temporary_root=${TMPDIR:-/tmp}
work=$(mktemp -d "${temporary_root%/}/pons-package-smoke.XXXXXXXX")
# Restrict cleanup to the temporary directory created by this invocation.
case "$work" in
  "${temporary_root%/}"/pons-package-smoke.*) ;;
  *) echo "Unexpected temporary directory: $work" >&2; exit 1 ;;
esac
trap 'rm -rf -- "$work"' EXIT

mkdir "$work/feed"
cp "$repository/.github/package-smoke/Consumer.csproj.template" "$work/Consumer.csproj"
cp "$repository/.github/package-smoke/Program.cs" \
  "$repository/.github/package-smoke/nuget.config" \
  "$repository/global.json" "$work/"

versions=()
for id in Http Tmdb Plex OpenSubtitles Radarr Sonarr Bazarr Tautulli Seerr Omdb; do
  packages=("$artifacts/Pons.$id."*.nupkg)
  if (( ${#packages[@]} != 1 )); then
    echo "Expected exactly one Pons.$id package in $artifacts; use a clean artifacts directory." >&2
    exit 1
  fi

  name=${packages[0]##*/}
  version=${name#Pons."$id".}
  version=${version%.nupkg}
  if [[ ! "$version" =~ ^[0-9]+\.[0-9]+\.[0-9]+(-[0-9A-Za-z.-]+)?(\+[0-9A-Za-z.-]+)?$ ]]; then
    echo "Invalid package version in $name" >&2
    exit 1
  fi

  cp "${packages[0]}" "$work/feed/"
  versions+=("-p:${id}Version=$version")
  echo "Checking Pons.$id $version"
done

# The project sits outside the checkout, so it cannot inherit repository props
# or project references. An empty cache prevents a published package of the
# same version from masking a defect in the local package.
dotnet restore "$work/Consumer.csproj" --configfile "$work/nuget.config" \
  --packages "$work/cache" "${versions[@]}"
dotnet run --project "$work/Consumer.csproj" -c Release --no-restore "${versions[@]}"
