using MindAttic.Components.Electron.Host;
using Unstuck.Contract;
using UnstuckTaskbar.Hotkeys;
using UnstuckTaskbar.Settings;

namespace Unstuck.UiHost;

/// <summary>Publishes the unstuck.hotkeys state path from the two permanent hotkeys and settings.json's alternate one,
/// and again when Vault.Desktop saves the file. Nothing is registered here yet, so every hotkey reports inactive.</summary>
public sealed class HotkeysStatePublisher(IElectronState state) : IHostedService, IDisposable
{
    private readonly SettingsService settings = new();

    public Task StartAsync(CancellationToken cancellationToken)
    {
        Publish(settings.Load());
        settings.Changed += Publish;
        settings.Watch();
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public void Dispose() => settings.Dispose();

    private void Publish(TaskbarSettings current)
    {
        var alternate = HotkeyGesture.TryParse(current.HotkeyGesture, out var gesture)
            && gesture != HotkeyGesture.BuiltIn && gesture != HotkeyGesture.BuiltInExtra
                ? new Hotkey3(ToContract(gesture), Active: false)
                : null;
        state.Set(UnstuckStatePaths.Hotkeys, new UnstuckHotkeysState(
            new Hotkey(ToContract(HotkeyGesture.BuiltIn), Active: false),
            new Hotkey2(ToContract(HotkeyGesture.BuiltInExtra), Active: false),
            alternate));
    }

    internal static Gesture ToContract(HotkeyGesture gesture) => new(gesture.ToSettingsString(), gesture.ToDisplayString());
}
