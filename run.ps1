#Requires -Version 5.1
<#
.SYNOPSIS
    Unstuck's run menu: [1] Run  [2] Redeploy  [3] Exit  (the MindAttic standard, MAT-T279).

.DESCRIPTION
    The installer, not the recovery: unstuck.ps1 is the recovery itself, and unstuck.bat runs it with no install.
    run.bat beside this file (Write-RunBat) opens the same menu on a double-click; install.bat runs Redeploy.
    Everything else lives in MindAttic.Agency\shared\deploy-lib.ps1's Invoke-AppRun:
      [1] Run       the deployed tray app, started the way a double-click would start it: Unstuck.Electron.exe
      [2] Redeploy  build Release and deploy it flat to <Release folder>\Unstuck (R:\Apps\Unstuck, MAT-T550):
                    Unstuck.Electron.exe with its UiHost in resources\backend\ (.agent\publish.json),
                    and the payload: unstuck.ps1, unstuck.bat, logo.ico and commands\
      [3] Exit
    21 is Redeploy, then Run. -RunDebug (not on the menu) runs the Electron app from source (npm run dev).

    A redeploy stops Unstuck running from the folder it replaces before it builds, and waits until Windows has removed it.
    If the tray app was running in this desktop session it is started again afterwards, also when the redeploy failed;
    one that wasn't running is not started. It also runs Unstuck.UiHost.exe --write-settings-manifest, so
    MindAttic Vault shows this app's tab.

    Finding deploy-lib.ps1, first match wins:
      1. $env:MINDATTIC_DEPLOY_LIB, the full path of a deploy-lib.ps1 (a dev copy, or a workspace elsewhere)
      2. walking up from this folder, at each ancestor <dir>:
           <dir>\MindAttic.Agency\shared\deploy-lib.ps1           (the canonical copy, current with main)
           <dir>\mindattic-agent-standard\shared\deploy-lib.ps1   (the workspace-root mirror; lags until
                                                                    sync-workspace-copy.ps1 runs)
      3. the same two under D:\Projects\MindAttic (repos in another workspace root, e.g. D:\Projects\GunGreenEyes)

.EXAMPLE
    .\run.ps1                    the menu
    .\run.ps1 -Redeploy          build and deploy (install.bat)
    .\run.ps1 -RunRelease        Run: the installed tray app, no build
    .\run.ps1 -Redeploy -RunRelease             Deploy & Run
    .\run.ps1 -Redeploy -DryRun  print what would be built and launched, do nothing
#>
param(
    [switch]$Redeploy,
    [switch]$RunDebug,
    [switch]$RunRelease,
    [switch]$DryRun,
    [Parameter(ValueFromRemainingArguments = $true)][string[]]$AppArgs = @()
)
$ErrorActionPreference = 'Stop'

# Whether a redeploy stopped the tray app, to start it again, and the processes it stopped, which Windows can list for minutes.
$tray = @{ Stopped = $false; Ids = @() }

