import kit from "@mindattic/electron-build/eslint";
import { defineConfig } from "eslint/config";

/** The kit's config; main, preload and the tests are type-checked with tsconfig.node.json, the renderer with tsconfig.json. */
export default defineConfig(
  kit,
  {
    files: ["test/**/*.ts"],
    rules: {
      "@typescript-eslint/no-floating-promises": [
        "error",
        { allowForKnownSafeCalls: [{ from: "package", name: "test", package: "node:test" }] },
      ],
    },
  },
  {
    files: ["src/main/**/*.ts", "src/preload/**/*.ts", "test/**/*.ts", "e2e/**/*.ts", "playwright.config.ts"],
    languageOptions: {
      parserOptions: { projectService: false, project: "./tsconfig.node.json", tsconfigRootDir: import.meta.dirname },
    },
  },
);
