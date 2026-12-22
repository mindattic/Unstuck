import type { MenuItemModel } from "@mindattic/electron-bridge";
import type { ParamsOf, StateOf } from "@mindattic/electron-bridge/contract";
import type contract from "../../contract";

type Contract = typeof contract;

/** The host state the tray shows; a part is undefined until the host has sent it. */
export interface TrayState {
  readonly recovery: StateOf<Contract, "unstuck.recovery"> | undefined;
  readonly hotkeys: StateOf<Contract, "unstuck.hotkeys"> | undefined;
  readonly reports: StateOf<Contract, "unstuck.reports"> | undefined;
}

/** What the item, and a double-click on the icon, sends; Main's first tray model names it too. */
export const RUN_NOW = "run-unstuck-now";

/** NotifyIcon's longest tooltip. */
const MAX_TOOLTIP = 127;

const PLAIN = { check: false, explorer: false, hooks: false, overlays: false };

/** The items that start a recovery, by id, and the options each runs with. */
export const RUNS: Readonly<Partial<Record<string, ParamsOf<Contract, "unstuck.recovery.run">>>> = {
  [RUN_NOW]: PLAIN,
  "check-only": { ...PLAIN, check: true },
  "restart-explorer": { ...PLAIN, explorer: true },
  "restart-powertoys": { ...PLAIN, hooks: true },
  "close-overlay-apps": { ...PLAIN, overlays: true },
  everything: { check: false, explorer: true, hooks: true, overlays: true },
};

/** "Ctrl+Alt+Break or Ctrl+Alt+U", plus the user's own; a permanent one another app holds says it is waiting. */
function chords({ hotkeys }: TrayState): string | undefined {
  if (!hotkeys) return undefined;
  const permanent = [hotkeys.builtIn, hotkeys.builtInExtra].map(
    ({ gesture, active }) => gesture.display + (active ? "" : " (waiting - in use by another app)"),
  );
  return [...permanent, ...(hotkeys.alternate ? [hotkeys.alternate.gesture.display] : [])].join(" or ");
}

/** The tray menu, item for item the WPF tray's (docs/ELECTRON-PORT.md "Tray"). */
export function trayMenu(state: TrayState): MenuItemModel[] {
  const { recovery, hotkeys, reports } = state;
  const canRun = recovery !== undefined && !recovery.running;
  const connected = recovery !== undefined;
  const separator: MenuItemModel = { type: "separator" };
  return [
    { id: "hotkey", label: `Hotkey: ${chords(state) ?? "connecting..."}`, enabled: false },
    separator,
    { id: RUN_NOW, label: "Run Unstuck Now", enabled: canRun },
    {
      label: "Run With",
      enabled: canRun,
      submenu: [
        { id: "check-only", label: "Check Only (change nothing)" },
        separator,
        { id: "restart-explorer", label: "Restart Explorer" },
        { id: "restart-powertoys", label: "Restart PowerToys (mouse hooks)" },
        { id: "close-overlay-apps", label: "Close Overlay Apps" },
        separator,
        { id: "everything", label: "Everything" },
      ],
    },
    separator,
    { id: "show-last-report", label: "Show Last Report", enabled: reports?.lastReportExists ?? false },
    { id: "show-history", label: "Show History", enabled: reports?.historyExists ?? false },
    { id: "settings", label: "Settings...", enabled: connected },
    separator,
    { id: "set-alternate-hotkey", label: "Set Alternate Hotkey...", enabled: connected },
    { id: "clear-alternate-hotkey", label: "Clear Alternate Hotkey", enabled: !!hotkeys?.alternate },
    separator,
    { label: "Exit", role: "quit" },
  ];
}

export function trayToolTip(state: TrayState): string {
  const hotkeys = chords(state);
  const text = state.recovery?.running
    ? "Unstuck - running recovery..."
    : hotkeys === undefined
      ? "Unstuck"
      : `Unstuck - ${hotkeys} runs recovery`;
  return text.slice(0, MAX_TOOLTIP);
}
