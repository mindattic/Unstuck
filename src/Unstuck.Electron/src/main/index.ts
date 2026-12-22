import { createApp } from "@mindattic/electron-main";
import { app } from "electron";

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
  backend: {
    appName: "Unstuck",
    devPath: "../Unstuck.UiHost/bin/Debug/net10.0-windows/Unstuck.UiHost.exe",
    // The Start Menu shortcut's target (StartupService); a dev run must not repoint it at node_modules' electron.exe.
    env: app.isPackaged ? { UNSTUCK_APP_EXE: process.execPath } : {},
  },
});
