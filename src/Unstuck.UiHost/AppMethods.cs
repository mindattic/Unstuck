using System.ComponentModel;
using MindAttic.Components.Electron.Host;
using Unstuck.Contract;
using Unstuck.Core.Hotkeys;
using Unstuck.Core.Recovery;
using Unstuck.Core.Settings;

namespace Unstuck.UiHost;

/// <summary>The contract's methods (contract.ts in the Electron app); what the WPF tray menu did, over
/// Unstuck.Core. A balloon the WPF app showed is event.notice here.</summary>
public sealed class AppMethods(
    RecoveryService recovery,
    ReportFiles reports,
    IDesktop desktop,
    SettingsService settings,
    IElectronEvents events) : IUnstuckMethods
{
    public Task<Ok> RecoveryRunAsync(UnstuckRecoveryRunParams parameters, CancellationToken cancellationToken)
    {
        var options = RecoveryOptions.None;
        if (parameters.Check) options |= RecoveryOptions.Check;
        if (parameters.Explorer) options |= RecoveryOptions.Explorer;
        if (parameters.Hooks) options |= RecoveryOptions.Hooks;
        if (parameters.Overlays) options |= RecoveryOptions.Overlays;
        return Answer(recovery.TryStart(options));
    }

    /// <summary>HotkeyCaptureWindow's checks: the chord must be valid and not one of the permanent hotkeys.</summary>
    public Task<UnstuckHotkeysValidateResult> HotkeysValidateAsync(UnstuckHotkeysValidateParams parameters, CancellationToken cancellationToken)
    {
        var modifiers = parameters.Modifiers.Aggregate(HotkeyModifiers.None, (all, modifier) => all | modifier switch
        {
            UnstuckHotkeysValidateParamsModifiersItem.Control => HotkeyModifiers.Control,
            UnstuckHotkeysValidateParamsModifiersItem.Alt => HotkeyModifiers.Alt,
            UnstuckHotkeysValidateParamsModifiersItem.Shift => HotkeyModifiers.Shift,
            _ => HotkeyModifiers.Windows,
        });
        if (HotkeyGesture.FromKeyName(modifiers, parameters.Key) is not { } gesture)
            return Task.FromResult(new UnstuckHotkeysValidateResult(null, null));
        string? error = null;
        if (!gesture.IsValid) error = "Needs at least one modifier (Ctrl/Alt/Shift/Win), unless it's a media or volume key.";
        else if (gesture.IsPermanent)
            error = $"{gesture.ToDisplayString()} is already a permanent hotkey - pick another.";
        return Task.FromResult(new UnstuckHotkeysValidateResult(HotkeysService.ToContract(gesture), error));
    }

    /// <summary>Saves the chord; <see cref="HotkeysService"/> registers it when the file changes, as it does for a save
    /// made in Vault.</summary>
    public Task<Ok> HotkeysSetAlternateAsync(UnstuckHotkeysSetAlternateParams parameters, CancellationToken cancellationToken)
    {
        if (!HotkeyGesture.TryParse(parameters.Gesture, out var gesture) || gesture.IsPermanent) return Answer(false);
        settings.Update(s => s.HotkeyGesture = gesture.ToSettingsString());
        Notify("Alternate hotkey set", $"{gesture.ToDisplayString()} now runs recovery too.");
        return Answer(true);
    }

    public Task<Ok> HotkeysClearAlternateAsync(UnstuckHotkeysClearAlternateParams parameters, CancellationToken cancellationToken)
    {
        settings.Update(s => s.HotkeyGesture = null);
        Notify("Alternate hotkey cleared", "Ctrl+Alt+Break and Ctrl+Alt+U still run recovery.");
        return Answer(true);
    }

    public Task<Ok> ReportsOpenAsync(UnstuckReportsOpenParams parameters, CancellationToken cancellationToken)
    {
        var path = parameters.Which == UnstuckReportsOpenParamsWhich.Last ? reports.LastReport : reports.History;
        if (!File.Exists(path))
        {
            Notify("No report yet", $"Nothing has been saved to {path} yet.");
            return Answer(false);
        }
        try { desktop.OpenReport(path); }
        catch (Win32Exception ex)
        {
            Notify("Couldn't open the report", ex.Message, NoticeEventKind.Warning);
            return Answer(false);
        }
        return Answer(true);
    }

    public Task<Ok> SettingsOpenAsync(UnstuckSettingsOpenParams parameters, CancellationToken cancellationToken)
    {
        if (desktop.OpenVaultSettings()) return Answer(true);
        Notify("MindAttic Vault isn't installed", $"Install MindAttic Vault to edit these settings, or edit {settings.FilePath}.");
        return Answer(false);
    }

    private void Notify(string title, string text, NoticeEventKind kind = NoticeEventKind.Info) =>
        events.Publish(UnstuckEventNames.Notice, new NoticeEvent(title, text, kind));

    private static Task<Ok> Answer(bool ok) => Task.FromResult(new Ok(ok));
}
