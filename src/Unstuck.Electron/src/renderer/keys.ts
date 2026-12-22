export type Modifier = "control" | "alt" | "shift" | "windows";

/** The parts of a KeyboardEvent a chord is read from. */
export interface KeyPress {
  readonly keyCode: number;
  readonly ctrlKey: boolean;
  readonly altKey: boolean;
  readonly shiftKey: boolean;
  readonly metaKey: boolean;
}

/**
 * DOM keyCode to the WPF Key name contract.ts sends (Unstuck.Core's VirtualKeys). In Chromium on Windows a keyCode is
 * the Win32 virtual-key code, so a letter follows the keyboard layout as it did in WPF. Digits, letters, the number
 * pad and F1-F24 are ranges in keyName. The modifier keys are left out: alone they are not a chord.
 */
const NAMES: Readonly<Partial<Record<number, string>>> = {
  3: "Cancel",
  8: "Back",
  9: "Tab",
  12: "Clear",
  13: "Return",
  19: "Pause",
  20: "Capital",
  27: "Escape",
  32: "Space",
  33: "PageUp",
  34: "Next",
  35: "End",
  36: "Home",
  37: "Left",
  38: "Up",
  39: "Right",
  40: "Down",
  44: "Snapshot",
  45: "Insert",
  46: "Delete",
  47: "Help",
  93: "Apps",
  95: "Sleep",
  106: "Multiply",
  107: "Add",
  108: "Separator",
  109: "Subtract",
  110: "Decimal",
  111: "Divide",
  144: "NumLock",
  145: "Scroll",
  166: "BrowserBack",
  167: "BrowserForward",
  168: "BrowserRefresh",
  169: "BrowserStop",
  170: "BrowserSearch",
  171: "BrowserFavorites",
  172: "BrowserHome",
  173: "VolumeMute",
  174: "VolumeDown",
  175: "VolumeUp",
  176: "MediaNextTrack",
  177: "MediaPreviousTrack",
  178: "MediaStop",
  179: "MediaPlayPause",
  180: "LaunchMail",
  181: "SelectMedia",
  182: "LaunchApplication1",
  183: "LaunchApplication2",
  186: "Oem1",
  187: "OemPlus",
  188: "OemComma",
  189: "OemMinus",
  190: "OemPeriod",
  191: "OemQuestion",
  192: "Oem3",
  219: "OemOpenBrackets",
  220: "Oem5",
  221: "Oem6",
  222: "OemQuotes",
  223: "Oem8",
  226: "OemBackslash",
};

/** The WPF Key name of a DOM keyCode, or undefined for a modifier or a key a hotkey can't use. */
export function keyName(keyCode: number): string | undefined {
  if (keyCode >= 48 && keyCode <= 57) return `D${String(keyCode - 48)}`;
  if (keyCode >= 65 && keyCode <= 90) return String.fromCharCode(keyCode);
  if (keyCode >= 96 && keyCode <= 105) return `NumPad${String(keyCode - 96)}`;
  if (keyCode >= 112 && keyCode <= 135) return `F${String(keyCode - 111)}`;
  return NAMES[keyCode];
}

/** The chord of a key press, or undefined while only modifiers are down. */
export function chordOf(press: KeyPress): { modifiers: Modifier[]; key: string } | undefined {
  const key = keyName(press.keyCode);
  if (key === undefined) return undefined;
  const modifiers: Modifier[] = [];
  if (press.ctrlKey) modifiers.push("control");
  if (press.altKey) modifiers.push("alt");
  if (press.shiftKey) modifiers.push("shift");
  if (press.metaKey) modifiers.push("windows");
  return { modifiers, key };
}
