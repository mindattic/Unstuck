import type { NotificationRequest } from "@mindattic/electron-bridge";
import type { EventOf, StateOf } from "@mindattic/electron-bridge/contract";
import type contract from "../../contract";

type Contract = typeof contract;

/** The tray command that opens last-run.txt (tray.ts). */
export const OPEN_LAST_REPORT = "show-last-report";

/**
 * A command nothing handles. Without a command, a click shows the app's window, which here is the Set Alternate Hotkey
 * modal; WPF's balloons did nothing on a click unless they opened the report.
 */
export const NO_ACTION = "dismiss-notice";

const notice = (title: string, body: string): NotificationRequest => ({ title, body, command: NO_ACTION });

/** A run's summary; a click opens the full report when there is one. */
export function recoveryFinished(result: EventOf<Contract, "recoveryFinished">): NotificationRequest {
  const title = result.check ? "Unstuck (check only)" : "Unstuck";
  return result.reportExists
    ? { title, body: `${result.summary}\nClick for the full report.`, command: OPEN_LAST_REPORT }
    : notice(title, result.summary);
}

export const recoveryFailed = ({ message }: EventOf<Contract, "recoveryFailed">) => notice("Unstuck failed", message);

export const startupFailed = ({ message }: EventOf<Contract, "startupFailed">) =>
  notice("Start Menu shortcut failed", message);

export const hostNotice = ({ title, text }: EventOf<Contract, "notice">) => notice(title, text);

/** Another app holds a hotkey: a permanent one keeps being retried, the user's own needs another pick. */
export function hotkeyUnavailable({ gesture, permanent }: EventOf<Contract, "hotkeyUnavailable">): NotificationRequest {
  return notice(
    "Hotkey unavailable",
    permanent
      ? `${gesture.display} is held by another app right now. Unstuck keeps trying and takes it as soon as it's free.`
      : `${gesture.display} is already used by another app. Pick another one in Settings.`,
  );
}

/**
 * The hotkeys another app already held when the page connected. The host takes them before that and events are not
 * replayed, so the first state stands in for the hotkeyUnavailable events the page missed.
 */
export function unavailableAtStart({
  builtIn,
  builtInExtra,
  alternate,
}: StateOf<Contract, "unstuck.hotkeys">): NotificationRequest[] {
  return [
    { hotkey: builtIn, permanent: true },
    { hotkey: builtInExtra, permanent: true },
    { hotkey: alternate, permanent: false },
  ].flatMap(({ hotkey, permanent }) =>
    hotkey && !hotkey.active ? [hotkeyUnavailable({ gesture: hotkey.gesture, permanent })] : [],
  );
}
