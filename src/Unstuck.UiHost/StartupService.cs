using System.Runtime.InteropServices;
using MindAttic.Components.Electron.Host;
using Unstuck.Contract;

namespace Unstuck.UiHost;

/// <summary>The app the Start Menu shortcut opens, and what points it there (StartupRegistrar.Apply).</summary>
/// <param name="AppExe">Unstuck.Electron.exe's path from Main; null in dev and on a tour, where nothing is touched.</param>
public sealed record StartupOptions(string? AppExe, Action<string> Apply)
{
    /// <summary>The variable src/Unstuck.Electron/src/main/index.ts passes its own exe path in.</summary>
    public const string AppExeVariable = "UNSTUCK_APP_EXE";
}

/// <summary>
/// Keeps the Start Menu shortcut on the Electron app and removes the legacy logon task, once per host start. It waits
/// for the page's first session, because events aren't replayed: a failure raised earlier would be shown to nobody.
/// </summary>
public sealed class StartupService(
    StartupOptions options,
    HostSessions sessions,
    IElectronEvents events,
    ILogger<StartupService> logger) : IHostedService
{
    /// <summary>The client name of the main process's own short connections, which show nothing.</summary>
    private const string MainProcessClient = "electron-main";

    private int started;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        if (options.AppExe is not null) sessions.SessionsChanged += OnSessionsChanged;
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        sessions.SessionsChanged -= OnSessionsChanged;
        return Task.CompletedTask;
    }

    private void OnSessionsChanged(object? sender, HostSessionsChangedEventArgs change)
    {
        if (!change.Opened || change.Session.Client == MainProcessClient) return;
        if (Interlocked.Exchange(ref started, 1) == 0) _ = Task.Run(Apply);
    }

    private void Apply()
    {
        try { options.Apply(options.AppExe!); }
        catch (Exception ex) when (ex is InvalidOperationException or IOException or UnauthorizedAccessException or COMException)
        {
            logger.LogWarning(ex, "The Start Menu shortcut could not be written.");
            events.Publish(UnstuckEventNames.StartupFailed, new StartupFailedEvent(ex.Message));
        }
    }
}
