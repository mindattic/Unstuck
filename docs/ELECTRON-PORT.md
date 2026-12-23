---
layer: plan
status: living
ticket: UNS-T65
---
# Electron port: callers and views

The caller inventory for rewriting `UnstuckTaskbar` (WPF + WinForms `NotifyIcon`, `UnstuckTaskbar.exe`) as
`src/Unstuck.Electron` (`Unstuck.Electron.exe`, backend `Unstuck.UiHost.exe`), epic UNS-T63, taken 2026-12-19 under
`mindattic-agent-standard/docs/ELECTRON-STANDARD.md` section 6. Every caller below is **kept** (the UiHost or the kit
keeps it working unchanged), **repointed** (changed to name the Electron app, by the task named) or **shimmed** (an
`UnstuckTaskbar.exe` forwarder from `MindAttic.Components.Electron.Shim`).

Searched: every repo under `D:\Projects\MindAttic` (`bin`, `obj`, `node_modules` left out), the shortcuts under
`R:\Apps`, the Desktop and the Start Menu, Auto.GamePlay's TourGroup, MindAttic.Scheduler's `jobs.json` and the
`%APPDATA%` / `%LOCALAPPDATA%` `MindAttic` folders.

**Done 2026-12-23 (UNS-T90):** the WPF app and its tests are deleted, and nothing builds, deploys or starts
`UnstuckTaskbar.exe`. Its paths and lines below are as of commit 0e4cf75; what it said about a parity window is over.

Unstuck is a tray app: it has no main window, only a tray icon with a menu, global hotkeys, balloon tips and one
small modal. The recovery itself is `unstuck.ps1`; it does not change in the port.

## Exe name

| Caller | Where | Uses | Verdict |
|---|---|---|---|
| MindAttic.Scheduler job `UnstuckTaskbar` | `MindAttic.Scheduler/jobs.json:150-158` | `"%MINDATTIC_RELEASE%Unstuck\UnstuckTaskbar.exe"` at logon, `keepRunning` | repointed in M.SCHD-T323 (command `Unstuck.Electron.exe`); the WPF exe still sits beside it during the parity window |
| Run menu and deploy | `run.ps1:46-47` (`Exe`, `Plan` dotnet `UnstuckTaskbar.csproj`), `:48-55` (PreBuild finds the running `UnstuckTaskbar` process), `:60-64` (PostBuild runs it with `--write-settings-manifest` and restarts it) | the exe name and process name | repointed in this repo, Release feature: `Exe = 'Unstuck.Electron.exe'`, `.agent/publish.json` with `UnstuckTaskbar.csproj` in `beside`; the manifest switch moves to `Unstuck.UiHost.exe`. Done in UNS-T87: a redeploy starts again whichever tray app it stopped; Run and the shortcut open `Unstuck.Electron.exe` |
| MindAttic Apps folder shortcut | `R:\Apps\MindAttic Apps\Unstuck.lnk` (target `R:\Apps\Unstuck\UnstuckTaskbar.exe`), written by `mindattic-agent-standard/shared/refresh-shortcuts.ps1` from run.ps1's `ReleaseExe`, else `Exe` | the exe | kept: follows run.ps1, so it opens the Electron exe (UNS-T87) |
| Start Menu shortcut `MindAttic\UnstuckTaskbar.lnk` | written by the app itself, `UnstuckTaskbar/Startup/StartupRegistrar.cs:19`, `:41-56`; on disk `%APPDATA%\Microsoft\Windows\Start Menu\Programs\MindAttic\UnstuckTaskbar.lnk` | targets the running exe | repointed in this repo, Desktop integration feature: the UiHost keeps `StartupRegistrar` and points the link at `Unstuck.Electron.exe` (the process path Main passes in `UNSTUCK_APP_EXE`, not its own; unset in dev and ignored on a tour), once the page has connected, so `startupFailed` reaches it (UNS-T83) |
| Legacy logon task `\MindAttic\UnstuckTaskbar\Logon` | `StartupRegistrar.cs:18`, `:27`, `:35-39`; `jobs.json:157` (`replaces`) | removed on every start | kept: the UiHost keeps the removal |
| Recovery script's protected list | `unstuck.ps1:94` | process name `UnstuckTaskbar`, so a recovery never kills the tray app | repointed in this repo, Desktop integration feature: `Unstuck.Electron` and `Unstuck.UiHost` added in UNS-T86 (keep `UnstuckTaskbar` until WPF is deleted) |
| Script path | `UnstuckTaskbar/Recovery/UnstuckRunner.cs:54` | `unstuck.ps1` beside the exe (`AppContext.BaseDirectory`) | kept: the UiHost finds it beside `Unstuck.Electron.exe` (the deploy stage puts the payload there, run.ps1 PostBuild) |
| Installer | `setup/Unstuck.iss:30`, `:53`, `:57`, `:60`, `:63`; `setup/build.ps1:7`, `:46` | publishes and starts `UnstuckTaskbar.exe`, Run key `Unstuck`, Start menu `Unstuck Tray` | repointed in this repo, Release feature (installer packs the Electron stage) |
| Docs | `README.md`, `docs/tray-app.md:3`, `docs/overview.md:108`, `:114`, `docs/BIBLE.md:28`, `docs/RELEASE.md:25`, `install.bat:3` | the exe name | repointed in this repo, Release feature (docs) |
| Tests | `UnstuckTaskbar.Tests/StartupRegistrarTests.cs:9-11` | dev-build paths of `UnstuckTaskbar.exe` | kept until WPF is deleted; `tests/Unstuck.UiHost.Tests` covers the UiHost copy |
| `/unstuck` command | `commands/unstuck.md`, `mindattic-agent-standard/shared/commands/unstuck.md:9`, `shared/abilities/unstuck.md`, `shared/codex-command-catalog.md:1656` | runs `unstuck.ps1`; names the tray app only in prose | kept (prose updated with the docs) |
| Hook contract matrix | `mindattic-agent-standard/docs/hook-contract-matrix.md:739` | the legacy task name, as a baseline | kept |
| TourGroup entry `Unstuck` | `Auto.GamePlay/tours/mindattic.tourgroup.json:27` (`skip`), `:1136-1144` (`kind: "app"`, `enabled: false`, no `exe`, no stops) | the repo only | kept: skipped, a tray app has no window to show |
| Electron standard order table | `mindattic-agent-standard/docs/ELECTRON-STANDARD.md:174` | the repo name only | kept |

