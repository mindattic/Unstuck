/** Options for `mindattic-electron` (build, dev, release); everything left out is the kit's default. */
export default {
  appName: "Unstuck",
  main: { bundle: [/^@mindattic\//] },
  builder: {
    appId: "com.mindattic.unstuck.electron",
    icon: "../../assets/logo.ico",
    config: {
      productName: "Unstuck",
      executableName: "Unstuck.Electron",
      extraResources: [{ from: "../../assets/logo.ico", to: "logo.ico" }],
    },
  },
};
