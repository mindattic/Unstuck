using System.Collections.Concurrent;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Unstuck.Core.Hotkeys;

/// <summary>
/// <c>RegisterHotKey</c>/<c>WM_HOTKEY</c> on a message-only window with a thread and message loop of its own (no
/// visible UI, no low-level keyboard hook, no UI framework). Windows ties a hotkey to the thread that registered it, so
/// every call is run on that thread; <see cref="Pressed"/> is raised there too, and must not block.
/// </summary>
public sealed class Win32HotkeyRegistrar : IHotkeyRegistrar
{
    private readonly ConcurrentQueue<Action> work = new();
    private readonly Thread thread;
    private nint window;
    private bool stopping;

    public event Action<int>? Pressed;

    public Win32HotkeyRegistrar()
    {
        var ready = new TaskCompletionSource();
        thread = new Thread(() => Pump(ready)) { IsBackground = true, Name = "Unstuck hotkeys" };
        thread.Start();
        ready.Task.GetAwaiter().GetResult();
    }

    public bool Register(int id, uint modifiers, uint virtualKey) =>
        Run(() => Win32Interop.RegisterHotKey(window, id, modifiers | Win32Interop.MOD_NOREPEAT, virtualKey));

    public void Unregister(int id) => Run(() => Win32Interop.UnregisterHotKey(window, id));

    private bool Run(Func<bool> call)
    {
        if (Thread.CurrentThread == thread) return call();
        var done = new TaskCompletionSource<bool>();
        Post(() => done.SetResult(call()));
        return done.Task.GetAwaiter().GetResult();
    }

    private void Post(Action action)
    {
        ObjectDisposedException.ThrowIf(!thread.IsAlive, this);
        work.Enqueue(action);
        if (!Win32Interop.PostMessage(window, Win32Interop.WM_APP, 0, 0))
            throw new Win32Exception(Marshal.GetLastPInvokeError());
    }

    private void Pump(TaskCompletionSource ready)
    {
        // STATIC is a system window class, so there is no class of our own to register; every message this window is
        // here for is posted, and handled below before it would be dispatched.
        window = Win32Interop.CreateWindowEx(0, "STATIC", "UnstuckHotkeySink", 0, 0, 0, 0, 0, Win32Interop.HWND_MESSAGE, 0, 0, 0);
        if (window == 0)
        {
            ready.SetException(new Win32Exception(Marshal.GetLastPInvokeError()));
            return;
        }
        ready.SetResult();

        while (!stopping && Win32Interop.GetMessage(out var message, 0, 0, 0) > 0)
        {
            if (message.Message == Win32Interop.WM_HOTKEY) Pressed?.Invoke((int)message.WParam);
            else if (message.Message == Win32Interop.WM_APP) { while (work.TryDequeue(out var action)) action(); }
            else Win32Interop.DispatchMessage(message);
        }
        Win32Interop.DestroyWindow(window); // also drops any hotkey still registered to it
    }

    public void Dispose()
    {
        if (Thread.CurrentThread == thread) { stopping = true; return; }
        if (!thread.IsAlive) return;
        Post(() => stopping = true);
        thread.Join();
    }
}
