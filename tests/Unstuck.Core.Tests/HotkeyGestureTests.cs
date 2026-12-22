using NUnit.Framework;
using Unstuck.Core.Hotkeys;

namespace Unstuck.Core.Tests;

public class HotkeyGestureTests
{
    [TestCase(HotkeyModifiers.None, VirtualKeys.MediaPlayPause)]
    [TestCase(HotkeyModifiers.None, VirtualKeys.MediaNextTrack)]
    [TestCase(HotkeyModifiers.None, VirtualKeys.MediaPreviousTrack)]
    [TestCase(HotkeyModifiers.None, VirtualKeys.MediaStop)]
    [TestCase(HotkeyModifiers.None, VirtualKeys.VolumeMute)]
    [TestCase(HotkeyModifiers.None, VirtualKeys.VolumeUp)]
    [TestCase(HotkeyModifiers.None, VirtualKeys.VolumeDown)]
    [TestCase(HotkeyModifiers.Control, VirtualKeys.U)]
    [TestCase(HotkeyModifiers.Control | HotkeyModifiers.Alt, VirtualKeys.U)]
    [TestCase(HotkeyModifiers.Control | HotkeyModifiers.Alt | HotkeyModifiers.Shift | HotkeyModifiers.Windows, 0x7Bu)]
    public void RoundTrips_through_settings_string(HotkeyModifiers modifiers, uint key)
    {
        var original = new HotkeyGesture(modifiers, key);

        var parsed = HotkeyGesture.TryParse(original.ToSettingsString(), out var result);

        Assert.That(parsed, Is.True);
        Assert.That(result, Is.EqualTo(original));
    }

    [Test]
    public void Media_key_has_no_modifiers_and_is_valid()
    {
        var gesture = new HotkeyGesture(HotkeyModifiers.None, VirtualKeys.MediaPlayPause);

        Assert.That(gesture.IsValid, Is.True);
        Assert.That(gesture.ToDisplayString(), Is.EqualTo("Media Play/Pause"));
    }

    [TestCase(VirtualKeys.U)]
    [TestCase(0x74u)]
    [TestCase(0x1Bu)]
    public void Bare_ordinary_key_is_invalid(uint key) =>
        Assert.That(new HotkeyGesture(HotkeyModifiers.None, key).IsValid, Is.False);

    [TestCase(VirtualKeys.F13)]
    [TestCase(VirtualKeys.VolumeMute)]
    public void Bare_key_with_no_default_meaning_is_valid(uint key) =>
        Assert.That(new HotkeyGesture(HotkeyModifiers.None, key).IsValid, Is.True);

    [Test]
    public void Bare_letter_settings_string_is_rejected() =>
        Assert.That(HotkeyGesture.TryParse("U", out _), Is.False);

    [Test]
    public void BuiltIn_is_Ctrl_Alt_Break_and_Break_parses_as_Pause()
    {
        Assert.That(HotkeyGesture.BuiltIn.ToDisplayString(), Is.EqualTo("Ctrl+Alt+Break"));
        Assert.That(HotkeyGesture.TryParse("Control+Alt+Break", out var g) && g == HotkeyGesture.BuiltIn, Is.True);
        Assert.That(HotkeyGesture.TryParse(HotkeyGesture.BuiltIn.ToSettingsString(), out var r) && r == HotkeyGesture.BuiltIn, Is.True);
    }

    [Test]
    public void BuiltInExtra_is_Ctrl_Alt_U_and_distinct_from_BuiltIn()
    {
        Assert.That(HotkeyGesture.BuiltInExtra.ToDisplayString(), Is.EqualTo("Ctrl+Alt+U"));
        Assert.That(HotkeyGesture.TryParse("Control+Alt+U", out var g) && g == HotkeyGesture.BuiltInExtra, Is.True);
        Assert.That(HotkeyGesture.BuiltInExtra, Is.Not.EqualTo(HotkeyGesture.BuiltIn));
    }

