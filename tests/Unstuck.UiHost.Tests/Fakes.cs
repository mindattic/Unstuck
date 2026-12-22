using System.Collections.Concurrent;
using System.ComponentModel;
using Unstuck.Core.Hotkeys;
using Unstuck.Core.Recovery;

namespace Unstuck.UiHost.Tests;

/// <summary>A recovery that ends when the test says so.</summary>
internal sealed class FakeRunner : IRecoveryRunner
{
    private TaskCompletionSource<RecoveryResult?> run = new();

    public ConcurrentQueue<RecoveryOptions> Runs { get; } = new();

    /// <summary>Refuse to start, as UnstuckRunner does within its cooldown.</summary>
    public bool Cooldown { get; set; }

    public Task<RecoveryResult?> RunAsync(RecoveryOptions options = RecoveryOptions.None)
    {
        if (Cooldown) return Task.FromResult<RecoveryResult?>(null);
        run = new TaskCompletionSource<RecoveryResult?>(TaskCreationOptions.RunContinuationsAsynchronously);
        Runs.Enqueue(options);
        return run.Task;
    }

    public void Finish(string summary, int exitCode = 0, bool needsAttention = false) =>
        run.SetResult(new RecoveryResult(summary, "", exitCode, needsAttention));

    public void Fail(string message) => run.SetException(new InvalidOperationException(message));
}

/// <summary>Hotkeys that are never taken from the real system.</summary>
internal sealed class FakeRegistrar : IHotkeyRegistrar
{
    /// <summary>Virtual-key codes another app holds.</summary>
    public HashSet<uint> Taken { get; } = [];
    public ConcurrentDictionary<int, uint> Held { get; } = new();

    public event Action<int>? Pressed;

    public bool Register(int id, uint modifiers, uint virtualKey) => !Taken.Contains(virtualKey) && Held.TryAdd(id, virtualKey);

    public void Unregister(int id) => Held.TryRemove(id, out _);

    public void Press(uint virtualKey) => Pressed?.Invoke(Held.Single(held => held.Value == virtualKey).Key);

    public void Dispose() { }
}

internal sealed class FakeDesktop : IDesktop
{
    public List<string> Opened { get; } = [];
    public bool VaultInstalled { get; set; } = true;
    public string? OpenError { get; set; }

    public void OpenReport(string path)
    {
        if (OpenError is not null) throw new Win32Exception(OpenError);
        Opened.Add(path);
    }

    public bool OpenVaultSettings() => VaultInstalled;
}
