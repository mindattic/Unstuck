# Code ledger: Unstuck

Every tracked source file and the ticket in this repo's tree that accounts for it (MAT-T484; method:
`mindattic-agent-standard/docs/build-up.md`). Regenerate with
`powershell -File MindAttic.Agency/shared/buildup/code-ledger.ps1 -Repo Unstuck`. Rows marked `assigned`
are written by agents and kept on regeneration; a folder row (ending in `/`) covers every file under it.

**Accounted: 24 of 24 files (100%).** Unseated: 0. Unaccounted: 0.

## Assigned

| Path | Ticket | How | Note |
|---|---|---|---|
| `Directory.Build.props` | UNS-T53 | assigned | build rules for every project (R12: history credited UNS-T2, the script story) |
| `run.ps1` | UNS-T53 | assigned | the shared run menu: R: deploy with the recovery payload |
| `setup/build.ps1` | UNS-T52 | assigned | installer build (S3.1.2) and release zip (S3.1.1) |
| `setup/release.ps1` | UNS-T52 | assigned | GitHub release (S3.1.1, S3.1.2) |
| `unstuck.ps1` | UNS-T46 | assigned | the recovery script: S1.1.1 to S1.1.4 (R12: history credited only UNS-T29) |
| `UnstuckTaskbar.Tests/HotkeyGestureTests.cs` | UNS-T50 | assigned | hotkey gesture rules |
| `UnstuckTaskbar.Tests/LampSettingsTests.cs` | UNS-T50 | assigned | settings through Vault |
| `UnstuckTaskbar.Tests/SettingsServiceTests.cs` | UNS-T50 | assigned | settings service |
| `UnstuckTaskbar.Tests/StartupRegistrarTests.cs` | UNS-T54 | assigned | dev builds are left alone |
| `UnstuckTaskbar.Tests/TestVaultRoots.cs` | UNS-T50 | assigned | temp Vault roots for every settings test |
| `UnstuckTaskbar.Tests/UnstuckRunnerTests.cs` | UNS-T5 | assigned | report parsing |
| `UnstuckTaskbar/App.xaml` | UNS-T55 | assigned | the tray app's composition root (built membrane, R17) |
| `UnstuckTaskbar/App.xaml.cs` | UNS-T55 | assigned | the tray app's composition root (built membrane, R17) |
| `UnstuckTaskbar/Hotkeys/` | UNS-T50 | assigned | global hotkeys and the capture window (S2.1.1 to S2.1.3) |
| `UnstuckTaskbar/Recovery/UnstuckRunner.cs` | UNS-T5 | assigned | runs unstuck.ps1 off the UI thread and parses its report |
| `UnstuckTaskbar/Settings/` | UNS-T50 | assigned | the user hotkey setting, kept in Vault and applied live |
| `UnstuckTaskbar/Startup/StartupRegistrar.cs` | UNS-T54 | assigned | the installed app's shortcut and the pre-Scheduler logon task removal |
| `UnstuckTaskbar/Tray/TrayIconService.cs` | UNS-T50 | assigned | tray icon, menu (alternate hotkey) and report balloon |

## Every file

| Path | Status | Ticket | From | Other tickets in its history |
|---|---|---|---|---|
| `Directory.Build.props` | accounted | UNS-T53 | assigned |  |
| `run.ps1` | accounted | UNS-T53 | assigned |  |
| `setup/build.ps1` | accounted | UNS-T52 | assigned |  |
| `setup/release.ps1` | accounted | UNS-T52 | assigned |  |
| `unstuck.ps1` | accounted | UNS-T46 | assigned |  |
| `UnstuckTaskbar.Tests/HotkeyGestureTests.cs` | accounted | UNS-T50 | assigned |  |
| `UnstuckTaskbar.Tests/LampSettingsTests.cs` | accounted | UNS-T50 | assigned |  |
| `UnstuckTaskbar.Tests/SettingsServiceTests.cs` | accounted | UNS-T50 | assigned |  |
| `UnstuckTaskbar.Tests/StartupRegistrarTests.cs` | accounted | UNS-T54 | assigned |  |
| `UnstuckTaskbar.Tests/TestVaultRoots.cs` | accounted | UNS-T50 | assigned |  |
| `UnstuckTaskbar.Tests/UnstuckRunnerTests.cs` | accounted | UNS-T5 | assigned |  |
| `UnstuckTaskbar/App.xaml` | accounted | UNS-T55 | assigned |  |
| `UnstuckTaskbar/App.xaml.cs` | accounted | UNS-T55 | assigned |  |
| `UnstuckTaskbar/Hotkeys/HotkeyCaptureWindow.xaml` | accounted | UNS-T50 | assigned |  |
| `UnstuckTaskbar/Hotkeys/HotkeyCaptureWindow.xaml.cs` | accounted | UNS-T50 | assigned |  |
| `UnstuckTaskbar/Hotkeys/HotkeyGesture.cs` | accounted | UNS-T50 | assigned |  |
| `UnstuckTaskbar/Hotkeys/HotkeyManager.cs` | accounted | UNS-T50 | assigned |  |
| `UnstuckTaskbar/Hotkeys/Win32Interop.cs` | accounted | UNS-T50 | assigned |  |
| `UnstuckTaskbar/Recovery/UnstuckRunner.cs` | accounted | UNS-T5 | assigned |  |
| `UnstuckTaskbar/Settings/SettingsApplier.cs` | accounted | UNS-T50 | assigned |  |
| `UnstuckTaskbar/Settings/SettingsService.cs` | accounted | UNS-T50 | assigned |  |
| `UnstuckTaskbar/Settings/TaskbarSettings.cs` | accounted | UNS-T50 | assigned |  |
| `UnstuckTaskbar/Startup/StartupRegistrar.cs` | accounted | UNS-T54 | assigned |  |
| `UnstuckTaskbar/Tray/TrayIconService.cs` | accounted | UNS-T50 | assigned |  |
