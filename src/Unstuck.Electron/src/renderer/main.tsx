import "@mindattic/electron-react/styles.css";
import "@mindattic/electron-shell/styles.css";
import { createBridge } from "@mindattic/electron-react";
import { defineApp, ShellRoot } from "@mindattic/electron-shell";
import { createRoot } from "react-dom/client";
import contract from "../../contract";
import { NoticeHost } from "./NoticeHost";
import { HotkeyCapturePage } from "./pages/HotkeyCapturePage";
import { TrayMenu } from "./TrayMenu";

const app = defineApp({ name: "Unstuck" });
const root = document.querySelector("#root");
if (!root) throw new Error("index.html has no #root.");

// The one window is a small modal, so the page fills it: no AppFrame (title bar, sidebar, status bar).
createRoot(root).render(
  <ShellRoot app={app} bridge={createBridge({ role: "electron" })} contract={contract}>
    <TrayMenu />
    <NoticeHost />
    <HotkeyCapturePage />
  </ShellRoot>,
);
