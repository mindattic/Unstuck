import type { MindatticApi } from "@mindattic/electron-bridge";

declare global {
  interface Window {
    /** The preload's API; absent when the page is opened in a browser. */
    readonly mindattic?: MindatticApi;
  }
}
