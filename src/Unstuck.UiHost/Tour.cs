using MindAttic.Components.Electron.Host;
using MindAttic.Vault.Settings;
using Unstuck.Contract;
using Unstuck.Core.Hotkeys;
using Unstuck.Core.Recovery;
using Unstuck.Core.Settings;
using RecoveryResult = Unstuck.Core.Recovery.RecoveryResult;

namespace Unstuck.UiHost;

/// <summary>
/// The app as <c>Unstuck.Electron.exe --tour</c> shows it (Main passes MINDATTIC_TOUR=1): every call answers, and nothing
/// on the machine changes. The recovery is canned, no hotkey is taken, no shortcut is written, and the reports and
/// settings are demo files in a temp folder.
/// </summary>
public static class Tour
{
    public static bool IsOn => Environment.GetEnvironmentVariable("MINDATTIC_TOUR") == "1";

    public static string DefaultFolder => Path.Combine(Path.GetTempPath(), "MindAttic", "Unstuck.Tour");

    /// <summary>AddUnstuck with the tour's stand-ins, over demo files written afresh in <paramref name="folder"/>.</summary>
    public static WebApplicationBuilder AddUnstuckTour(this WebApplicationBuilder builder, string folder)
    {
        var reports = new ReportFiles(Path.Combine(folder, "last-run.txt"), Path.Combine(folder, "history.log"));
        Directory.CreateDirectory(folder);
        File.WriteAllText(reports.LastReport, TourRunner.Report);
        File.WriteAllText(reports.History, TourRunner.Report);
        var store = new JsonSettingsStore<TaskbarSettings>(folder);
        store.Save(new TaskbarSettings());

        builder.AddUnstuck(
            new TourRunner(TimeSpan.FromSeconds(1.5)),
            reports,
            new WindowsDesktop(),
            () => throw new InvalidOperationException("A tour takes no hotkeys."),
            new HotkeyPolicy(Register: false),
            new StartupOptions(AppExe: null, _ => { }));
        // The last registration of a service is the one used.
        builder.Services.AddSingleton<IDesktop, TourDesktop>();
        builder.Services.AddSingleton(_ => new SettingsService(store));
        return builder;
    }
}

/// <summary>A recovery that waits a moment and reports success without starting unstuck.ps1.</summary>
public sealed class TourRunner(TimeSpan duration) : IRecoveryRunner
{
    public const string Summary = "Tour: released the mouse capture and modifier keys. Nothing was changed.";

    public const string Report = """
        Unstuck run (tour)

        This is demo text. A tour runs no recovery and changes nothing.

        Keys held before: none
        Keys still held:  none
        Actions:
          released stuck mouse capture/buttons and modifier keys
        """;

    public async Task<RecoveryResult?> RunAsync(RecoveryOptions options = RecoveryOptions.None)
    {
        await Task.Delay(duration);
        return new RecoveryResult(Summary, Report, ExitCode: 0);
    }
}

/// <summary>Opens the demo reports; Settings only says what it would have opened.</summary>
public sealed class TourDesktop(IElectronEvents events) : IDesktop
{
    private readonly WindowsDesktop desktop = new();

    public void OpenReport(string path) => desktop.OpenReport(path);

    public bool OpenVaultSettings()
    {
        events.Publish(UnstuckEventNames.Notice,
            new NoticeEvent("Settings", "In a tour, MindAttic Vault isn't opened.", NoticeEventKind.Info));
        return true;
    }
}
