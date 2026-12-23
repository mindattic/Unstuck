// The tray menu and tooltip from the host's state (UNS-T84). Run only when the owner asks (golden rule): npm test.
import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import { test } from "node:test";
import type { MenuItemModel } from "@mindattic/electron-bridge";
import { RUN_NOW, RUNS, trayMenu, trayToolTip, type TrayState } from "../src/renderer/tray.ts";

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

test("every item has its command, and every run item its options", () => {
  const ids = (items: readonly MenuItemModel[]) =>
    items.flatMap(({ label, id }): [string | undefined, string][] => (id === undefined ? [] : [[label, id]]));
  const menu = trayMenu(idle);
  const runWith = ids(menu.find((item) => item.label === "Run With")?.submenu ?? []);
  assert.deepEqual(ids(menu.slice(1)), [
    ["Run Unstuck Now", RUN_NOW],
    ["Show Last Report", "show-last-report"],
    ["Show History", "show-history"],
    ["Settings...", "settings"],
    ["Set Alternate Hotkey...", "set-alternate-hotkey"],
    ["Clear Alternate Hotkey", "clear-alternate-hotkey"],
  ]);
  assert.equal(menu.at(-1)?.role, "quit");

  const options = (check: boolean, explorer: boolean, hooks: boolean, overlays: boolean) => ({
    check,
    explorer,
    hooks,
    overlays,
  });
  assert.deepEqual(RUNS[RUN_NOW], options(false, false, false, false));
  assert.deepEqual(
    runWith.map(([label, id]) => [label, RUNS[id]]),
    [
      ["Check Only (change nothing)", options(true, false, false, false)],
      ["Restart Explorer", options(false, true, false, false)],
      ["Restart PowerToys (mouse hooks)", options(false, false, true, false)],
      ["Close Overlay Apps", options(false, false, false, true)],
      ["Everything", options(false, true, true, true)],
    ],
  );
});

test("a double-click on the icon sends Run Unstuck Now", async () => {
  // Main names the command itself, before the page has sent its menu.
  const main = await readFile(new URL("../src/main/index.ts", import.meta.url), "utf8");
  assert.ok(main.includes(`doubleClick: "${RUN_NOW}"`));
});

test("a run disables the run items and changes the tooltip", () => {
  const running: TrayState = { ...idle, recovery: { running: true, lastResult: null } };
  assert.equal(enabled(idle, "Run Unstuck Now"), true);
  assert.equal(enabled(running, "Run Unstuck Now"), false);
  assert.equal(enabled(running, "Run With"), false);
  assert.equal(trayToolTip(running), "Unstuck - running recovery...");
  assert.equal(trayToolTip(idle), "Unstuck - Ctrl+Alt+Break or Ctrl+Alt+U runs recovery");
});

test("the label is grey, and Settings and Set Alternate Hotkey stay enabled during a run", () => {
  const running: TrayState = { ...idle, recovery: { running: true, lastResult: null } };
  assert.equal(trayMenu(idle)[0]?.enabled, false);
  for (const label of ["Settings...", "Set Alternate Hotkey...", "Show Last Report"])
    assert.equal(enabled(running, label), true, label);
  assert.notEqual(enabled(running, "Exit"), false);
});

test("reports and Clear follow the state", () => {
  assert.equal(enabled(idle, "Show Last Report"), true);
  assert.equal(enabled(idle, "Show History"), false);
  assert.equal(enabled(idle, "Clear Alternate Hotkey"), false);
  const none = {
    ...idle,
    reports: { lastReportPath: "", lastReportExists: false, historyPath: "", historyExists: true },
  };
  assert.equal(enabled(none, "Show Last Report"), false);
  assert.equal(enabled(none, "Show History"), true);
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
