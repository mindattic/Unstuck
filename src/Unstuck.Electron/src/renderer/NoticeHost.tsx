import { useEffect, useRef } from "react";
import type { NotificationRequest } from "@mindattic/electron-bridge";
import { host } from "./host";
import {
  hostNotice,
  hotkeyUnavailable,
  recoveryFailed,
  recoveryFinished,
  startupFailed,
  unavailableAtStart,
} from "./notices";

// The kit's ShellApi.notify carries no command, so this calls the preload's.
function show(request: NotificationRequest): void {
  window.mindattic?.desktop.notify(request).catch((error: unknown) => {
    console.error(`The notification "${request.title}" could not be shown.`, error);
  });
}

/** Raises the WPF tray's balloons as native notifications. Their clicks are TrayMenu's commands. Draws nothing. */
export function NoticeHost() {
  const hotkeys = host.useHostState("unstuck.hotkeys");
  const started = useRef(false);

  host.useHostEvent("recoveryFinished", (result) => {
    show(recoveryFinished(result));
  });
  host.useHostEvent("recoveryFailed", (failure) => {
    show(recoveryFailed(failure));
  });
  host.useHostEvent("hotkeyUnavailable", (hotkey) => {
    show(hotkeyUnavailable(hotkey));
  });
  host.useHostEvent("startupFailed", (failure) => {
    show(startupFailed(failure));
  });
  host.useHostEvent("notice", (notice) => {
    show(hostNotice(notice));
  });

  useEffect(() => {
    if (!hotkeys || started.current) return;
    started.current = true;
    // A tour takes no hotkeys, so there none is held by another app.
    void window.mindattic?.desktop.launchInfo().then(({ tour }) => {
      if (!tour) unavailableAtStart(hotkeys).forEach(show);
    });
  }, [hotkeys]);

  return null;
}
