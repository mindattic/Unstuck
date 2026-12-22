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

KeyImporter.ImportAppScopedFor(SettingsService.AppId);

// No IdleExitAfter: the host stays as long as the tray does (docs/ELECTRON-PORT.md). It logs to MindAttic.Log as "Unstuck".
// A tour (MINDATTIC_TOUR=1) shows the app and changes nothing on the machine.
var tour = Environment.GetEnvironmentVariable("MINDATTIC_TOUR") == "1";
var appExe = Environment.GetEnvironmentVariable(StartupOptions.AppExeVariable);

var builder = WebApplication.CreateBuilder(args);
builder.AddElectronHost(host =>
{
    host.AppName = "Unstuck";
    host.SingleInstance = true;
});
builder.AddUnstuck(
    new UnstuckRunner(ScriptLocator.Find(AppContext.BaseDirectory)),
    new ReportFiles(UnstuckRunner.LastReportPath, UnstuckRunner.HistoryPath),
    new WindowsDesktop(),
    () => new Win32HotkeyRegistrar(),
    new HotkeyPolicy(Register: !tour),
    new StartupOptions(tour || string.IsNullOrEmpty(appExe) ? null : appExe, StartupRegistrar.Apply));

var app = builder.Build();
app.MapElectronHost();
app.Run();