function Get-UnstuckProcess([string]$Folder) {
    <# Unstuck's processes running from $Folder, and no others (a dev build's, or an installed copy's). #>
    Get-CimInstance Win32_Process -Filter "Name='Unstuck.Electron.exe' OR Name='Unstuck.UiHost.exe'" |
        Where-Object { $_.ExecutablePath -and $_.ExecutablePath.StartsWith("$Folder\", [StringComparison]::OrdinalIgnoreCase) }
}

function Test-TrayRunning([string]$Folder) {
    <# Whether the tray app runs from $Folder in this desktop session. A --tour doesn't count: it takes no hotkeys. #>
    $mySession = (Get-Process -Id $PID).SessionId
    [bool](Get-UnstuckProcess $Folder | Where-Object {
        $_.SessionId -eq $mySession -and $_.Name -eq 'Unstuck.Electron.exe' -and $tray.Ids -notcontains $_.ProcessId -and $_.CommandLine -notmatch '\s--(type=|tour\b)' })
}

function Start-StoppedTray([string]$Folder) {
    <# Starts the tray app PreBuild stopped, unless one is running again already (MindAttic.Scheduler's job may start its own). #>
    if (-not $tray.Stopped) { return }
    if (Test-TrayRunning $Folder) { Write-Host "  Unstuck.Electron.exe is running again already" -ForegroundColor DarkGray }
    else {
        Start-Process -FilePath (Join-Path $Folder 'Unstuck.Electron.exe') -WorkingDirectory $Folder
        Write-Host "  started Unstuck.Electron.exe again" -ForegroundColor DarkGray
    }
    $tray.Stopped = $false
}

$Override = @{
    Exe        = 'Unstuck.Electron.exe'
    PreBuild   = {
        param($Config, $Out)
        $target = $Out -replace '\.staging$', ''
        $tray.Stopped = Test-TrayRunning $target
        $ids = @(Get-UnstuckProcess $target | ForEach-Object { [int]$_.ProcessId })
        if (-not $ids) { return }
        $tray.Ids = $ids
        Stop-Process -Id $ids -Force -ErrorAction SilentlyContinue
        # Windows can take over 2 minutes to remove Unstuck.Electron.exe (UNS-T90), and its files stay locked until then.
        $deadline = (Get-Date).AddMinutes(4)
        while ($left = @(Get-Process -Id $ids -ErrorAction SilentlyContinue)) {
            if ((Get-Date) -gt $deadline) { throw "Still running 4 minutes after being stopped: $(($left | ForEach-Object { "$($_.Name) ($($_.Id))" }) -join ', ')." }
            Start-Sleep -Milliseconds 250
        }
    }
    PostBuild  = {
        param($Config, $Out)
        # Where the UiHost looks for the script: beside Unstuck.Electron.exe (ScriptLocator).
        Copy-Item -LiteralPath "$PSScriptRoot\unstuck.ps1", "$PSScriptRoot\unstuck.bat", "$PSScriptRoot\assets\logo.ico" -Destination $Out -Force
        Copy-Item -LiteralPath "$PSScriptRoot\commands" -Destination $Out -Recurse -Force
        # Seeds first-run defaults and writes settings.manifest.json so MindAttic Vault shows this app's tab.
        & (Join-Path $Out 'resources\backend\Unstuck.UiHost.exe') --write-settings-manifest | Out-Null
        if ($LASTEXITCODE) { throw "Unstuck.UiHost.exe --write-settings-manifest failed ($LASTEXITCODE)" }
        Start-StoppedTray $Out
    }
}

function Find-DeployLib {
    if ($env:MINDATTIC_DEPLOY_LIB -and (Test-Path -LiteralPath $env:MINDATTIC_DEPLOY_LIB)) { return $env:MINDATTIC_DEPLOY_LIB }
    $roots = @()
    $d = $PSScriptRoot
    while ($d) { $roots += $d; $d = Split-Path -Parent $d }
    $roots += 'D:\Projects\MindAttic'
    foreach ($r in $roots) {
        foreach ($rel in 'MindAttic.Agency\shared\deploy-lib.ps1', 'mindattic-agent-standard\shared\deploy-lib.ps1') {
            $p = Join-Path $r $rel
            if (Test-Path -LiteralPath $p) { return $p }
        }
    }
    throw 'deploy-lib.ps1 not found: clone MindAttic.Agency beside this repo, or set MINDATTIC_DEPLOY_LIB to its path.'
}

. (Find-DeployLib)
try {
    Invoke-AppRun -Repo $PSScriptRoot -Redeploy:$Redeploy -RunDebug:$RunDebug -RunRelease:$RunRelease -DryRun:$DryRun `
        -AppArgs $AppArgs -Override $Override
} finally {
    # A failed redeploy never reaches PostBuild: bring back the tray app it stopped.
    Start-StoppedTray (Get-DeployTarget -RepoName (Split-Path -Leaf $PSScriptRoot))
}
