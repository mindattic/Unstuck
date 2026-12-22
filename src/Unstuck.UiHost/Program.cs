using MindAttic.Components.Electron.Host;
using MindAttic.Vault.Credentials;
using MindAttic.Vault.Settings.Manifest;
using Unstuck.Core.Hotkeys;
using Unstuck.Core.Recovery;
using Unstuck.Core.Settings;
using Unstuck.Core.Startup;
using Unstuck.UiHost;

// The deploy step's switch: seeds settings.json, writes the manifest MindAttic Vault shows, and exits without serving.
if (SettingsManifestCommand.TryRun<TaskbarSettings>(args)) return;

if (!Tour.IsOn) KeyImporter.ImportAppScopedFor(SettingsService.AppId);

// No IdleExitAfter: the host stays as long as the tray does (docs/ELECTRON-PORT.md). It logs to MindAttic.Log as "Unstuck".
var builder = WebApplication.CreateBuilder(args);
builder.AddElectronHost(host =>
{
    host.AppName = "Unstuck";
    host.SingleInstance = true;
});
if (Tour.IsOn) builder.AddUnstuckTour(Tour.DefaultFolder);
else
{
    var appExe = Environment.GetEnvironmentVariable(StartupOptions.AppExeVariable);
    builder.AddUnstuck(
        new UnstuckRunner(ScriptLocator.Find(AppContext.BaseDirectory)),
        new ReportFiles(UnstuckRunner.LastReportPath, UnstuckRunner.HistoryPath),
        new WindowsDesktop(),
        () => new Win32HotkeyRegistrar(),
        new HotkeyPolicy(Register: true),
        new StartupOptions(string.IsNullOrEmpty(appExe) ? null : appExe, StartupRegistrar.Apply));
}

var app = builder.Build();
app.MapElectronHost();
app.Run();
