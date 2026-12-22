// DOM key presses to WPF key names (UNS-T82). Run only when the owner asks (golden rule): npm test.
import assert from "node:assert/strict";
import { test } from "node:test";
import { chordOf, keyName } from "../src/renderer/keys.ts";

const press = (
  keyCode: number,
  held: Partial<Record<"ctrlKey" | "altKey" | "shiftKey" | "metaKey", boolean>> = {},
) => ({
  keyCode,
  ctrlKey: false,
  altKey: false,
  shiftKey: false,
  metaKey: false,
  ...held,
});

test("keys get the names WPF gave them", () => {
  const expected: [number, string][] = [
    [48, "D0"],
    [57, "D9"],
    [65, "A"],
    [90, "Z"],
    [96, "NumPad0"],
    [105, "NumPad9"],
    [112, "F1"],
    [135, "F24"],
    [13, "Return"],
    [19, "Pause"],
    [34, "Next"],
    [179, "MediaPlayPause"],
    [186, "Oem1"],
  ];
  for (const [code, name] of expected) assert.equal(keyName(code), name);
});

test("modifiers alone are not a chord", () => {
  for (const code of [16, 17, 18, 91, 92]) assert.equal(chordOf(press(code, { ctrlKey: true })), undefined);
});

test("a chord lists its modifiers in display order", () => {
  assert.deepEqual(chordOf(press(85, { metaKey: true, shiftKey: true, altKey: true, ctrlKey: true })), {
    modifiers: ["control", "alt", "shift", "windows"],
    key: "U",
  });
  assert.deepEqual(chordOf(press(179)), { modifiers: [], key: "MediaPlayPause" });
});
