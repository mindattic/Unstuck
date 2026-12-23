#Requires -Version 5.1
<#
.SYNOPSIS
    Builds artifacts\installer\Unstuck-Setup-v<N>.exe, the Windows installer.

.DESCRIPTION
    1. Builds the Electron tray app into <Out>\stage with deploy-lib.ps1's Publish-Electron, as a redeploy does
       (.agent\publish.json): Unstuck.Electron.exe with its self-contained UiHost in resources\backend\, so the people
       installing it need no .NET. Whatever publish.json puts beside it is left out.
    2. Stages unstuck.ps1, unstuck.bat and logo.ico beside the exe, where the UiHost looks for the script.
    3. Compiles setup\Unstuck.iss with Inno Setup 6 (winget install JRSoftware.InnoSetup).

    It starts and stops no tray app, and needs Node.js, the .NET 10 SDK and MindAttic.Agency beside this repo.

    N is the whole-number major of <Version> in Directory.Build.props (releases are v1, v2, v3...). This runs
    locally, not in CI: the MindAttic packages restore from C:\LocalNuGet, which isn't on nuget.org.
    setup\release.ps1 calls it; run it on its own to build without publishing.

.PARAMETER Out
    Where the installer and its stage go. Default: artifacts\installer, where setup\release.ps1 looks for it.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File setup\build.ps1
#>
[CmdletBinding()]
param([string]$Out)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$props = Join-Path $root 'Directory.Build.props'
if (-not $Out) { $Out = Join-Path $root 'artifacts\installer' }
$Out = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Out)
$stage = Join-Path $Out 'stage'

function Find-DeployLib {
    # The same places run.ps1 looks: MINDATTIC_DEPLOY_LIB, then each ancestor folder, then D:\Projects\MindAttic.
    if ($env:MINDATTIC_DEPLOY_LIB -and (Test-Path -LiteralPath $env:MINDATTIC_DEPLOY_LIB)) { return $env:MINDATTIC_DEPLOY_LIB }
    $roots = @()
    for ($d = $root; $d; $d = Split-Path -Parent $d) { $roots += $d }
    foreach ($r in $roots + 'D:\Projects\MindAttic') {
        foreach ($rel in 'MindAttic.Agency\shared\deploy-lib.ps1', 'mindattic-agent-standard\shared\deploy-lib.ps1') {
            if (Test-Path -LiteralPath "$r\$rel") { return "$r\$rel" }
        }
    }
    throw 'deploy-lib.ps1 not found: clone MindAttic.Agency beside this repo, or set MINDATTIC_DEPLOY_LIB to its path.'
}

$version = ([xml](Get-Content $props)).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
if (-not $version) { throw "No <Version> in $props" }
$parts = $version.Split('.')
if (@($parts | Select-Object -Skip 1 | Where-Object { $_ -ne '0' }).Count -gt 0) {
    throw "Version $version isn't a whole number. Set <Version> in $props to N.0.0."
}
$major = $parts[0]

$iscc = @("$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe", "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe", "$env:ProgramFiles\Inno Setup 6\ISCC.exe") |
    Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) { throw 'Inno Setup 6 not found (winget install JRSoftware.InnoSetup)' }

. (Find-DeployLib)
$plan = Get-Plan $root
if ($plan.Kind -ne 'electron') { throw "Expected an 'electron' plan in .agent\publish.json, found '$($plan.Kind)'." }
$plan.Beside = @()

if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
New-Item -ItemType Directory -Force -Path $stage | Out-Null

# 1. tray app
Write-Host "  Building Unstuck.Electron v$major" -ForegroundColor Cyan
Publish-Electron -Plan $plan -Out $stage

# 2. payload
Copy-Item (Join-Path $root 'unstuck.ps1'), (Join-Path $root 'unstuck.bat'), (Join-Path $root 'assets\logo.ico') $stage
foreach ($f in 'Unstuck.Electron.exe', 'resources\backend\Unstuck.UiHost.exe', 'unstuck.ps1', 'unstuck.bat', 'logo.ico') {
    if (-not (Test-Path (Join-Path $stage $f))) { throw "The stage has no $f ($stage)" }
}
$files = Get-ChildItem $stage -Recurse -File | Measure-Object Length -Sum
Write-Host ("  Staged {0} files, {1:N1} MB, in {2}" -f $files.Count, ($files.Sum / 1MB), $stage) -ForegroundColor DarkGray

# 3. installer
& $iscc /Q "/DMajor=$major" "/DStage=$stage" "/O$Out" (Join-Path $PSScriptRoot 'Unstuck.iss')
if ($LASTEXITCODE -ne 0) { throw "installer build failed ($LASTEXITCODE)" }

$setup = Join-Path $Out "Unstuck-Setup-v$major.exe"
Write-Host ("  Built {0} ({1:N1} MB)" -f $setup, ((Get-Item $setup).Length / 1MB)) -ForegroundColor Green