    [Test]
    public void A_lone_digit_means_that_digit_key_not_the_enum_value()
    {
        Assert.That(HotkeyGesture.TryParse("Control+Alt+1", out var g), Is.True);
        Assert.That(g.VirtualKey, Is.EqualTo(0x31u));
    }

    [TestCase("Control+9999")]
    [TestCase("Control+12")]
    [TestCase("Control+-1")]
    public void Numeric_key_names_are_rejected(string value) =>
        Assert.That(HotkeyGesture.TryParse(value, out _), Is.False);

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    [TestCase("NotAModifier+U")]
    [TestCase("Control+NotAKey")]
    [TestCase("Control+None")]
    public void Rejects_invalid_or_empty_strings(string? value)
    {
        var parsed = HotkeyGesture.TryParse(value, out _);

        Assert.That(parsed, Is.False);
    }

    [Test]
    public void ToWin32_encodes_each_modifier_flag()
    {
        var gesture = new HotkeyGesture(HotkeyModifiers.Control | HotkeyModifiers.Shift, 0x41u);

        var (modifiers, vk) = gesture.ToWin32();

        Assert.That(modifiers, Is.EqualTo(0x0002u | 0x0004u)); // MOD_CONTROL | MOD_SHIFT
        Assert.That(vk, Is.EqualTo(0x41u));
    }

    // Strings the WPF versions wrote (Key.ToString(), where two names share a value the one it picked) come back unchanged.
    [TestCase("Control+Alt+Pause", 0x13u)]
    [TestCase("Control+Return", 0x0Du)]
    [TestCase("Control+Capital", 0x14u)]
    [TestCase("Control+PageUp", 0x21u)]
    [TestCase("Control+Next", 0x22u)]
    [TestCase("Control+Snapshot", 0x2Cu)]
    [TestCase("Control+D1", 0x31u)]
    [TestCase("Control+NumPad0", 0x60u)]
    [TestCase("Alt+Shift+Oem1", 0xBAu)]
    [TestCase("Alt+OemQuestion", 0xBFu)]
    [TestCase("Alt+Oem3", 0xC0u)]
    [TestCase("Windows+OemBackslash", 0xE2u)]
    [TestCase("Control+Alt+Shift+Windows+F24", 0x87u)]
    [TestCase("MediaPlayPause", 0xB3u)]
    public void Saved_strings_of_the_WPF_version_carry_over(string saved, uint virtualKey)
    {
        Assert.That(HotkeyGesture.TryParse(saved, out var gesture), Is.True);
        Assert.That(gesture.VirtualKey, Is.EqualTo(virtualKey));
        Assert.That(gesture.ToSettingsString(), Is.EqualTo(saved));
    }

    [TestCase("control+alt+enter", "Control+Alt+Return")]
    [TestCase("Control+PageDown", "Control+Next")]
    [TestCase("Control+PrintScreen", "Control+Snapshot")]
    [TestCase("Control+OemTilde", "Control+Oem3")]
    public void Key_aliases_and_any_case_are_read(string typed, string saved)
    {
        Assert.That(HotkeyGesture.TryParse(typed, out var gesture), Is.True);
        Assert.That(gesture.ToSettingsString(), Is.EqualTo(saved));
    }

    [Test]
    public void FromKeyName_gives_the_gesture_or_null_for_an_unknown_key()
    {
        Assert.That(HotkeyGesture.FromKeyName(HotkeyModifiers.Control | HotkeyModifiers.Alt, "U"), Is.EqualTo(HotkeyGesture.BuiltInExtra));
        Assert.That(HotkeyGesture.FromKeyName(HotkeyModifiers.None, "U")!.Value.IsValid, Is.False);
        Assert.That(HotkeyGesture.FromKeyName(HotkeyModifiers.Control, "NotAKey"), Is.Null);
    }
}
