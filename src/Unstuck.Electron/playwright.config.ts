import { defineConfig } from "@playwright/test";

/** npm run test:e2e: the built app in --tour mode. Build the UiHost (Debug) first. Run only when the owner asks. */
export default defineConfig({
  testDir: "e2e",
  globalSetup: "./e2e/setup.ts",
  // The backend is single-instance.
  workers: 1,
  timeout: 90_000,
  expect: { timeout: 15_000 },
  reporter: "list",
  outputDir: "artifacts/e2e",
});
