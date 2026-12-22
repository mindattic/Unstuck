using System.Collections.Concurrent;

namespace Unstuck.Core.Hotkeys;

/// <summary>
/// Holds the global hotkeys:
/// <list type="bullet">
/// <item><b>Ctrl+Alt+Break</b> (<see cref="RegisterBuiltIn"/>) and <b>Ctrl+Alt+U</b>
/// (<see cref="RegisterBuiltInExtra"/>, UNS-T35), always on. If another app holds one, registration is retried every
/// <see cref="RetryInterval"/> until it is free.</item>
/// <item>One optional extra gesture from the settings (<see cref="RegisterCurrent"/>); assigning a new one
/// unregisters the old.</item>
/// </list>
/// Break needs two registrations: with Ctrl held, Windows reports the Pause/Break key as <c>VK_CANCEL</c> (0x03)
/// instead of <c>VK_PAUSE</c> (0x13), and which one arrives depends on the keyboard, so both are registered.
/// <para>Safe to call from any thread. The events are raised off any UI thread (on the registrar's, a timer's or the
/// caller's), so a UI marshals them itself; a handler of <see cref="HotkeyPressed"/> must not block.</para>
/// </summary>
public sealed class HotkeyManager : IDisposable
{
    private const int UserId = 1, UserCancelId = 2, BuiltInId = 3, BuiltInCancelId = 4, BuiltInExtraId = 5;
    public static readonly TimeSpan RetryInterval = TimeSpan.FromSeconds(30);

    /// <summary>A permanent hotkey: its ids, and its retry while another app holds it.</summary>
    private sealed class Permanent(HotkeyGesture gesture, int id, int cancelId)
    {
        public HotkeyGesture Gesture => gesture;
        public int Id => id;
        public int CancelId => cancelId;
        public Timer? Retry;
        public bool FailureReported;
    }

    private readonly Permanent builtIn = new(HotkeyGesture.BuiltIn, BuiltInId, BuiltInCancelId);
    private readonly Permanent builtInExtra = new(HotkeyGesture.BuiltInExtra, BuiltInExtraId, 0);
    private readonly IHotkeyRegistrar registrar;
    private readonly Lock gate = new();
    // Read without the gate: a press arrives on the registrar's thread, which a caller holding the gate may be waiting for.
    private readonly ConcurrentDictionary<int, bool> registered = new();
    private bool disposed;

    public event Action? HotkeyPressed;

    /// <summary>Raised when a gesture can't be registered (another app owns it). For a permanent hotkey, only once
    /// per outage; it keeps being retried.</summary>
    public event Action<HotkeyGesture>? RegistrationFailed;

    /// <summary>Raised after every attempt that may have changed which hotkeys are active, a successful retry included.</summary>
    public event Action? Changed;

    public HotkeyManager() : this(new Win32HotkeyRegistrar()) { }

    public HotkeyManager(IHotkeyRegistrar registrar)
    {
        this.registrar = registrar;
        registrar.Pressed += OnPressed;
    }

    /// <summary>True while Ctrl+Alt+Break is registered.</summary>
    public bool BuiltInActive => IsActive(BuiltInId, BuiltInCancelId);

    /// <summary>True while Ctrl+Alt+U (UNS-T35's second permanent hotkey) is registered.</summary>
    public bool BuiltInExtraActive => IsActive(BuiltInExtraId, 0);

    /// <summary>True while the extra hotkey from the settings is registered.</summary>
    public bool CurrentActive => IsActive(UserId, UserCancelId);

    /// <summary>Registers Ctrl+Alt+Break; if it's taken, keeps retrying in the background.</summary>
    public bool RegisterBuiltIn() => RegisterPermanent(builtIn);

    /// <summary>Registers Ctrl+Alt+U (UNS-T35), the same permanent-and-retried way as <see cref="RegisterBuiltIn"/>,
    /// independent of the user's own configurable extra hotkey (<see cref="RegisterCurrent"/>).</summary>
    public bool RegisterBuiltInExtra() => RegisterPermanent(builtInExtra);

    /// <summary>What the retry timers do: tries each permanent hotkey that is waiting for another app.</summary>
    internal void RetryWaiting()
    {
        foreach (var hotkey in new[] { builtIn, builtInExtra })
            if (hotkey.Retry is not null) RegisterPermanent(hotkey);
    }

    private bool RegisterPermanent(Permanent hotkey)
    {
        bool ok, report;
        lock (gate)
        {
            if (disposed) return false;
            if (IsActive(hotkey.Id, hotkey.CancelId)) return true;
            ok = Register(hotkey.Id, hotkey.CancelId, hotkey.Gesture);
            report = !ok && !hotkey.FailureReported;
            hotkey.FailureReported = !ok;
            if (ok)
            {
                hotkey.Retry?.Dispose();
                hotkey.Retry = null;
            }
            else
            {
                hotkey.Retry ??= new Timer(_ => RegisterPermanent(hotkey));
                hotkey.Retry.Change(RetryInterval, Timeout.InfiniteTimeSpan);
            }
        }
        if (report) RegistrationFailed?.Invoke(hotkey.Gesture);
        Changed?.Invoke();
        return ok;
    }

    /// <summary>Registers the extra hotkey from the settings. A permanent one needs no second registration.</summary>
    public bool RegisterCurrent(HotkeyGesture gesture)
    {
        bool ok;
        lock (gate)
        {
            if (disposed) return false;
            ReleaseCurrent();
            ok = gesture.IsPermanent || Register(UserId, UserCancelId, gesture);
        }
        if (!ok) RegistrationFailed?.Invoke(gesture);
        Changed?.Invoke();
        return ok;
    }

    /// <summary>Removes the extra hotkey; the permanent ones stay.</summary>
    public void Unregister()
    {
        lock (gate)
        {
            if (disposed) return;
            ReleaseCurrent();
        }
        Changed?.Invoke();
    }

    private void ReleaseCurrent()
    {
        Release(UserId);
        Release(UserCancelId);
    }

    private bool IsActive(int id, int cancelId) => registered.ContainsKey(id) || registered.ContainsKey(cancelId);

    private bool Register(int id, int cancelId, HotkeyGesture gesture)
    {
        var (modifiers, vk) = gesture.ToWin32();
        var ok = registrar.Register(id, modifiers, vk);
        if (ok) registered[id] = true;
        if (gesture.VirtualKey == VirtualKeys.Pause && gesture.Modifiers.HasFlag(HotkeyModifiers.Control)
            && registrar.Register(cancelId, modifiers, VirtualKeys.Cancel))
        {
            registered[cancelId] = true;
            ok = true;
        }
        return ok;
    }

    private void Release(int id)
    {
        if (registered.TryRemove(id, out _)) registrar.Unregister(id);
    }

    private void OnPressed(int id)
    {
        if (registered.ContainsKey(id)) HotkeyPressed?.Invoke();
    }

    public void Dispose()
    {
        lock (gate)
        {
            if (disposed) return;
            disposed = true;
            builtIn.Retry?.Dispose();
            builtInExtra.Retry?.Dispose();
            foreach (var id in registered.Keys) Release(id);
        }
        registrar.Pressed -= OnPressed;
        registrar.Dispose();
    }
}
