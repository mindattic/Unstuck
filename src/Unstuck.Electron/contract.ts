import { defineContract, t } from "@mindattic/electron-bridge/contract";

// Every call, state path and event the WPF tray app (UnstuckTaskbar/Tray/TrayIconService.cs,
// Hotkeys/HotkeyCaptureWindow.xaml.cs, App.xaml.cs) uses, served by Unstuck.UiHost. The recovery (unstuck.ps1 through
// UnstuckRunner), the global hotkeys (RegisterHotKey), the settings file and Vault stay in .NET; the tooltip text,
// the menu's enabled states and the capture modal's display are the renderer's.

const Ok = t.object({ ok: t.boolean() }).named("Ok");

const Gesture = t
  .object({
    settings: t.string().describe('The settings-string form saved in settings.json, e.g. "Control+Alt+U".'),
    display: t.string().describe('The display form, e.g. "Ctrl+Alt+U".'),
  })
  .named("Gesture");

const Hotkey = t
  .object({
    gesture: Gesture,
    active: t.boolean().describe("Registered; false while another app holds it (retried every 30 s)."),
  })
  .named("Hotkey");

const RecoveryResult = t
  .object({
    summary: t.string().describe("One short line from unstuck.ps1's report, at most 240 characters."),
    exitCode: t.integer().describe("PowerShell's exit code; -1 when it couldn't start or was stopped."),
    needsAttention: t.boolean().describe("A stuck gamepad button, a key still held, or the run failed."),
    check: t.boolean().describe("The run was Check Only."),
    reportExists: t.boolean().describe("last-run.txt exists, so a click on the notification opens it."),
  })
  .named("RecoveryResult");

export default defineContract({
  name: "Unstuck",
  namespace: "Unstuck.Contract",
  methods: {
    "unstuck.recovery.run": {
      params: t.object({
        check: t.boolean().describe("-Check: report only, change nothing."),
        explorer: t.boolean().describe("-Explorer: force-restart Explorer."),
        hooks: t.boolean().describe("-Hooks: also restart PowerToys."),
        overlays: t.boolean().describe("-Overlays: also close overlay apps."),
      }),
      result: Ok,
      description:
        "Run Unstuck Now (all false) or a Run With item: starts unstuck.ps1 in the background; ok false while a run is going or within the 2 s cooldown. event.recoveryFinished or event.recoveryFailed follows.",
    },
    "unstuck.hotkeys.validate": {
      params: t.object({
        modifiers: t.array(t.enum(["control", "alt", "shift", "windows"])),
        key: t.string().describe("The WPF Key name of the pressed key, e.g. U, F12, Pause, MediaPlayPause."),
      }),
      result: t.object({
        gesture: t.nullable(Gesture).describe("Null when the key can't be read."),
        error: t.nullable(t.string()).describe("Why Set stays disabled: no modifier, or already a permanent hotkey."),
      }),
      description: "Set Alternate Hotkey...: checks a captured chord with HotkeyGesture (IsValid, not Ctrl+Alt+Break or Ctrl+Alt+U).",
    },
    "unstuck.hotkeys.setAlternate": {
      params: t.object({ gesture: t.string().describe("Gesture.settings from unstuck.hotkeys.validate.") }),
      result: Ok,
      description: "Saves the alternate hotkey to settings.json; the settings watcher registers it. Notifies \"Alternate hotkey set\".",
    },
    "unstuck.hotkeys.clearAlternate": {
      params: t.object({}),
      result: Ok,
      description: "Clear Alternate Hotkey: removes it from settings.json; the two permanent hotkeys stay. Notifies \"Alternate hotkey cleared\".",
    },
    "unstuck.reports.open": {
      params: t.object({ which: t.enum(["last", "history"]) }),
      result: Ok,
      description: "Show Last Report / Show History: opens last-run.txt or history.log (Notepad when .txt/.log has no app); ok false when missing.",
    },
    "unstuck.settings.open": {
      params: t.object({}),
      result: Ok,
      description: "Settings...: opens MindAttic Vault on the UnstuckTaskbar tab; ok false when Vault isn't installed.",
    },
  },
  state: {
    "unstuck.recovery": t.object({
      running: t.boolean().describe("A run is in progress: the tooltip says so and the run items are disabled."),
      lastResult: t.nullable(RecoveryResult).describe("The last finished run since the app started."),
    }),
    "unstuck.hotkeys": t.object({
      builtIn: Hotkey.describe("Ctrl+Alt+Break, always on."),
      builtInExtra: Hotkey.describe("Ctrl+Alt+U, always on."),
      alternate: t.nullable(Hotkey).describe("The user's one configurable hotkey; null when unset or the same as a permanent one."),
    }),
    "unstuck.reports": t.object({
      lastReportPath: t.string(),
      lastReportExists: t.boolean(),
      historyPath: t.string(),
      historyExists: t.boolean(),
    }),
  },
  events: {
    recoveryFinished: RecoveryResult,
    recoveryFailed: t.object({ message: t.string() }),
    hotkeyUnavailable: t.object({
      gesture: Gesture,
      permanent: t.boolean().describe("A permanent hotkey (retried) rather than the alternate one (pick another in Settings)."),
    }),
    startupFailed: t.object({ message: t.string().describe("The Start Menu shortcut could not be written.") }),
    notice: t.object({
      title: t.string(),
      text: t.string(),
      kind: t.enum(["info", "warning", "error"]),
    }).describe("Any other tray balloon the host raises (No report yet, Couldn't open the report, MindAttic Vault isn't installed, Alternate hotkey set/cleared)."),
  },
});
