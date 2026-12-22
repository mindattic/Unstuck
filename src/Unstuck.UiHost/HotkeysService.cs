using MindAttic.Components.Electron.Host;
using Unstuck.Contract;
using Unstuck.Core.Hotkeys;
using Unstuck.Core.Recovery;
using Unstuck.Core.Settings;

namespace Unstuck.UiHost;

/// <summary>Makes the hotkeys' registrar; a seam, so tests take no real system-wide hotkey.</summary>
public delegate IHotkeyRegistrar CreateHotkeyRegistrar();

/// <summary>Whether this host may take the global hotkeys. A tour (MINDATTIC_TOUR=1) shows them without taking them.</summary>
public sealed record HotkeyPolicy(bool Register);

/// <summary>
/// Owns the global hotkeys: the two permanent ones and settings.json's alternate one, applied again whenever the file is
/// saved (by this host or by MindAttic Vault). A press runs the plain recovery. Keeps the unstuck.hotkeys state, and
/// raises event.hotkeyUnavailable when another app holds one.
/// </summary>
public sealed class HotkeysService(
    IElectronState state,
    IElectronEvents events,
    IElectronHostInfo host,
    SettingsService settings,
    RecoveryService recovery,
    CreateHotkeyRegistrar createRegistrar,
    HotkeyPolicy policy,
    ILogger<HotkeysService> logger) : IHostedService, IDisposable
{
    private readonly Lock gate = new();
    private HotkeyManager? manager;
    private HotkeyGesture? alternate;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        // A second host is about to stop (SingleInstance); the first one has the hotkeys.
        if (!host.IsPrimary) return Task.CompletedTask;

        if (policy.Register)
        {
            manager = new HotkeyManager(createRegistrar());
            manager.HotkeyPressed += () => recovery.TryStart(RecoveryOptions.None);
            manager.RegistrationFailed += ReportUnavailable;
            manager.Changed += Publish;
            manager.RegisterBuiltIn();
            manager.RegisterBuiltInExtra();
        }

        var applier = new SettingsApplier(SetAlternate, Publish);
        settings.Changed += saved => { lock (applier) applier.Apply(saved); };
        lock (applier) applier.Apply(settings.LoadOrSeed());
        settings.Watch();
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        manager?.Dispose();
        return Task.CompletedTask;
    }

    public void Dispose() => manager?.Dispose();

    private void SetAlternate(HotkeyGesture? gesture)
    {
        lock (gate) alternate = gesture is { IsPermanent: false } ? gesture : null;
        if (gesture is { } registered) manager?.RegisterCurrent(registered);
        else manager?.Unregister();
    }

    private void ReportUnavailable(HotkeyGesture gesture)
    {
        logger.LogWarning("{Hotkey} is held by another app.", gesture.ToDisplayString());
        events.Publish(UnstuckEventNames.HotkeyUnavailable, new HotkeyUnavailableEvent(ToContract(gesture), gesture.IsPermanent));
    }

    private void Publish()
    {
        // Read and set under one lock, so of two changes at once the later one's state is the one that stays.
        lock (gate)
        {
            state.Set(UnstuckStatePaths.Hotkeys, new UnstuckHotkeysState(
                new Hotkey(ToContract(HotkeyGesture.BuiltIn), manager?.BuiltInActive ?? false),
                new Hotkey2(ToContract(HotkeyGesture.BuiltInExtra), manager?.BuiltInExtraActive ?? false),
                alternate is { } own ? new Hotkey3(ToContract(own), manager?.CurrentActive ?? false) : null));
        }
    }

    internal static Gesture ToContract(HotkeyGesture gesture) => new(gesture.ToSettingsString(), gesture.ToDisplayString());
}
