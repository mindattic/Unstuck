/** Options for `mindattic-electron` (build, dev, release); everything left out is the kit's default. */
export default {
  appName: "Unstuck",
  main: { bundle: [/^@mindattic\//] },
  builder: {
    appId: "com.mindattic.unstuck.electron",
    config: { productName: "Unstuck", executableName: "Unstuck.Electron" },
  },
};
