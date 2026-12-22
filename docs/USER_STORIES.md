---
codex: 1
project: Unstuck
code: UNS
layer: stories
status: living
updated: 2026-10-16
---
<!-- GENERATED from MindAttic.Tickets/data/Tickets.db by `tickets db render`. Do not edit: this file is rewritten from the database; change stories and tickets with the tickets CLI. -->

# Unstuck — User Stories
> ✅ done (shipped & tested) · 🟡 partial · ⬜ planned. Every ✅ cites the test.

## Priority backlog
_Nothing recorded yet._

## Tickets
> Permanent log of every change and fix — this repo's ticket system. Rows are append-only: never
> delete or reword one; only move its Status (open → closed / wont-do) and fill in Ref. Status is
> a word, not a glyph, so tickets don't count toward the story index. Keep this section last.

| ID | Date | Type | Status | Summary | Ref |
|---|---|---|---|---|---|
| UNS-T1 | 2026-10-16 | docs | closed | Start the permanent ticket log in the workflow database | — |
| UNS-T2 | 2026-10-16 | feature | closed | Canonicalize unstuck.ps1 + the /unstuck command in this repo (global ~/.claude copies become forwarders) and add UnstuckTaskbar, a tray app with an assignable global hotkey (incl. media keys) that fires it | dotnet test: 26/26 passed; deploy.ps1 verified (C:\Apps\Unstuck\UnstuckTaskbar.exe built, deploy.bat/unstuck.ps1 unaffected); tray app launched live, single-instance mutex guard confirmed, logon scheduled task + Start Menu shortcut self-registered |
| UNS-T3 | 2026-10-16 | chore | closed | Add deploy.ps1/deploy.bat packaging to C:\Apps\Unstuck and a desktop shortcut | user request |
| UNS-T4 | 2026-10-16 | chore | closed | Add assets, commands, unstuck.ps1 | — |
| UNS-T5 | 2026-10-18 | feature | closed | Tray hotkey runs recovery off the UI thread, requires a modifier unless the key has no default system meaning, and warns in the capture dialog instead of silently refusing | — |
| UNS-T6 | 2026-10-18 | fix | closed | deploy.ps1 restarts UnstuckTaskbar after a redeploy and exits non-zero when publish fails | — |
| UNS-T7 | 2026-10-18 | chore | closed | Add project AGENTS.md pointing to the shared mindattic-agent-standard protocol | — |
| UNS-T8 | 2026-10-18 | fix | closed | Remove a duplicate UNS-T7 row accidentally hand-appended to the generated USER_STORIES.md | — |
| UNS-T9 | 2026-10-18 | chore | closed | Stop registering the UnstuckTaskbar Logon task in deploy/setup (job now in MindAttic.Scheduler M.SCHD-T9) | 09d402d LampSettingsTests.StartWithWindows_IsGone_SchedulerOwnsLogonStart |
| UNS-T10 | 2026-10-19 | chore | wont-do | Convert tracked source files to LF line endings via .gitattributes, per HOUSE-LAW-13 (low priority) | — |
| UNS-T11 | 2026-10-20 | docs | closed | Publish Unstuck docs to GitHub Pages via the shared Agency DocFX pipeline: run adopt-docs-site.ps1 (README.md as home page, docs/*.md as articles, API reference only where the code builds in CI), enable Pages with build_type=workflow, set the repo homepage URL, retire tools/build-readme.ps1 and README.htm, confirm the docs Actions run is green and https://mindattic.github.io/Unstuck/ returns 200. Depends on MAT-T8. Also write the missing README.md first, since it becomes the site's home page. | a009af7 |
| UNS-T12 | 2026-10-20 | chore | closed | Move to MindAttic.Components.Wpf 19.0.0 (Mc->Ma rename): bump the PackageReference and confirm the build; a scan found no Mc-prefixed style/class usages of its own to rename | c19e3d0 |
| UNS-T13 | 2026-10-20 | chore | closed | Bug hunt: run an exhaustive /bughunt over the whole repo and fix every real bug found (each fix under its own fix ticket), then hunt again; close this only when a full pass finds nothing | bughunt 2026-11-18: 2 passes, 3 bugs fixed (UNS-T29/T30/T31); second pass over all tracked source found nothing further |
| UNS-T14 | 2026-10-21 | docs | closed | Update USER_STORIES.md | — |
| UNS-T15 | 2026-10-22 | docs | closed | Update USER_STORIES.md | — |
| UNS-T16 | 2026-10-24 | docs | closed | Update USER_STORIES.md | — |
| UNS-T17 | 2026-10-31 | feature | closed | LAMP: move Unstuck's app-level settings and keys to MindAttic.Vault.Desktop (manifest, LoadOrSeed, shared named keys, cog opens Vault) | 04c0434 LampSettingsTests (46/46) |
| UNS-T18 | 2026-10-31 | chore | closed | Vault tab named after the repo: SettingsApp DisplayName 'Unstuck Taskbar' -> 'Unstuck' | M.VALT-T75 c686eaf |
| UNS-T19 | 2026-10-31 | docs | closed | Update USER_STORIES.md | — |
| UNS-T20 | 2026-11-02 | chore | closed | Write README.md (none exists) so Unstuck can later adopt the MindAttic.Agency docs-site pipeline and publish to GitHub Pages (HOUSE-LAW-14) | a009af7 |
| UNS-T21 | 2026-11-02 | fix | closed | Bughunt sweep, two passes: find and fix real bugs across tracked source (user request 2026-11-02) | — |
| UNS-T22 | 2026-11-02 | fix | closed | Fix the open items the 2026-11-02 bughunt left for decision (run.ps1 stops UnstuckTaskbar only in current session; deploy) | — |
| UNS-T23 | 2026-11-10 | chore | closed | Crash recovery: commit the command-catalog sync (.agent/commands/*.md) and regenerated docs/USER_STORIES.md left uncommitted by the session crash | — |
| UNS-T24 | 2026-11-10 | chore | closed | Crash recovery: commit the command-catalog sync (.agent/commands/*.md) and regenerated docs/USER_STORIES.md left uncommitted by the session crash | — |
| UNS-T25 | 2026-11-10 | chore | closed | Crash recovery / fleet sync: commit the regenerated docs/USER_STORIES.md left uncommitted after other tickets closed elsewhere | — |
| UNS-T26 | 2026-11-10 | chore | closed | Adopt the shared docs-site pipeline: turn on GitHub Pages | — |
| UNS-T27 | 2026-11-17 | docs | closed | Update USER_STORIES.md | — |
| UNS-T28 | 2026-11-18 | feature | closed | User request 2026-11-18: improve Unstuck in every way possible (script, tray app, run.ps1, repo hygiene), write the README and the GitHub Pages docs | a009af7 |
| UNS-T29 | 2026-11-18 | fix | closed | unstuck.ps1 Restart-App relaunched whichever DisplayFusion process had a path (often DisplayFusionHookApp64/Command), so DisplayFusion itself never came back | 9c6d0d0 |
| UNS-T30 | 2026-11-18 | fix | closed | SettingsService watcher: a settings read that fails mid-save returned defaults and silently unregistered the hotkey; skip and retry instead | 3fecdfd SettingsServiceTests.IsReadable_rejects_half_written_or_locked_files_so_a_mid_save_read_keeps_the_hotkey |
| UNS-T31 | 2026-11-18 | fix | closed | HotkeyGesture.TryParse accepted numeric key names: Control+Alt+1 registered Key 1 (Cancel) and Control+9999 passed as valid; map digits to D0-D9, reject other numbers | aa9dbd5 HotkeyGestureTests.A_lone_digit_means_that_digit_key_not_the_enum_value |
| UNS-T32 | 2026-11-18 | feature | closed | User 2026-11-18: one-click install for anyone: prebuilt self-contained release zip on GitHub Releases, Install-Unstuck.bat / PowerShell one-liner that installs to C:\Apps\Unstuck with shortcuts, sign-in start and a default hotkey; README + Pages updated | b56bfc7 release v1.1.0; HotkeyGestureTests.BuiltIn_is_Ctrl_Alt_Break_and_Break_parses_as_Pause; one-click install verified from GitHub |
| UNS-T33 | 2026-11-18 | chore | closed | User 2026-11-18: publish Unstuck v1.0.0 as the first official GitHub release (replaces the v1.1.0 release created earlier the same session) | release v1 (tag at 8d61207); package-release enforces whole-number versions |
| UNS-T34 | 2026-11-18 | feature | closed | Tray icon's right-click menu gains 'Set Alternate Hotkey...' (live key capture) and 'Clear Alternate Hotkey', instead of only via Vault Desktop Settings' typed gesture string | — |
| UNS-T35 | 2026-11-18 | feature | closed | Ctrl+Alt+U becomes a second permanent, hardcoded hotkey (like Ctrl+Alt+Break), independent of the user's one configurable extra-hotkey slot | — |
| UNS-T36 | 2026-11-19 | feature | closed | Inno Setup installer (Unstuck-Setup-vN.exe) like Bananarama: per-user, startup/desktop tasks, Apps & Features uninstall, whole-number release script | setup/Unstuck.iss; verified silent install/uninstall; release v3 |
| UNS-T37 | 2026-11-24 | fix | wont-do | Hunt the whole repo for real bugs with no time limit and fix every confirmed one | portfolio reset: generic bughunt sweep |
| UNS-T38 | 2026-11-26 | feature | closed | Repoint the remaining C:\Apps\Unstuck mentions to R:\MindAttic\Apps\Unstuck: docs/tray-app.md (paths table) and UnstuckTaskbar/Recovery/UnstuckRunner.cs (doc comment); the run menu itself already landed in 1322fbb (MAT-T303). Outcome: no file outside artifacts/ names C:\Apps\Unstuck | 27bdd92 |
| UNS-T39 | 2026-11-26 | chore | closed | Delete the old C:\Apps\Unstuck install now that R:\MindAttic\Apps\Unstuck runs from both Debug and Release. Outcome: the folder is gone | C:\Apps\Unstuck deleted 2026-11-30 (machine step, no commit) |
| UNS-T40 | 2026-11-27 | feature | closed | Unstuck runs only from R:; no C: path or folder left | children done |
| UNS-T41 | 2026-11-27 | feature | closed | Every reference in code and docs points at the R: install | children done |
| UNS-T42 | 2026-11-27 | feature | closed | No C: install of Unstuck is left on the machine | children done |
| UNS-T43 | 2026-11-29 | feature | closed | Replace the README-rendered GitHub Page with a marketing brochure (.github/brochure.json, shared Agency generator, MAT-T356) | c322d71 |
| UNS-T44 | 2026-11-29 | chore | closed | README.md becomes the standard short pointer to the repo's MindAttic docs wiki page; its full content moves to docs/overview.md, the wiki front page (MAT-T355) | — |
| UNS-T45 | 2026-11-30 | feature | closed | unstuck.ps1 gets a frozen desktop working in about three seconds | built |
| UNS-T46 | 2026-11-30 | feature | closed | Release input, kill hung apps, restart Explorer and DisplayFusion, report | built |
| UNS-T47 | 2026-11-30 | feature | closed | System processes, terminals, shells, editors, Claude, Task Manager and the launcher are never killed; Explorer is only restarted | built: unstuck.ps1, BIBLE UNS-LAW-1 |
| UNS-T48 | 2026-11-30 | feature | closed | unstuck check reports what it would do and changes nothing; every run keeps last-run.txt and history.log | built: unstuck.ps1 check mode, BIBLE UNS-LAW-4 |
| UNS-T49 | 2026-11-30 | feature | closed | One keystroke from any app runs the recovery | built |
| UNS-T50 | 2026-11-30 | feature | closed | Ctrl+Alt+Break, Ctrl+Alt+U and a user hotkey | built |
| UNS-T51 | 2026-11-30 | feature | closed | Anyone can install it; whole-number releases on GitHub | built |
| UNS-T52 | 2026-11-30 | feature | closed | Inno Setup installer and GitHub Releases v1-v3 | built |
| UNS-T53 | 2026-11-30 | feature | closed | Built: one Directory.Build.props sets every project's build rules, and run.ps1 (the shared run menu) builds UnstuckTaskbar and deploys Debug and Release to R:\MindAttic\Apps\Unstuck with unstuck.ps1, unstuck.bat, the icon and commands beside the exe | 1322fbb (run.ps1), Directory.Build.props |
| UNS-T54 | 2026-11-30 | feature | closed | Built: the installed tray app keeps its own Start Menu shortcut pointing at itself and removes the logon task versions before UNS-T9 registered, since MindAttic.Scheduler starts it at sign-in; a dev build touches neither | 09d402d |
| UNS-T55 | 2026-11-30 | feature | closed | Built membrane: App.xaml.cs is the tray app's one composition root, single-instance, joining the hotkeys and settings (E2) to the recovery script runner (E1) and the startup housekeeping (E3), and applying Vault.Desktop edits live (build-up R13/R17) | c3727f3 (App.xaml.cs), b56bfc7 |
| UNS-T56 | 2026-11-30 | chore | closed | Move Dev_builds_are_detected, which tests StartupRegistrar (E3), out of HotkeyGestureTests.cs (E2) into StartupRegistrarTests.cs, so each test file tests one feature (debt, build-up comb) | 0ac301c |
| UNS-T57 | 2026-11-30 | feature | closed | Unstuck runs only from R: as one cutover: with every code and doc path at R:\MindAttic\Apps\Unstuck (UNS-T41) and the C:\Apps\Unstuck folder gone (UNS-T42), the running tray app, its script and its report all come from R: | 25b130d; run recorded in note |
| UNS-T58 | 2026-11-30 | chore | closed | Sync generated docs/USER_STORIES.md and docs/CODE_LEDGER.md after UNS-T40/UNS-T57 closed without regenerating them (build-up comb, repo 9) | — |
| UNS-T59 | 2026-12-03 | fix | closed | Release UnstuckTaskbar to the flat Release folder (R:\Apps\Unstuck); drop old-layout paths (MAT-T550) | e2ef477 |
| UNS-T60 | 2026-12-03 | chore | open | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | — |
| UNS-T61 | 2026-12-03 | chore | closed | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | children done |
| UNS-T62 | 2026-12-04 | feature | wont-do | MS-75 check #1 (exists) fails: Release tray exe on R: | Stale check path: R:\MindAttic\Apps\Unstuck\Release is the pre-MAT-T550 layout; the app is deployed flat at R:\Apps\Unstuck\UnstuckTaskbar.exe, which exists (checked 2026-12-22) |
| UNS-T63 | 2026-12-19 | feature | open | Unstuck's WPF UI (Unstuck/UnstuckTaskbar (UnstuckTaskbar.csproj)) is rewritten as Unstuck.Electron.exe on the MindAttic Electron kit over a headless Unstuck.UiHost, at parity, and then the WPF project is deleted (owner directive 2026-12-19, MAT-T732; shape and order in mindattic-agent-standard/docs/ELECTRON-STANDARD.md sections 1-8) | — |
| UNS-T64 | 2026-12-19 | feature | closed | Every caller of Unstuck's WPF app is listed in docs/ELECTRON-PORT.md as kept, repointed or shimmed, and src/Unstuck.Electron/contract.ts with its generated C# declares every method and state path the WPF UI uses (MAT-T732, mindattic-agent-standard/docs/ELECTRON-STANDARD.md section 8 feature 1) | children done |
| UNS-T65 | 2026-12-19 | docs | closed | Unstuck: write docs/ELECTRON-PORT.md, the caller inventory for the Electron port (mindattic-agent-standard/docs/ELECTRON-STANDARD.md section 6): grep the workspace D:\Projects\MindAttic (plus R:\Apps shortcuts, Auto.GamePlay's TourGroup entries and MindAttic.Scheduler jobs) for the exe built from Unstuck/UnstuckTaskbar (UnstuckTaskbar.csproj), its command-line switches, named pipes, mutexes, x:// protocol, app-bus source names and every x:Name/AutomationId a tour, test or doc names; list each with file:line and mark it kept (UiHost or kit keeps it), repointed (a proposed task filed in the caller's repo) or shimmed (MindAttic.Components.Electron.Shim). Also record each WPF window/view with its XAML line count and the MainWindow size/min size for createApp({ window }). It is a tray app with a global shortcut: list both. Acceptance: docs-only commit; the repo still builds (dotnet build) | b7d943f |
| UNS-T66 | 2026-12-19 | feature | closed | Unstuck: create src/Unstuck.Electron and src/Unstuck.UiHost with @mindattic/create-electron-app --dotnet --ui-host (mindattic-agent-standard/docs/ELECTRON-STANDARD.md section 2): kit tgz files packed into src/Unstuck.Electron/kit by MindAttic.Components/electron/tools/publish-kit.ps1 (never by hand), mindattic-electron.config.js naming the exe Unstuck.Electron.exe, Unstuck.UiHost a net10.0 Microsoft.NET.Sdk.Web project on NuGet MindAttic.Components.Electron.Host added to the solution, SingleInstance on; Unstuck/UnstuckTaskbar (UnstuckTaskbar.csproj) untouched. Acceptance: npm run typecheck and npm run build in src/Unstuck.Electron and dotnet build of the solution pass | 853516c |
| UNS-T67 | 2026-12-19 | feature | closed | Unstuck: src/Unstuck.Electron/contract.ts (defineContract) declares every call (<app>.<noun>.<verb>), state path (<app>.<noun>) and event the views of Unstuck/UnstuckTaskbar (UnstuckTaskbar.csproj) use, read from its view models and code-behind, and the generated C# lands in src/Unstuck.UiHost/Contract/; no method bodies yet (mindattic-agent-standard/docs/ELECTRON-STANDARD.md sections 2-3, feature 1). Acceptance: npm run typecheck in src/Unstuck.Electron and dotnet build of the solution pass | 4efc5e9 |
| UNS-T68 | 2026-12-19 | feature | open | The domain logic in Unstuck/UnstuckTaskbar (UnstuckTaskbar.csproj)'s view models and code-behind moves to a WPF-free Unstuck.Core with NUnit tests, one task per view model that holds domain logic (MAT-T732, mindattic-agent-standard/docs/ELECTRON-STANDARD.md section 8 feature 2) | — |
| UNS-T69 | 2026-12-19 | feature | open | Unstuck.UiHost hosts Unstuck.Core on MindAttic.Components.Electron.Host: every contract method and state path, the headless switches, and the single-instance pipes the callers keep, with NUnit tests in tests/Unstuck.UiHost.Tests (MAT-T732, mindattic-agent-standard/docs/ELECTRON-STANDARD.md section 8 feature 3) | — |
| UNS-T70 | 2026-12-19 | feature | open | Every view of Unstuck/UnstuckTaskbar (UnstuckTaskbar.csproj) renders in Unstuck.Electron from kit controls only, old AutomationIds kept as DOM ids: one story per WPF view or tab, one task per screen of about 300 XAML lines or less plus one per dialog; waits for the owner's React-vs-plain-HTML decision (mindattic-agent-standard/docs/ELECTRON-STANDARD.md header) (MAT-T732, mindattic-agent-standard/docs/ELECTRON-STANDARD.md section 8 feature 4) | — |
| UNS-T71 | 2026-12-19 | feature | open | Unstuck.Electron.exe takes the WPF app's argv and deep links, tray and shortcuts where it had them, media roots and --tour safe demo state (MAT-T732, mindattic-agent-standard/docs/ELECTRON-STANDARD.md sections 3, 5 and 8 feature 5) | — |
| UNS-T72 | 2026-12-19 | feature | open | .agent/publish.json kind electron with the WPF project in beside, the run.ps1 override Exe = 'Unstuck.Electron.exe', a TourGroup electron entry, the shortcut, and every caller repointed per docs/ELECTRON-PORT.md (MAT-T732, mindattic-agent-standard/docs/ELECTRON-STANDARD.md sections 4 and 8 feature 6) | — |
| UNS-T73 | 2026-12-19 | feature | open | Playwright e2e specs (one per WPF view) and an owner sign-off note prove parity; then Unstuck/UnstuckTaskbar (UnstuckTaskbar.csproj), its tests, its MindAttic.Components.Wpf reference and App.xaml are deleted in one task and beside is removed from .agent/publish.json (MAT-T732, mindattic-agent-standard/docs/ELECTRON-STANDARD.md section 8 feature 7) | — |
| UNS-T74 | 2026-12-19 | feature | closed | Callers and contract works as one: wire its stories together and prove the feature's acceptance end to end | children done |
| UNS-T75 | 2026-12-19 | chore | closed | Leaf of UNS-T74: build the Electron app and UiHost, run the built app once, show a contract call and the unstuck.hotkeys state round-tripping on HomePage (no recovery run), screenshot it | 17548c9 |
| UNS-T76 | 2026-12-19 | feature | closed | New src/Unstuck.Core (WPF-free) holds UnstuckRunner, TaskbarSettings, SettingsService and StartupRegistrar with NUnit tests in tests/Unstuck.Core.Tests; the WPF tray app uses it unchanged | 995c47f |
| UNS-T77 | 2026-12-19 | feature | closed | HotkeyGesture and SettingsApplier move to Unstuck.Core on their own modifier flags and virtual-key codes, reading and writing the same settings strings, with NUnit round-trip tests | d0a4f3d |
| UNS-T78 | 2026-12-19 | feature | closed | HotkeyManager moves to Unstuck.Core on a message-only window thread and timers instead of HwndSource and DispatcherTimer, same hotkeys and retry, with NUnit tests over a fake registrar | 519ad02 |
| UNS-T79 | 2026-12-19 | feature | closed | Unstuck.UiHost serves recovery.run, reports.open and settings.open with their state and events over Unstuck.Core, handles --write-settings-manifest headless, and finds unstuck.ps1 beside Unstuck.Electron.exe | 73adcdf |
| UNS-T80 | 2026-12-19 | feature | closed | Unstuck.UiHost registers the two permanent hotkeys and the alternate one, runs the recovery on a press, and serves unstuck.hotkeys state, validate, setAlternate, clearAlternate and hotkeyUnavailable | 3cabe7c |
| UNS-T81 | 2026-12-19 | feature | closed | tests/Unstuck.UiHost.Tests covers every contract method, state path and event of Unstuck.UiHost with fake runner and registrar (NUnit, ElectronTestHost) | 91631d2 |
| UNS-T82 | 2026-12-19 | feature | open | The Set Alternate Hotkey modal renders in Unstuck.Electron from kit controls with CapturedText, ErrorText and OkButton kept as DOM ids, capturing a chord and saving it through the UiHost | — |
| UNS-T83 | 2026-12-19 | feature | open | Unstuck.Electron starts with no window in the kit's tray-app mode, shows the 380x180 modal only on demand, and its UiHost points the Start Menu shortcut at Unstuck.Electron.exe | — |
| UNS-T84 | 2026-12-19 | feature | open | Unstuck.Electron's tray shows every WPF tray item with its exact text and enabled state, the tooltip and icon, and runs the recovery on double-click | — |
| UNS-T85 | 2026-12-19 | feature | open | Every WPF tray balloon becomes a kit notification with the same title and text; the run summary's click opens last-run.txt without showing a window | — |
| UNS-T86 | 2026-12-19 | feature | open | unstuck.ps1's protected list adds Unstuck.Electron and Unstuck.UiHost, and Unstuck.Electron.exe --tour shows demo state without running the recovery, hotkeys or shortcut | — |
| UNS-T87 | 2026-12-19 | feature | open | .agent/publish.json kind electron (UnstuckTaskbar beside) and run.ps1 Exe = 'Unstuck.Electron.exe'; .\run.ps1 -Redeploy deploys Unstuck.Electron.exe with unstuck.ps1 to R:\Apps\Unstuck and the tray icon appears | — |
| UNS-T88 | 2026-12-19 | feature | open | setup/build.ps1 and Unstuck.iss pack the Electron stage; the installer's Run key, Start menu entry and launch name Unstuck.Electron.exe | — |
| UNS-T89 | 2026-12-19 | feature | open | e2e/capture.spec.ts and the tray/notice unit tests cover the WPF tray app's behaviour, and docs/ELECTRON-PORT.md gains a parity checklist for the owner's sign-off | — |
| UNS-T90 | 2026-12-19 | feature | open | After the owner's parity sign-off: UnstuckTaskbar and its tests deleted, beside removed, unstuck.ps1 no longer protects UnstuckTaskbar, docs updated | — |
| UNS-T91 | 2026-12-22 | chore | closed | Owner 2026-12-22: pick a project and continue its development from its tickets, checking each is still valid; Unstuck's open tickets are checked against the code and the stale ones closed | UNS-T62 wont-do (stale check path); UNS-T77 to T81 valid and built; UNS-T82 to T89 valid, waiting on M.COMP-T721 to T723; UNS-T90 waits on the owner's sign-off; MS-75 check 1 still names the old R:\MindAttic\Apps path |
| UNS-T92 | 2026-12-22 | feature | open | Headless core works as one: wire its stories together and prove the feature's acceptance end to end | — |
| UNS-T93 | 2026-12-22 | feature | open | UiHost works as one: wire its stories together and prove the feature's acceptance end to end | — |
| UNS-T94 | 2026-12-22 | feature | open | Intake works as one: wire its features together and prove the epic's acceptance end to end | — |
