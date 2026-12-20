using Unstuck.Contract;

namespace Unstuck.UiHost;

/// <summary>The contract's methods (contract.ts in the Electron app); each is implemented over the tray app's .NET code
/// by the UiHost feature.</summary>
public sealed class AppMethods : IUnstuckMethods
{
    public Task<Ok> RecoveryRunAsync(UnstuckRecoveryRunParams parameters, CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<UnstuckHotkeysValidateResult> HotkeysValidateAsync(UnstuckHotkeysValidateParams parameters, CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<Ok> HotkeysSetAlternateAsync(UnstuckHotkeysSetAlternateParams parameters, CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<Ok> HotkeysClearAlternateAsync(UnstuckHotkeysClearAlternateParams parameters, CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<Ok> ReportsOpenAsync(UnstuckReportsOpenParams parameters, CancellationToken cancellationToken) => throw new NotImplementedException();
    public Task<Ok> SettingsOpenAsync(UnstuckSettingsOpenParams parameters, CancellationToken cancellationToken) => throw new NotImplementedException();
}
