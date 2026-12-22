namespace Unstuck.Core.Hotkeys;

/// <summary>The Win32 calls <see cref="HotkeyManager"/> makes, so its bookkeeping can be tested without taking real
/// system-wide hotkeys. <see cref="Win32HotkeyRegistrar"/> is the real one.</summary>
public interface IHotkeyRegistrar : IDisposable
{
    /// <summary>Takes a hotkey under <paramref name="id"/>; false when another app (or another id) holds it.</summary>
    bool Register(int id, uint modifiers, uint virtualKey);

    void Unregister(int id);

    /// <summary>The id of a pressed hotkey, raised on the registrar's own thread.</summary>
    event Action<int>? Pressed;
}