Nothing in another repo's code starts `UnstuckTaskbar.exe`, so no shim is needed: the Scheduler job, the shortcuts
and the installer are all repointed.

## Command-line switches

| Switch | Where | Effect | Verdict |
|---|---|---|---|
| `--write-settings-manifest` | `App.xaml.cs:25` (`SettingsManifestCommand.TryRun<TaskbarSettings>`), run by `run.ps1:63` | seeds `settings.json` defaults and writes `settings.manifest.json` so MindAttic Vault shows the Unstuck tab, then exits | kept: moves to `Unstuck.UiHost.exe`, headless, before Kestrel starts; run.ps1 PostBuild runs it there (Release feature) |

The tray app takes no other arguments.

`Unstuck.Electron.exe --tour` is new (`src/Unstuck.UiHost/Tour.cs`): a run answers with a canned result, no hotkey or
shortcut is touched, Settings... only shows a notice, and the reports and settings are demo files in
`%TEMP%\MindAttic\Unstuck.Tour`.

## Mutex, pipes, protocol, app bus, Vault

| What | Where | Verdict |
|---|---|---|
| Mutex `Local\UnstuckTaskbar.Instance` | `App.xaml.cs:14`, `:31-37`; a second launch exits quietly | replaced by the kit's single-instance lock (no outside caller opens the mutex). During the parity window the WPF and Electron apps must not both run: both would take the same hotkeys, so the Scheduler job runs only one of them |
| Vault settings app `UnstuckTaskbar` | `Settings/TaskbarSettings.cs:11-12` (`[SettingsApp("UnstuckTaskbar", "Unstuck", Local = true)]`), `Settings/SettingsService.cs:12`; file `%LOCALAPPDATA%\MindAttic\UnstuckTaskbar\settings.json` | kept: the UiHost reads and watches the same file under the same app id, so Vault Settings and saved hotkeys carry over |
| Vault keys | `App.xaml.cs:39` (`KeyImporter.ImportAppScopedFor("UnstuckTaskbar")`) | kept in the UiHost |
| Open Vault Settings | `Tray/TrayIconService.cs:172-176` (`VaultSettings.Open("UnstuckTaskbar")`) | kept in the UiHost |
| Reports | `UnstuckRunner.cs:57-62`: `%LOCALAPPDATA%\MindAttic\Unstuck\last-run.txt`, `history.log` (written by `unstuck.ps1`) | kept |

