import { useEffect } from "react";
import { usePlatform } from "@mindattic/electron-react";
import { host } from "./host";
import { RUNS, trayMenu, trayToolTip } from "./tray";

/** The app's real UI: keeps the tray's menu and tooltip on the host's state and runs what is clicked. Draws nothing. */
export function TrayMenu() {
  const { menus, window: appWindow } = usePlatform();
  const recovery = host.useHostState("unstuck.recovery");
  const hotkeys = host.useHostState("unstuck.hotkeys");
  const reports = host.useHostState("unstuck.reports");
  const { call: run } = host.useHostCall("unstuck.recovery.run");
  const { call: openReport } = host.useHostCall("unstuck.reports.open");
  const { call: openSettings } = host.useHostCall("unstuck.settings.open");
  const { call: clearAlternate } = host.useHostCall("unstuck.hotkeys.clearAlternate");

  useEffect(() => {
    const state = { recovery, hotkeys, reports };
    menus?.setMenus({ trayMenu: trayMenu(state), trayToolTip: trayToolTip(state) }).catch((error: unknown) => {
      console.error("The tray menu could not be updated.", error);
    });
  }, [menus, recovery, hotkeys, reports]);

  useEffect(
    () =>
      menus?.onMenuCommand(({ id }) => {
        const options = RUNS[id];
        if (options) void run(options);
        else if (id === "show-last-report") void openReport({ which: "last" });
        else if (id === "show-history") void openReport({ which: "history" });
        else if (id === "settings") void openSettings({});
        else if (id === "set-alternate-hotkey") void appWindow?.show?.({ center: true });
        else if (id === "clear-alternate-hotkey") void clearAlternate({});
      }),
    [menus, appWindow, run, openReport, openSettings, clearAlternate],
  );

  return null;
}
