using System.ComponentModel;
using System.Diagnostics;
using MindAttic.Vault.Launch;
using Unstuck.Core.Settings;

namespace Unstuck.UiHost;

/// <summary>What the host opens on the user's desktop; a seam, so tests open nothing.</summary>
public interface IDesktop
{
    /// <summary>Opens a report in its app, or in Notepad when .txt/.log has none; throws <see cref="Win32Exception"/>
    /// when neither starts.</summary>
    void OpenReport(string path);

    /// <summary>Opens MindAttic Vault on this app's tab; false when Vault isn't installed.</summary>
    bool OpenVaultSettings();
}

public sealed class WindowsDesktop : IDesktop
{
    public void OpenReport(string path)
    {
        try { Process.Start(new ProcessStartInfo(path) { UseShellExecute = true })?.Dispose(); }
        catch (Win32Exception) { Process.Start("notepad.exe", $"\"{path}\"").Dispose(); }
    }

    public bool OpenVaultSettings() => VaultSettings.Open(SettingsService.AppId);
}
