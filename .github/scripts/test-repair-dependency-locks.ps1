# Exercise the repair helper in disposable Git repositories, without NuGet or network access.
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
$helper = Join-Path $PSScriptRoot 'repair-dependency-locks.ps1'

function Assert-That([bool] $Condition, [string] $Message) {
    if (-not $Condition) { throw $Message }
}

function Invoke-TestGit([string[]] $Arguments) {
    & git @Arguments
    if ($LASTEXITCODE -ne 0) { throw "Git failed: $($Arguments -join ' ')" }
}

function Write-FixtureText([string] $Path, [string] $Value) {
    Set-Content -LiteralPath $Path -NoNewline -Value "$Value`n" -Encoding utf8
}

# The helper still executes its real Git checks. Only dotnet restore is simulated.
function dotnet {
    $command = $args -join ' '
    $state.Calls.Add($command)
    $global:LASTEXITCODE = 0
    if ($command -eq 'restore --locked-mode') {
        if ($state.Calls.Count -eq 1 -and $state.Scenario -ne 'consistent') {
            $global:LASTEXITCODE = 1
            if ($state.Scenario -ne 'unrelated-error') { 'error NU1004: stale dependency lock' }
            if ($state.Scenario -in 'unrelated-error', 'mixed-errors') { 'error NU1301: feed inaccessible' }
        } elseif ($state.Scenario -eq 'verification-error') {
            $global:LASTEXITCODE = 1
            'error NU1004: regenerated lock is inconsistent'
        }
        return
    }

    if ($command -ne 'restore --force-evaluate') { throw "Unexpected dotnet invocation: $command" }
    if ($state.Scenario -eq 'regeneration-error') {
        $global:LASTEXITCODE = 1
        return
    }
    if ($state.Scenario -eq 'no-changes') { return }

    Write-FixtureText src/Pons.Example/packages.lock.json 'new production lock'
    Write-FixtureText tests/Pons.Example.Tests/packages.lock.json 'new test lock'
    switch ($state.Scenario) {
        'unexpected-change' { Write-FixtureText Directory.Packages.props 'unexpected version change' }
        'untracked-file' { Write-FixtureText extra.txt 'unexpected file' }
        'deleted-lock' { Remove-Item -LiteralPath tests/Pons.Example.Tests/packages.lock.json }
    }
}

function Test-Scenario([string] $Scenario, [int] $ExpectedCalls, [bool] $ExpectedPatch, [string] $ExpectedError = '') {
    $repository = Join-Path $root "$Scenario/repository"
    $output = Join-Path $root "$Scenario/output"
    $state = @{ Scenario = $Scenario; Calls = [System.Collections.Generic.List[string]]::new() }
    New-Item -ItemType Directory -Path (Join-Path $repository 'src/Pons.Example'), (Join-Path $repository 'tests/Pons.Example.Tests') -Force | Out-Null
    Push-Location -LiteralPath $repository
    try {
        Invoke-TestGit @('init', '--quiet')
        Write-FixtureText .gitattributes '* text=auto eol=lf'
        Write-FixtureText Directory.Packages.props '<Project />'
        Write-FixtureText src/Pons.Example/packages.lock.json 'old production lock'
        Write-FixtureText tests/Pons.Example.Tests/packages.lock.json 'old test lock'
        Invoke-TestGit @('add', '.')
        Invoke-TestGit @('-c', 'user.name=Lock Repair Test', '-c', 'user.email=test@example.invalid', '-c', 'commit.gpgsign=false', 'commit', '--quiet', '-m', 'Create fixture')
        $head = Invoke-TestGit @('rev-parse', 'HEAD')
        if ($Scenario -eq 'dirty-checkout') { Write-FixtureText dirty.txt 'local work' }

        $failure = $null
        try { & $helper -OutputDirectory $output }
        catch { $failure = $_.Exception.Message }

        Assert-That ($state.Calls.Count -eq $ExpectedCalls) "$Scenario`: wrong number of restore calls."
        if ($ExpectedError) {
            Assert-That ($failure -like "*$ExpectedError*") "$Scenario`: expected '$ExpectedError', got '$failure'."
        } else {
            Assert-That ($null -eq $failure) "$Scenario`: unexpected failure '$failure'."
        }
        $patch = Join-Path $output 'dependency-locks.patch'
        $base = Join-Path $output 'base-commit.txt'
        Assert-That ((Test-Path -LiteralPath $patch) -eq $ExpectedPatch) "$Scenario`: unexpected patch state."
        Assert-That ((Test-Path -LiteralPath $base) -eq $ExpectedPatch) "$Scenario`: unexpected base commit state."
        if ($ExpectedPatch) {
            Assert-That ((Get-Content -LiteralPath $base) -eq $head) 'Patch base must match the original head.'
            Assert-That (($state.Calls -join ';') -eq 'restore --locked-mode;restore --force-evaluate;restore --locked-mode') 'Restore call order is incorrect.'
            Invoke-TestGit @('restore', '--', 'src/Pons.Example/packages.lock.json', 'tests/Pons.Example.Tests/packages.lock.json')
            Invoke-TestGit @('apply', '--check', $patch)
            Invoke-TestGit @('apply', $patch)
            Assert-That ((Get-Content -LiteralPath src/Pons.Example/packages.lock.json) -eq 'new production lock') 'Production lock was not repaired.'
            Assert-That ((Get-Content -LiteralPath tests/Pons.Example.Tests/packages.lock.json) -eq 'new test lock') 'Test lock was not repaired.'
            Assert-That ((Invoke-TestGit @('rev-parse', 'HEAD')) -eq $head) 'Repair must not create a commit.'
        }
        Write-Host "PASS: $Scenario"
    } finally {
        Pop-Location
    }
}

$temporaryBase = (Resolve-Path -LiteralPath ([IO.Path]::GetTempPath())).Path
$root = Join-Path $temporaryBase "pons-lock-repair-$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $root | Out-Null
try {
    Test-Scenario 'consistent' 1 $false
    Test-Scenario 'stale-locks' 3 $true
    Test-Scenario 'unrelated-error' 1 $false 'solely with NU1004'
    Test-Scenario 'mixed-errors' 1 $false 'solely with NU1004'
    Test-Scenario 'regeneration-error' 2 $false 'regeneration failed'
    Test-Scenario 'verification-error' 3 $false 'did not pass locked restore'
    Test-Scenario 'no-changes' 3 $false 'produced no changes'
    Test-Scenario 'unexpected-change' 3 $false 'Unexpected change'
    Test-Scenario 'untracked-file' 3 $false 'unexpected untracked files'
    Test-Scenario 'deleted-lock' 3 $false 'deleted'
    Test-Scenario 'dirty-checkout' 0 $false 'clean checkout'
} finally {
    $resolvedRoot = (Resolve-Path -LiteralPath $root).Path
    if ((Split-Path -Parent $resolvedRoot) -eq $temporaryBase.TrimEnd([IO.Path]::DirectorySeparatorChar) -and
        (Split-Path -Leaf $resolvedRoot) -match '^pons-lock-repair-[0-9a-f]{32}$') {
        Remove-Item -LiteralPath $resolvedRoot -Recurse -Force
    } else {
        throw "Refusing to remove unexpected test directory: $resolvedRoot"
    }
}
