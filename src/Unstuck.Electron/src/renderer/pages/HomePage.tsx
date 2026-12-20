import { useEffect } from "react";
import { EmptyState } from "@mindattic/electron-react";
import { host } from "../host";

/** The UiHost as one: the unstuck.hotkeys state path and a hotkey check answered by HotkeyGesture. */
export function HomePage() {
  const hotkeys = host.useHostState("unstuck.hotkeys");
  const validate = host.useHostCall("unstuck.hotkeys.validate");
  const connected = hotkeys !== undefined;

  useEffect(() => {
    if (!connected) return;
    void validate.call({ modifiers: ["control", "alt"], key: "U" });
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [connected]);

  if (!hotkeys) return <EmptyState title="Unstuck" description="Connecting to the backend..." />;

  const chords = [hotkeys.builtIn, hotkeys.builtInExtra, hotkeys.alternate].flatMap((hotkey) =>
    hotkey ? [hotkey.gesture.display] : [],
  );
  const check = validate.error
    ? `Hotkey check failed: ${validate.error.message}`
    : validate.data
      ? `Ctrl+Alt+U as the alternate: ${validate.data.error ?? "accepted"}`
      : "Checking Ctrl+Alt+U...";
  return <EmptyState title="Unstuck" description={`${chords.join(" or ")} runs recovery. ${check}`} />;
}
