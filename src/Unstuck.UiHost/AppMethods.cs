using Unstuck.Contract;
using Unstuck.Core.Hotkeys;

namespace Unstuck.UiHost;

/// <summary>The contract's methods (contract.ts in the Electron app); each is implemented over the tray app's .NET code
/// by the UiHost feature.</summary>
public sealed class AppMethods : IUnstuckMethods
{
    public Task<Ok> RecoveryRunAsync(UnstuckRecoveryRunParams parameters, CancellationToken cancellationToken) => throw new NotImplementedException();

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
        return Task.FromResult(new UnstuckHotkeysValidateResult(HotkeysStatePublisher.ToContract(gesture), error));
    }

    public Task<Ok> HotkeysSetAlternateAsync(UnstuckHotkeysSetAlternateParams parameters, CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<Ok> HotkeysClearAlternateAsync(UnstuckHotkeysClearAlternateParams parameters, CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<Ok> ReportsOpenAsync(UnstuckReportsOpenParams parameters, CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<Ok> SettingsOpenAsync(UnstuckSettingsOpenParams parameters, CancellationToken cancellationToken) => throw new NotImplementedException();
}
