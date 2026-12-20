import { EmptyState } from "@mindattic/electron-react";
import { host } from "../host";

export function HomePage() {
  const hotkeys = host.useHostState("unstuck.hotkeys");
  const chords = hotkeys
    ? [hotkeys.builtIn, hotkeys.builtInExtra, hotkeys.alternate].flatMap((hotkey) => (hotkey ? [hotkey.gesture.display] : []))
    : [];
  return (
    <EmptyState
      title="Unstuck"
      description={chords.length ? `${chords.join(" or ")} runs recovery` : "Connecting to the backend..."}
    />
  );
}