No named pipe, no `x://` protocol and no app-bus source. The Electron app gets the kit's single-instance lock and the
protocol `unstuck`; neither has an old caller.

## Tray and global shortcut

Tray (`Tray/TrayIconService.cs`), rebuilt on every open (`:115-153`):

| Item | Line | Action | Enabled |
|---|---|---|---|
| `Hotkey: <chords>` (grey label) | `:118` | none | always |
| **Run Unstuck Now** (bold in WPF, plain in Electron, whose menus have no bold; the double-click action) | `:125-127` | plain recovery | not while running |
| Run With > Check Only (change nothing) | `:130` | `-Check` | not while running |
| Run With > Restart Explorer | `:132` | `-Explorer` | |
| Run With > Restart PowerToys (mouse hooks) | `:133` | `-Hooks` | |
| Run With > Close Overlay Apps | `:134` | `-Overlays` | |
| Run With > Everything | `:136` | `-Explorer -Hooks -Overlays` | |
| Show Last Report | `:140-141` | opens `last-run.txt` (Notepad fallback) | the file exists |
| Show History | `:142-143` | opens `history.log` | the file exists |
| Settings... | `:144` | Vault Settings | always |
| Set Alternate Hotkey... | `:147` | the capture modal | always |
| Clear Alternate Hotkey | `:148-149` | clears `HotkeyGesture` | a gesture is set |
| Exit | `:152` | quits | always |

- Icon: the exe's own icon (`assets/logo.ico`, `:38`). Double-click runs the recovery (`:43`).
- Tooltip: `Unstuck - <chords> runs recovery`, or `Unstuck - running recovery...` during a run, cut to 127
  characters (`:69-71`, `:89`).
- Balloons (`:73-77`): the run's summary, Warning when it needs attention, a click opens the full report (`:45`,
  `:91-95`); `Unstuck failed` (`:100`); `Hotkey unavailable` (`:48-52`); `Start Menu shortcut failed` (`:111`);
  `No report yet` (`:159`); `Couldn't open the report` (`:167`); `MindAttic Vault isn't installed` (`:175`);
  `Alternate hotkey set` / `Alternate hotkey cleared` (`:186`, `:194`). In Electron they are native notifications with the
  same titles and texts (`src/renderer/notices.ts`), without the balloon's info, warning or error icon; a click on one
  that opens no report does nothing.

Global shortcuts (`Hotkeys/HotkeyManager.cs`, `RegisterHotKey` on a message-only window, `MOD_NOREPEAT`):

- **Ctrl+Alt+Break**, always on (`App.xaml.cs:49`); registered twice, as `VK_PAUSE` and `VK_CANCEL`, because which
  one arrives with Ctrl held depends on the keyboard (`HotkeyManager.cs:15-17`, `:58-80`); retried every 30 s while
  another app holds it (`:25`).
- **Ctrl+Alt+U**, always on (`App.xaml.cs:50`, UNS-T35), the same retry (`:83-104`).
- One **alternate hotkey** from `settings.json` `HotkeyGesture` (`:107-123`), applied by `SettingsApplier` when the file
  changes (`App.xaml.cs:54-61`).

