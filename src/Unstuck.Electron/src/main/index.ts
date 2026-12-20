import { createApp } from "@mindattic/electron-main";

void createApp({
  name: "unstuck",
  title: "Unstuck",
  protocol: "unstuck",
  bridgeRole: "electron",
  window: { width: 380, height: 180, minWidth: 380, minHeight: 180 },
  backend: {
    appName: "Unstuck",
    devPath: "../Unstuck.UiHost/bin/Debug/net10.0-windows/Unstuck.UiHost.exe",
  },
});
