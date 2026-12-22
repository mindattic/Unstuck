import { join } from "node:path";
import { createApp } from "@mindattic/electron-main";
import { app } from "electron";

/** The logo, copied beside the asar by mindattic-electron.config.js. */
const icon = app.isPackaged ? join(process.resourcesPath, "logo.ico") : join(app.getAppPath(), "../../assets/logo.ico");

void createApp({
  name: "unstuck",
  title: "Unstuck",
  protocol: "unstuck",
  bridgeRole: "electron",
  // A tray app: the only window is the Set Alternate Hotkey modal, hidden until the page shows it.
  window: {
    title: "Set Alternate Hotkey",
    width: 380,
    height: 180,
    minWidth: 380,
    minHeight: 180,
    show: false,
    hideOnClose: true,
    resizable: false,
    center: true,
    alwaysOnTop: true,
    skipTaskbar: true,
  },
  // Until the page sends the real menu (src/renderer/tray.ts), the icon can only be told to exit.
  menus: {
    tray: { icon, toolTip: "Unstuck", doubleClick: "run-unstuck-now", menu: [{ label: "Exit", role: "quit" }] },
  },
  backend: {
    appName: "Unstuck",
    devPath: "../Unstuck.UiHost/bin/Debug/net10.0-windows/Unstuck.UiHost.exe",
    // The Start Menu shortcut's target (StartupService); a dev run must not repoint it at node_modules' electron.exe.
    env: app.isPackaged ? { UNSTUCK_APP_EXE: process.execPath } : {},
  },
});
