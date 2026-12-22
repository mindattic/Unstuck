using MindAttic.Components.Electron.Host;
using Unstuck.Contract;
using Unstuck.Core.Recovery;
using RecoveryResult = Unstuck.Contract.RecoveryResult;

namespace Unstuck.UiHost;

/// <summary>Runs the recovery in the background for the tray and the hotkeys, one at a time, and keeps the
/// unstuck.recovery state: running, and the last result. event.recoveryFinished or event.recoveryFailed ends a run.</summary>
public sealed class RecoveryService(
    IRecoveryRunner runner,
    ReportFiles reports,
    IElectronState state,
    IElectronEvents events,
    ILogger<RecoveryService> logger) : IHostedService
{
    private readonly Lock gate = new();
    private bool running;
    private RecoveryResult? lastResult;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        lock (gate) Publish();
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    /// <summary>Starts a run; false while one is going or within the runner's cooldown.</summary>
    public bool TryStart(RecoveryOptions options)
    {
        lock (gate)
        {
            if (running) return false;
            var run = runner.RunAsync(options);
            if (run is { IsCompletedSuccessfully: true, Result: null }) return false;
            running = true;
            Publish();
            _ = FinishAsync(run, options);
            return true;
        }
    }

    private async Task FinishAsync(Task<Core.Recovery.RecoveryResult?> run, RecoveryOptions options)
    {
        RecoveryResult? result = null;
        string? failure = null;
        try
        {
            // Yielding first keeps a run that is already over from publishing its end while TryStart holds the gate.
            await Task.Yield();
            if (await run is { } finished)
                result = new RecoveryResult(finished.Summary, finished.ExitCode, finished.NeedsAttention,
                    options.HasFlag(RecoveryOptions.Check), File.Exists(reports.LastReport));
        }
        catch (Exception ex)
        {
            // Whatever went wrong, the run is over: without this the tray would say "running" until a restart.
            logger.LogError(ex, "The recovery failed.");
            failure = ex.Message;
        }

        lock (gate)
        {
            running = false;
            lastResult = result ?? lastResult;
            Publish();
        }
        if (failure is not null) events.Publish(UnstuckEventNames.RecoveryFailed, new RecoveryFailedEvent(failure));
        if (result is null) return;
        logger.LogInformation("Recovery ({Options}) ended with {ExitCode}: {Summary}", options, result.ExitCode, result.Summary);
        events.Publish(UnstuckEventNames.RecoveryFinished, result);
    }

    private void Publish() => state.Set(UnstuckStatePaths.Recovery, new UnstuckRecoveryState(running, lastResult));
}
