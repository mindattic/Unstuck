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
