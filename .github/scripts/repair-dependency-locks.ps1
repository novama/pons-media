# Prepare a lock-only patch from a clean checkout. Do not commit or push changes.
[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [string] $OutputDirectory
)

$ErrorActionPreference = 'Stop'
# Check native exit codes explicitly: the first locked restore may legitimately fail.
$PSNativeCommandUseErrorActionPreference = $false

function Invoke-CheckedGit([string[]] $Arguments) {
    & git @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "Git failed: $($Arguments -join ' ')"
    }
}

function Assert-CleanCheckout {
    if (Invoke-CheckedGit @('status', '--porcelain=v1', '--untracked-files=all')) {
        throw 'Lock repair requires a clean checkout.'
    }
}

$repository = Invoke-CheckedGit @('rev-parse', '--show-toplevel')
Push-Location -LiteralPath $repository
try {
    Assert-CleanCheckout
    $baseCommit = Invoke-CheckedGit @('rev-parse', 'HEAD')

    # Never reuse an old artifact, including after a restore that needs no repair.
    $output = New-Item -ItemType Directory -Path $OutputDirectory -Force
    $patchPath = Join-Path $output.FullName 'dependency-locks.patch'
    $commitPath = Join-Path $output.FullName 'base-commit.txt'
    if ((Test-Path -LiteralPath $patchPath) -or (Test-Path -LiteralPath $commitPath)) {
        throw 'The output directory already contains a lock repair artifact.'
    }

    $restoreLog = & dotnet restore --locked-mode 2>&1
    $restoreExit = $LASTEXITCODE
    $restoreLog | ForEach-Object { Write-Host $_ }
    if ($restoreExit -eq 0) {
        Assert-CleanCheckout
        Write-Host 'Lock files are already consistent; no patch is needed.'
        return
    }
    $diagnosticCodes = @([regex]::Matches(($restoreLog | Out-String), '\berror (NU\d+):') |
        ForEach-Object { $_.Groups[1].Value } | Sort-Object -Unique)
    if ($diagnosticCodes.Count -ne 1 -or $diagnosticCodes[0] -ne 'NU1004') {
        throw 'Locked restore did not fail solely with NU1004; refusing to regenerate lock files.'
    }

    & dotnet restore --force-evaluate
    if ($LASTEXITCODE -ne 0) {
        throw 'Lock file regeneration failed.'
    }
    & dotnet restore --locked-mode
    if ($LASTEXITCODE -ne 0) {
        throw 'Regenerated lock files did not pass locked restore.'
    }

    # Reject unexpected files, added/deleted locks, renames, and mode changes.
    if (Invoke-CheckedGit @('ls-files', '--others', '--exclude-standard')) {
        throw 'Lock repair created unexpected untracked files.'
    }
    if (Invoke-CheckedGit @('diff', '--summary', 'HEAD', '--')) {
        throw 'Lock repair added, deleted, renamed, or changed the mode of a tracked file.'
    }
    $changes = @(Invoke-CheckedGit @('diff', '--name-status', '--no-renames', 'HEAD', '--'))
    if ($changes.Count -eq 0) {
        throw 'NU1004 was reported, but regeneration produced no changes.'
    }
    foreach ($change in $changes) {
        if ($change -cnotmatch '^M\t(?:src/Pons\.[A-Za-z0-9]+|tests/Pons\.[A-Za-z0-9]+\.Tests)/packages\.lock\.json$') {
            throw "Unexpected change during lock repair: $change"
        }
    }

    Invoke-CheckedGit @('diff', '--check', 'HEAD', '--')
    # Let Git write the patch directly to preserve its encoding and line endings.
    Invoke-CheckedGit @('diff', '--binary', '--full-index', '--no-ext-diff', '--no-textconv', "--output=$patchPath", 'HEAD', '--')
    Invoke-CheckedGit @('apply', '--check', '--reverse', $patchPath)
    Set-Content -LiteralPath $commitPath -Value $baseCommit -Encoding utf8
    Write-Host "Prepared a verified patch for $baseCommit ($($changes.Count) lock files)."
} finally {
    Pop-Location
}
