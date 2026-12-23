import { execFileSync } from "node:child_process";

/** One backend serves a user at a time, and a running tray app's holds the owner's recovery hotkeys: never close it here. */
export default function setup(): void {
  const running = execFileSync("tasklist", ["/fo", "csv", "/nh"], { encoding: "utf8" });
  if (/^"unstuck\.uihost\.exe"/im.test(running))
    throw new Error("Unstuck is running. Exit it from its tray icon first: these tests start their own backend.");
}
