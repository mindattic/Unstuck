using MindAttic.Components.Electron.Host;
using Unstuck.Contract;

namespace Unstuck.UiHost;

/// <summary>The files unstuck.ps1 saves its reports to.</summary>
public sealed record ReportFiles(string LastReport, string History);

/// <summary>Keeps the unstuck.reports state path (which reports exist, so which menu items are enabled) current by
/// watching their folder: a run from the /unstuck command or run.bat writes them too.</summary>
public sealed class ReportsStatePublisher(ReportFiles files, IElectronState state) : IHostedService, IDisposable
{
    private FileSystemWatcher? watcher;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        var folder = Path.GetDirectoryName(files.LastReport)!;
        Directory.CreateDirectory(folder);
        watcher = new FileSystemWatcher(folder) { NotifyFilter = NotifyFilters.FileName };
        watcher.Created += (_, _) => Publish();
        watcher.Deleted += (_, _) => Publish();
        watcher.Renamed += (_, _) => Publish();
        watcher.EnableRaisingEvents = true;
        Publish();
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public void Dispose() => watcher?.Dispose();

    private void Publish() => state.Set(UnstuckStatePaths.Reports, new UnstuckReportsState(
        files.LastReport, File.Exists(files.LastReport), files.History, File.Exists(files.History)));
}
