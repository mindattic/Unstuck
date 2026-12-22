namespace Unstuck.Core.Hotkeys;

/// <summary>The modifiers of a hotkey. The values are Win32's MOD_ALT, MOD_CONTROL, MOD_SHIFT and MOD_WIN (WPF's
/// <c>ModifierKeys</c> uses the same ones), so <c>RegisterHotKey</c> takes them as they are.</summary>
[Flags]
public enum HotkeyModifiers
{
    None = 0,
    Alt = 1,
    Control = 2,
    Shift = 4,
    Windows = 8,
}
