namespace Unstuck.Core.Hotkeys;

/// <summary>
/// A hotkey: zero or more modifiers plus one key, as the Win32 virtual-key code <c>RegisterHotKey</c> needs. Media and
/// volume keys can be registered with no modifiers at all. Converts to/from the string stored in settings.json, which
/// names the key as WPF does (<see cref="VirtualKeys"/>), so hotkeys saved by earlier versions carry over.
/// </summary>
public readonly record struct HotkeyGesture(HotkeyModifiers Modifiers, uint VirtualKey)
{
    /// <summary>Ctrl+Alt+Break: always registered, whatever the settings say (UNS-T32).</summary>
    public static readonly HotkeyGesture BuiltIn = new(HotkeyModifiers.Control | HotkeyModifiers.Alt, VirtualKeys.Pause);

    /// <summary>Ctrl+Alt+U: a second permanent hotkey, registered alongside <see cref="BuiltIn"/> regardless of
    /// settings (UNS-T35) - independent of the one extra hotkey the user can still set themselves
    /// (<c>TaskbarSettings.HotkeyGesture</c>).</summary>
    public static readonly HotkeyGesture BuiltInExtra = new(HotkeyModifiers.Control | HotkeyModifiers.Alt, VirtualKeys.U);

    private static readonly (HotkeyModifiers Flag, string Token, string Label)[] ModifierOrder =
    [
        (HotkeyModifiers.Control, "Control", "Ctrl"),
        (HotkeyModifiers.Alt, "Alt", "Alt"),
        (HotkeyModifiers.Shift, "Shift", "Shift"),
        (HotkeyModifiers.Windows, "Windows", "Win"),
    ];

    /// <summary>One of the two always-on hotkeys, which can't also be the user's own.</summary>
    public bool IsPermanent => this == BuiltIn || this == BuiltInExtra;

    /// <summary>A key alone is only valid for keys with no default system meaning, e.g. a media key —
    /// a bare letter or F5 would be swallowed system-wide.</summary>
    public bool IsValid => VirtualKeys.NameOf(VirtualKey) is not null
        && (Modifiers != HotkeyModifiers.None || IsStandaloneKey(VirtualKey));

    private static bool IsStandaloneKey(uint key) =>
        key is VirtualKeys.MediaPlayPause or VirtualKeys.MediaNextTrack or VirtualKeys.MediaPreviousTrack or VirtualKeys.MediaStop
            or VirtualKeys.VolumeMute or VirtualKeys.VolumeUp or VirtualKeys.VolumeDown
            or >= VirtualKeys.F13 and <= VirtualKeys.F24;

    /// <summary>The stable form persisted to settings.json, e.g. "Control+Alt+U" or "MediaPlayPause".</summary>
    public string ToSettingsString() => Join(row => row.Token, KeyName(VirtualKey));

    /// <summary>The human-friendly form shown in the tray menu/dialog, e.g. "Ctrl+Alt+U" or "Media Play/Pause".</summary>
    public string ToDisplayString() => Join(row => row.Label, DisplayKeyName(VirtualKey));

    private string Join(Func<(HotkeyModifiers Flag, string Token, string Label), string> text, string key)
    {
        var modifiers = Modifiers;
        return string.Join("+", ModifierOrder.Where(row => modifiers.HasFlag(row.Flag)).Select(text).Append(key));
    }

    private static string KeyName(uint key) => VirtualKeys.NameOf(key) ?? "None";

    private static string DisplayKeyName(uint key) => key switch
    {
        VirtualKeys.MediaPlayPause => "Media Play/Pause",
        VirtualKeys.MediaNextTrack => "Media Next",
        VirtualKeys.MediaPreviousTrack => "Media Previous",
        VirtualKeys.MediaStop => "Media Stop",
        VirtualKeys.VolumeMute => "Volume Mute",
        VirtualKeys.VolumeUp => "Volume Up",
        VirtualKeys.VolumeDown => "Volume Down",
        VirtualKeys.Pause => "Break",
        _ => KeyName(key),
    };

    /// <summary>The gesture for a captured chord whose key is given by its WPF name, e.g. U, F12 or MediaPlayPause; null
    /// when there is no such key. The result may still be invalid (<see cref="IsValid"/>).</summary>
    public static HotkeyGesture? FromKeyName(HotkeyModifiers modifiers, string keyName) =>
        VirtualKeys.TryGetCode(keyName, out var code) ? new HotkeyGesture(modifiers, code) : null;

    public static bool TryParse(string? value, out HotkeyGesture gesture)
    {
        gesture = default;
        if (string.IsNullOrWhiteSpace(value)) return false;

        var segments = value.Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (segments.Length == 0) return false;

        var modifiers = HotkeyModifiers.None;
        foreach (var segment in segments[..^1])
        {
            var flag = ModifierOrder.FirstOrDefault(row => string.Equals(segment, row.Token, StringComparison.OrdinalIgnoreCase)).Flag;
            if (flag == HotkeyModifiers.None) return false;
            modifiers |= flag;
        }

        // A lone digit means that digit key (named D0-D9).
        var keyName = segments[^1];
        if (keyName.Equals("Break", StringComparison.OrdinalIgnoreCase)) keyName = "Pause";
        else if (keyName.Length == 1 && char.IsAsciiDigit(keyName[0])) keyName = "D" + keyName;
        if (FromKeyName(modifiers, keyName) is not { } parsed) return false;

        gesture = parsed;
        return gesture.IsValid;
    }

    /// <summary>The Win32 pair <c>RegisterHotKey</c> needs: fsModifiers and the virtual-key code.</summary>
    public (uint Modifiers, uint VirtualKey) ToWin32() => ((uint)Modifiers, VirtualKey);
}