Verdict: kept. The hotkeys stay in .NET (the `VK_PAUSE`/`VK_CANCEL` pair and the retry are Win32 `RegisterHotKey`
behaviour Electron's `globalShortcut` does not reproduce), so the UiHost owns them and raises an event the renderer
turns into a run; the tray is the kit's `menus.tray` model with these items and texts, the balloons are kit
notifications. Kit growth this needs (start hidden with no window, tray double-click, a notification click that opens
a file) is filed by the Desktop integration feature against MindAttic.Components when it starts.

The UiHost stays resident with the tray: Unstuck is a background service by design (standard section 3).

## Code-behind to contract

| WPF | Contract (UNS-T67) | Notes |
|---|---|---|
| `TrayIconService.RunNow`, `Run(RecoveryOptions)` | `unstuck.recovery.run { check, explorer, hooks, overlays }` | null result (running or cooldown) is a no-op |
| `UnstuckRunner.IsRunning` | state `unstuck.recovery` (`running`) | tooltip text and menu enabled state are renderer-only |
| `RecoveryResult` (summary, needs attention, exit code) | state `unstuck.recovery` (`lastResult`), event `recoveryFinished` | |
| run exception | event `recoveryFailed` | |
| `CurrentHotkeyText`, `BuiltInActive`, `BuiltInExtraActive` | state `unstuck.hotkeys` | the "(waiting - in use by another app)" text is renderer-only |
| `HotkeyManager.HotkeyPressed` | handled in the UiHost (runs the recovery) | |
| `HotkeyManager.RegistrationFailed` | event `hotkeyUnavailable` | |
| `SetAlternateHotkey` / `HotkeyCaptureWindow` | `unstuck.hotkeys.validate`, `unstuck.hotkeys.setAlternate` | the modal reads the key in the renderer; validity and the "already a permanent hotkey" check stay in `HotkeyGesture` |
| `ClearAlternateHotkey` | `unstuck.hotkeys.clearAlternate` | |
| `OpenFile(LastReportPath / HistoryPath)` and the `File.Exists` checks | `unstuck.reports.open { which }`, state `unstuck.reports` | |
| `OpenSettings` | `unstuck.settings.open` | |
| `PrepareStartup` failure | event `startupFailed` | |
| Exit | the kit's quit | |

## Element names (future DOM ids)

| Name | Element | Named by | Verdict |
|---|---|---|---|
| `CapturedText` | the captured chord, `Hotkeys/HotkeyCaptureWindow.xaml:17` | its own code-behind only | kept as a DOM `id` |
| `ErrorText` | the validation message, `:19` | its own code-behind only | kept as a DOM `id` |
| `OkButton` | **Set**, `:22` | its own code-behind only | kept as a DOM `id` |

No tour stop, test or doc names an `x:Name` or `AutomationId`. Tray menu items keep their exact texts as their
accessible names; their kit `elementId`s are the texts in kebab case.

## Views

| View | XAML lines | Notes |
|---|---|---|
| `UnstuckTaskbar/Hotkeys/HotkeyCaptureWindow.xaml` | 27 | the one window: "Set Alternate Hotkey" modal; done in UNS-T82: `src/Unstuck.Electron/src/renderer/pages/HotkeyCapturePage.tsx`, key names in `src/renderer/keys.ts`. Tab, Enter and Space without Ctrl, Alt or Win work the buttons instead of being captured |
| `UnstuckTaskbar/App.xaml` | 11 | resources only; deleted with the WPF project |

There is no MainWindow. The only window is the capture modal (`HotkeyCaptureWindow.xaml:4-6`): title
`Set Alternate Hotkey`, `width: 380`, `height: 180`, not resizable (so `minWidth: 380`, `minHeight: 180`), centred on
the screen, topmost, not in the taskbar. That is the `createApp({ window })` size; the window stays hidden until
Set Alternate Hotkey... opens it, closing it hides it, and a second launch shows nothing (the kit's tray-app mode).

## Parity

What the WPF tray app did, and where the Electron app does it, read from the code on 2026-12-23 (UNS-T89). Paths are
under `src/`; `renderer/` and `main/` are in `src/Unstuck.Electron/src/`. The unit tests (`src/Unstuck.Electron/test`),
the NUnit tests (`tests/`) and `e2e/capture.spec.ts` are written, not run, so none of them counts as a check.

"Checked in the real app" means:

- **tour**: driven in `Unstuck.Electron.exe --tour` (UNS-T82 to UNS-T86, and again on kit ed7f7a7 in UNS-T98), where the recovery, reports and settings are
  stand-ins and no hotkey is taken;
- **deployed**: seen in the app in `R:\Apps\Unstuck`;
- **backend**: the real UiHost with the deployed `unstuck.ps1`, driven over its socket on 2026-12-23 (UNS-T97) with temp
  settings and reports, and every run forced to `-Check`;
- **no**: not checked.

| # | WPF behaviour | Where the Electron app does it | Checked in the real app |
|---|---|---|---|
| 1 | `Hotkey: <chords>`, grey, with "(waiting - in use by another app)" | `renderer/tray.ts` `trayMenu`, `chords`; state from `Unstuck.UiHost/HotkeysService.cs` | tour |
| 2 | **Run Unstuck Now**, disabled during a run | `renderer/tray.ts` `RUNS`, `renderer/TrayMenu.tsx`; `Unstuck.UiHost/RecoveryService.cs` | tour (canned run); backend: started, a second run refused, finished; a real recovery: no |
| 3 | Run With: Check Only, Restart Explorer, Restart PowerToys, Close Overlay Apps, Everything | `renderer/tray.ts` `RUNS`; `Unstuck.UiHost/AppMethods.cs` `RecoveryRunAsync`; `Unstuck.Core/Recovery/UnstuckRunner.cs` `Switches` | the items: tour; each sends its own switches: tour; a real recovery with each switch: no |
| 4 | Show Last Report, Show History, enabled when the file exists, Notepad fallback | `renderer/TrayMenu.tsx`; `Unstuck.UiHost/ReportsStatePublisher.cs`, `AppMethods.cs` `ReportsOpenAsync`, `Desktop.cs` | the items: tour; backend: the right file is opened, for both; the Notepad fallback: no |
| 5 | Settings... opens Vault on this app's tab | `Unstuck.UiHost/AppMethods.cs` `SettingsOpenAsync`, `Desktop.cs` | tour (a notice instead of Vault); Vault opening: no |
| 6 | Set Alternate Hotkey... | `renderer/TrayMenu.tsx` shows the modal, rows 23 to 25 | tour |
| 7 | Clear Alternate Hotkey | `renderer/TrayMenu.tsx`; `Unstuck.UiHost/AppMethods.cs` `HotkeysClearAlternateAsync` | tour |
| 8 | Exit | `renderer/tray.ts` (`role: "quit"`), the kit's quit, which stops the UiHost | tour and deployed; the process can stay listed, see below |
| 9 | Tray icon | `main/index.ts` (`logo.ico`, copied by `Unstuck.Electron/mindattic-electron.config.js`) | not by eye |
| 10 | Tooltip: the chords, or "running recovery...", cut to 127 characters | `renderer/tray.ts` `trayToolTip` | tour |
| 11 | Double-click runs the recovery; a single click does nothing | `main/index.ts` (`doubleClick`), `renderer/TrayMenu.tsx`; a hidden window is not shown on a click (kit) | tour (the icon's events raised in Main, not a mouse) |
| 12 | Balloon: a run's summary, "Unstuck" or "Unstuck (check only)"; a click opens the report | `renderer/notices.ts` `recoveryFinished`, `renderer/NoticeHost.tsx` | tour, not seen on screen |
| 13 | Balloon: Unstuck failed | `renderer/notices.ts` `recoveryFailed`; `Unstuck.UiHost/RecoveryService.cs` | no |
| 14 | Balloon: Hotkey unavailable, for a permanent hotkey and for the user's own | `renderer/notices.ts` `hotkeyUnavailable`, `unavailableAtStart`; `Unstuck.UiHost/HotkeysService.cs` | the permanent ones, with the WPF app holding both; not seen on screen. The user's own: no |
| 15 | Balloon: Start Menu shortcut failed | `renderer/notices.ts` `startupFailed`; `Unstuck.UiHost/StartupService.cs` | no |
| 16 | Balloons: No report yet, Couldn't open the report | `Unstuck.UiHost/AppMethods.cs` `ReportsOpenAsync`; `renderer/notices.ts` `hostNotice` | backend: No report yet; Couldn't open the report: no |
| 17 | Balloon: MindAttic Vault isn't installed | `Unstuck.UiHost/AppMethods.cs` `SettingsOpenAsync`; `renderer/notices.ts` `hostNotice` | backend |
| 18 | Balloons: Alternate hotkey set, Alternate hotkey cleared | `Unstuck.UiHost/AppMethods.cs`; `renderer/notices.ts` `hostNotice` | tour, not seen on screen |
| 19 | Ctrl+Alt+Break, always on, as Pause and as Cancel | `Unstuck.Core/Hotkeys/HotkeyManager.cs` `RegisterBuiltIn`, `Win32HotkeyRegistrar.cs` | deployed: held; a press that starts a recovery: no |
| 20 | Ctrl+Alt+U, always on | `Unstuck.Core/Hotkeys/HotkeyManager.cs` `RegisterBuiltInExtra` | deployed: held; a press that starts a recovery: no |
| 21 | A permanent hotkey another app holds is retried every 30 s | `Unstuck.Core/Hotkeys/HotkeyManager.cs` `RegisterPermanent` | deployed: both taken over from the WPF app |
| 22 | The alternate hotkey from `settings.json`, applied when the file is saved, by Vault too | `Unstuck.UiHost/HotkeysService.cs`; `Unstuck.Core/Settings/SettingsApplier.cs` | saving and clearing: tour; backend: Windows registers it, its `WM_HOTKEY` message starts the plain recovery, a save from outside the app swaps it; a physical press: no |
| 23 | Capture modal: 380x180, centred, topmost, not in the taskbar, the chord in `#CapturedText` | `main/index.ts` (`window`), `renderer/pages/HotkeyCapturePage.tsx`, `renderer/keys.ts` | tour |
| 24 | Capture modal: a bare key and a permanent hotkey show why in `#ErrorText`, and Set stays disabled | `Unstuck.UiHost/AppMethods.cs` `HotkeysValidateAsync`; `renderer/pages/HotkeyCapturePage.tsx` | tour |
| 25 | Capture modal: Set saves, Cancel and Esc don't, and all three close it | `renderer/pages/HotkeyCapturePage.tsx`; `Unstuck.UiHost/AppMethods.cs` `HotkeysSetAlternateAsync` | tour |
| 26 | Start Menu shortcut `MindAttic\UnstuckTaskbar.lnk`, and the legacy logon task removed | `Unstuck.UiHost/StartupService.cs`; `Unstuck.Core/Startup/StartupRegistrar.cs` | deployed: the shortcut; removing the task: no |
| 27 | Started at logon and kept running | `MindAttic.Scheduler/jobs.json`, job `UnstuckTaskbar` | deployed: the job starts it, at priority 5; an actual sign-in: no |
| 28 | A recovery never kills the tray app | `unstuck.ps1` `$protected`: `Unstuck.Electron`, `Unstuck.UiHost` | no |
| 29 | One instance; a second launch exits quietly | the kit's single-instance lock; `Unstuck.UiHost/Program.cs` (`SingleInstance`) | tour |
| 30 | `--write-settings-manifest` | `Unstuck.UiHost/Program.cs`, run by `run.ps1` PostBuild | deployed: every redeploy runs it and fails if it does |

Different from the WPF app:

- **Clear Alternate Hotkey** is greyed out when the saved `HotkeyGesture` can't be read or is a permanent hotkey
  (`HotkeysService.SetAlternate`); WPF let it be cleared. Such a value takes no hotkey; Vault or the file can clear it.
- **Shift+Tab, Shift+Enter and Shift+Space** can't be captured as the alternate hotkey: they work the modal's buttons
  (`BUTTON_KEYS` in `HotkeyCapturePage.tsx`). They can still be typed in Vault.
- A notification has no info, warning or error icon, so a run that needs attention shows it only in its text.
- **Run Unstuck Now** isn't bold.

Open problems:

- After Exit or a kill, `Unstuck.Electron.exe` can stay listed for over 2 minutes on a busy disk. Since kit ed7f7a7
  (M.COMP-T747) a relaunch in that time waits for it, up to 5 minutes, instead of exiting; killed and relaunched at once
  in the deployed app, the hotkeys were back in 4 s.
- Windows notifications are turned off for the owner's account, so no notification has been seen on screen.

2026-12-23: the owner approved retiring the WPF app (UNS-T90) before this checklist was finished.
