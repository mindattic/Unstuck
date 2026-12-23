// Set Alternate Hotkey... in the built app over the real backend, as a tour, so no hotkey is taken and the settings are
// demo files (UNS-T89). Run only when the owner asks (golden rule): npm run test:e2e.
import { mkdir } from "node:fs/promises";
import { join, resolve } from "node:path";
import type { DesktopChannel } from "@mindattic/electron-bridge/main";
import type { StateOf } from "@mindattic/electron-bridge/contract";
import {
  createAppFolders,
  expect,
  hostState,
  removeAppFolders,
  test as base,
  waitForConnection,
} from "@mindattic/electron-testing/playwright";
import type { ElectronApplication, Page } from "@playwright/test";
import type contract from "../contract";

/** Main's channel for a menu click. Only its type is imported: that module needs a running Electron. */
const MENU_COMMAND: (typeof DesktopChannel)["menuCommand"] = "mindattic:desktop:menuCommand";

type Hotkeys = StateOf<typeof contract, "unstuck.hotkeys">;

const test = base.extend({
  appPath: resolve(import.meta.dirname, ".."),
  electronLaunchOptions: { args: ["--tour"], timeoutMs: 60_000 },
  // .NET ignores LOCALAPPDATA and asks Windows, which goes by the profile. So the whole profile moves, and Main and the
  // backend agree on where the discovery file is.
  // eslint-disable-next-line no-empty-pattern -- Playwright reads a fixture's needs from this pattern.
  appFolders: async ({}, use) => {
    const made = await createAppFolders();
    const folders = { ...made, localAppData: join(made.root, "home", "AppData", "Local") };
    await mkdir(folders.localAppData, { recursive: true });
    await mkdir(join(made.root, "home", "AppData", "Roaming"), { recursive: true });
    try {
      await use(folders);
    } finally {
      await removeAppFolders(made);
    }
  },
  appEnv: async ({ appFolders }, use) => {
    await use({ USERPROFILE: join(appFolders.root, "home") });
  },
});

/** Sends a tray item's command as Main does on a click: a native tray menu can't be clicked from here. */
const clickTrayItem = (app: ElectronApplication, id: string) =>
  app.evaluate(
    ({ BrowserWindow }, { channel, id }) => {
      BrowserWindow.getAllWindows()[0]?.webContents.send(channel, { id, source: "tray" });
    },
    { channel: MENU_COMMAND, id },
  );

const isShown = (app: ElectronApplication) =>
  app.evaluate(({ BrowserWindow }) => BrowserWindow.getAllWindows()[0]?.isVisible() ?? false);

const alternate = async (window: Page) => (await hostState<Hotkeys>(window, "unstuck.hotkeys")).alternate;

async function openCapture(app: ElectronApplication, window: Page): Promise<void> {
  await clickTrayItem(app, "set-alternate-hotkey");
  await expect.poll(() => isShown(app)).toBe(true);
  // The page starts over when it becomes visible; a key pressed before that would be forgotten.
  await expect.poll(() => window.evaluate<string>("document.visibilityState")).toBe("visible");
  await expect(window.locator("#CapturedText")).toHaveText("...");
}

test.beforeEach(async ({ electronApp, window }) => {
  await waitForConnection(window, { timeoutMs: 60_000 });
  await expect(window.locator("#CapturedText")).toBeAttached();
  expect(await isShown(electronApp), "a tray app starts with no window").toBe(false);
  await openCapture(electronApp, window);
});

test("a chord is shown, Set saves it and hides the window, and Clear removes it", async ({ electronApp, window }) => {
  await expect(window.locator("#OkButton")).toBeDisabled();
  await window.keyboard.press("Control+Shift+F12");
  await expect(window.locator("#CapturedText")).toHaveText("Ctrl+Shift+F12");
  await expect(window.locator("#ErrorText")).toBeHidden();

  await window.locator("#OkButton").click();
  await expect.poll(() => isShown(electronApp)).toBe(false);
  await expect
    .poll(async () => (await alternate(window))?.gesture)
    .toEqual({ settings: "Control+Shift+F12", display: "Ctrl+Shift+F12" });

  await clickTrayItem(electronApp, "clear-alternate-hotkey");
  await expect.poll(() => alternate(window)).toBeNull();
});

test("a bare key and a permanent hotkey say why they can't be set", async ({ window }) => {
  await window.keyboard.press("u");
  await expect(window.locator("#CapturedText")).toHaveText("U");
  await expect(window.locator("#ErrorText")).toHaveText(
    "Needs at least one modifier (Ctrl/Alt/Shift/Win), unless it's a media or volume key.",
  );
  await expect(window.locator("#OkButton")).toBeDisabled();

  await window.keyboard.press("Control+Alt+U");
  await expect(window.locator("#ErrorText")).toHaveText("Ctrl+Alt+U is already a permanent hotkey - pick another.");
  await expect(window.locator("#OkButton")).toBeDisabled();
});

test("Escape hides the window without saving, and it starts over the next time", async ({ electronApp, window }) => {
  await window.keyboard.press("Control+Shift+F12");
  await expect(window.locator("#OkButton")).toBeEnabled();
  await window.keyboard.press("Escape");
  await expect.poll(() => isShown(electronApp)).toBe(false);
  expect(await alternate(window)).toBeNull();

  await openCapture(electronApp, window);
  await expect(window.locator("#OkButton")).toBeDisabled();
});
