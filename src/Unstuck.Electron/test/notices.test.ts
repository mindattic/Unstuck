// Host events to notifications (UNS-T85). Run only when the owner asks (golden rule): npm test.
import assert from "node:assert/strict";
import { test } from "node:test";
import {
  hostNotice,
  hotkeyUnavailable,
  NO_ACTION,
  OPEN_LAST_REPORT,
  recoveryFailed,
  recoveryFinished,
  startupFailed,
  unavailableAtStart,
} from "../src/renderer/notices.ts";
import { trayMenu } from "../src/renderer/tray.ts";

const result = { summary: "Released 2 keys.", exitCode: 0, needsAttention: false, check: false, reportExists: true };
const hotkey = (display: string, active: boolean) => ({ gesture: { settings: display, display }, active });

test("a run's summary opens the report when there is one", () => {
  assert.deepEqual(recoveryFinished(result), {
    title: "Unstuck",
    body: "Released 2 keys.\nClick for the full report.",
    command: OPEN_LAST_REPORT,
  });
  assert.deepEqual(recoveryFinished({ ...result, check: true, reportExists: false }), {
    title: "Unstuck (check only)",
    body: "Released 2 keys.",
    command: NO_ACTION,
  });
});

test("the report command is the tray item's", () => {
  const menu = trayMenu({ recovery: undefined, hotkeys: undefined, reports: undefined });
  assert.ok(menu.some((item) => item.id === OPEN_LAST_REPORT));
  assert.ok(!menu.some((item) => item.id === NO_ACTION));
});

test("no other notification shows the window on a click", () => {
  const gesture = { settings: "Control+Alt+U", display: "Ctrl+Alt+U" };
  const all = [
    recoveryFailed({ message: "x" }),
    startupFailed({ message: "x" }),
    hostNotice({ title: "No report yet", text: "x", kind: "info" }),
    hotkeyUnavailable({ gesture, permanent: true }),
    hotkeyUnavailable({ gesture, permanent: false }),
  ];
  assert.deepEqual(
    all.map((request) => request.title),
    ["Unstuck failed", "Start Menu shortcut failed", "No report yet", "Hotkey unavailable", "Hotkey unavailable"],
  );
  for (const request of all) assert.equal(request.command, NO_ACTION);
});

test("a failed run and a failed shortcut show the reason", () => {
  assert.deepEqual(recoveryFailed({ message: "Access denied." }), {
    title: "Unstuck failed",
    body: "Access denied.",
    command: NO_ACTION,
  });
  assert.deepEqual(startupFailed({ message: "Access denied." }), {
    title: "Start Menu shortcut failed",
    body: "Access denied.",
    command: NO_ACTION,
  });
});

test("the host's own balloons keep their title and text", () => {
  // Their texts are the UiHost's (AppMethods.cs), covered by tests/Unstuck.UiHost.Tests.
  for (const [title, text, kind] of [
    ["No report yet", "Nothing has been saved to last-run.txt yet.", "info"],
    ["Couldn't open the report", "Access denied.", "warning"],
    ["MindAttic Vault isn't installed", "Install MindAttic Vault to edit these settings.", "info"],
    ["Alternate hotkey set", "Ctrl+Shift+F12 now runs recovery too.", "info"],
    ["Alternate hotkey cleared", "Ctrl+Alt+Break and Ctrl+Alt+U still run recovery.", "info"],
  ] as const)
    assert.deepEqual(hostNotice({ title, text, kind }), { title, body: text, command: NO_ACTION });
});

test("hotkeys already taken at start are reported, each with its own advice", () => {
  const taken = unavailableAtStart({
    builtIn: hotkey("Ctrl+Alt+Break", false),
    builtInExtra: hotkey("Ctrl+Alt+U", true),
    alternate: hotkey("Ctrl+Shift+F12", false),
  });
  assert.equal(taken.length, 2);
  assert.match(taken[0]?.body ?? "", /^Ctrl\+Alt\+Break is held .* keeps trying/);
  assert.match(taken[1]?.body ?? "", /^Ctrl\+Shift\+F12 is already used .* Settings\.$/);
});
