// The tray menu and tooltip from the host's state (UNS-T84). Run only when the owner asks (golden rule): npm test.
import assert from "node:assert/strict";
import { test } from "node:test";
import type { MenuItemModel } from "@mindattic/electron-bridge";
import { RUNS, trayMenu, trayToolTip, type TrayState } from "../src/renderer/tray.ts";

const hotkey = (display: string, active = true) => ({ gesture: { settings: display, display }, active });
const idle: TrayState = {
  recovery: { running: false, lastResult: null },
  hotkeys: { builtIn: hotkey("Ctrl+Alt+Break"), builtInExtra: hotkey("Ctrl+Alt+U"), alternate: null },
  reports: { lastReportPath: "last-run.txt", lastReportExists: true, historyPath: "history.log", historyExists: false },
};
const labels = (items: readonly MenuItemModel[]) => items.map((item) => item.label ?? "-");
const enabled = (state: TrayState, label: string) => trayMenu(state).find((item) => item.label === label)?.enabled;

test("every WPF item is there, in order", () => {
  const menu = trayMenu(idle);
  assert.deepEqual(labels(menu), [
    "Hotkey: Ctrl+Alt+Break or Ctrl+Alt+U",
    "-",
    "Run Unstuck Now",
    "Run With",
    "-",
    "Show Last Report",
    "Show History",
    "Settings...",
    "-",
    "Set Alternate Hotkey...",
    "Clear Alternate Hotkey",
    "-",
    "Exit",
  ]);
  assert.deepEqual(labels(menu.find((item) => item.label === "Run With")?.submenu ?? []), [
    "Check Only (change nothing)",
    "-",
    "Restart Explorer",
    "Restart PowerToys (mouse hooks)",
    "Close Overlay Apps",
    "-",
    "Everything",
  ]);
});

test("every run item has its options", () => {
  const menu = trayMenu(idle);
  const items = [...menu, ...menu.flatMap((item) => item.submenu ?? [])];
  for (const id of Object.keys(RUNS))
    assert.ok(
      items.some((item) => item.id === id),
      id,
    );
  assert.deepEqual(RUNS.everything, { check: false, explorer: true, hooks: true, overlays: true });
});

test("a run disables the run items and changes the tooltip", () => {
  const running: TrayState = { ...idle, recovery: { running: true, lastResult: null } };
  assert.equal(enabled(idle, "Run Unstuck Now"), true);
  assert.equal(enabled(running, "Run Unstuck Now"), false);
  assert.equal(enabled(running, "Run With"), false);
  assert.equal(trayToolTip(running), "Unstuck - running recovery...");
  assert.equal(trayToolTip(idle), "Unstuck - Ctrl+Alt+Break or Ctrl+Alt+U runs recovery");
});

test("reports and Clear follow the state", () => {
  assert.equal(enabled(idle, "Show Last Report"), true);
  assert.equal(enabled(idle, "Show History"), false);
  assert.equal(enabled(idle, "Clear Alternate Hotkey"), false);
});

test("a held permanent hotkey says it is waiting, and the tooltip is cut to 127 characters", () => {
  const state: TrayState = {
    ...idle,
    hotkeys: {
      builtIn: hotkey("Ctrl+Alt+Break", false),
      builtInExtra: hotkey("Ctrl+Alt+U", false),
      alternate: hotkey("Ctrl+Shift+F12", false),
    },
  };
  assert.equal(
    trayMenu(state)[0]?.label,
    "Hotkey: Ctrl+Alt+Break (waiting - in use by another app) or Ctrl+Alt+U (waiting - in use by another app) or Ctrl+Shift+F12",
  );
  assert.equal(trayToolTip(state).length, 127);
  assert.equal(enabled(state, "Clear Alternate Hotkey"), true);
});

test("before the host answers, only Exit works", () => {
  const items = trayMenu({ recovery: undefined, hotkeys: undefined, reports: undefined });
  assert.deepEqual(labels(items.filter((item) => item.type !== "separator" && item.enabled !== false)), ["Exit"]);
});
