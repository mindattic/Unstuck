import { useCallback, useEffect, useRef, useState, type CSSProperties } from "react";
import { Button, usePlatform } from "@mindattic/electron-react";
import { host } from "../host";
import { chordOf } from "../keys";

/** What the page shows; `accepted` is the settings form of a chord Set may save. */
interface Capture {
  readonly display: string;
  readonly error?: string;
  readonly accepted?: string;
}

const WAITING: Capture = { display: "..." };
const NO_ANSWER = "Unstuck's backend didn't answer. Try again.";

/** Keys that, without Ctrl, Alt or Win, still move between and press the buttons: alone they are never a hotkey. */
const BUTTON_KEYS: ReadonlySet<string> = new Set(["Tab", "Return", "Space"]);

/** Tight enough that a two-line error fits the 380x180 window above the buttons. */
const page: CSSProperties = {
  position: "fixed",
  inset: 0,
  display: "flex",
  flexDirection: "column",
  gap: "var(--ma-space-2)",
  padding: "var(--ma-space-4) var(--ma-space-8)",
};
const captured: CSSProperties = {
  flex: 1,
  display: "grid",
  placeItems: "center",
  lineHeight: 1,
  fontSize: "var(--ma-text-stat)",
  fontWeight: "var(--ma-font-weight-semibold)",
};

/**
 * The Set Alternate Hotkey modal: shows the last chord pressed and whether HotkeyGesture accepts it. Set saves it;
 * Cancel and Esc don't. All three hide the window, and it starts over each time it is shown.
 */
export function HotkeyCapturePage() {
  const { window: appWindow } = usePlatform();
  const { call: validate } = host.useHostCall("unstuck.hotkeys.validate");
  const { call: setAlternate, loading: saving } = host.useHostCall("unstuck.hotkeys.setAlternate");
  const [capture, setCapture] = useState(WAITING);
  /** Counts presses and resets, so the answer about an earlier chord is dropped. */
  const latest = useRef(0);

  const reset = useCallback(() => {
    latest.current++;
    setCapture(WAITING);
  }, []);
  const hide = useCallback(() => {
    reset();
    void appWindow?.hide?.();
  }, [appWindow, reset]);

  useEffect(() => {
    const onKeyDown = (event: KeyboardEvent) => {
      const chord = chordOf(event);
      if (chord?.key === "Escape") {
        event.preventDefault();
        hide();
        return;
      }
      if (chord && BUTTON_KEYS.has(chord.key) && chord.modifiers.every((modifier) => modifier === "shift")) return;
      event.preventDefault();
      if (!chord || event.repeat) return;
      const press = ++latest.current;
      setCapture((shown) => ({ display: shown.display }));
      void validate(chord).then((answer) => {
        if (press !== latest.current) return;
        if (!answer) setCapture({ display: WAITING.display, error: NO_ANSWER });
        else if (!answer.gesture) setCapture({ display: WAITING.display, error: "That key can't be a hotkey." });
        else if (answer.error !== null) setCapture({ display: answer.gesture.display, error: answer.error });
        else setCapture({ display: answer.gesture.display, accepted: answer.gesture.settings });
      });
    };
    window.addEventListener("keydown", onKeyDown);
    document.addEventListener("visibilitychange", reset);
    return () => {
      window.removeEventListener("keydown", onKeyDown);
      document.removeEventListener("visibilitychange", reset);
    };
  }, [hide, reset, validate]);

  const save = async () => {
    if (capture.accepted === undefined) return;
    const press = latest.current;
    const answer = await setAlternate({ gesture: capture.accepted });
    if (press !== latest.current) return;
    if (answer?.ok) hide();
    else setCapture({ display: capture.display, error: answer ? "The hotkey wasn't saved. Try another." : NO_ANSWER });
  };

  return (
    <main style={page}>
      <div style={{ color: "var(--ma-muted)" }}>
        Press the new key combination for the alternate hotkey (Esc to cancel).
      </div>
      <div id="CapturedText" role="status" style={captured}>
        {capture.display}
      </div>
      <div id="ErrorText" role="alert" hidden={capture.error === undefined} style={{ color: "var(--ma-bad)" }}>
        {capture.error}
      </div>
      <div style={{ display: "flex", justifyContent: "flex-end", gap: "var(--ma-space-4)" }}>
        <Button
          id="OkButton"
          preset="MaPrimaryButton"
          disabled={capture.accepted === undefined}
          busy={saving}
          onClick={() => void save()}
        >
          Set
        </Button>
        <Button onClick={hide}>Cancel</Button>
      </div>
    </main>
  );
}
