using System.Net.WebSockets;
using System.Text.Json.Nodes;
using MindAttic.Components.Electron.Host;
using MindAttic.Components.Electron.Host.Testing;
using MindAttic.Vault.Paths;
using Unstuck.Core.Settings;

namespace Unstuck.UiHost.Tests;

/// <summary>The UiHost on an in-memory Electron host over fakes, with a fresh settings folder and reports folder.</summary>
internal sealed class UiHostFixture : IAsyncDisposable
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    private readonly string reportsFolder = Path.Combine(TestVaultRoots.Root, "reports-" + Guid.NewGuid().ToString("N"));
    private readonly Queue<JsonObject> events = new();
    private ElectronTestHost host = null!;
    private WebSocket socket = null!;
    private int nextId = 100;

    public FakeRunner Runner { get; } = new();
    public FakeRegistrar Registrar { get; } = new();
    public FakeDesktop Desktop { get; } = new();
    public ReportFiles Reports { get; }
    public StartupOptions Startup { get; set; } = new(null, _ => { });

    private UiHostFixture()
    {
        Directory.CreateDirectory(reportsFolder);
        Reports = new ReportFiles(Path.Combine(reportsFolder, "last-run.txt"), Path.Combine(reportsFolder, "history.log"));
    }

    /// <param name="hotkey">The alternate hotkey saved before the host starts.</param>
    public static async Task<UiHostFixture> StartAsync(string? hotkey = null, bool registerHotkeys = true, Action<UiHostFixture>? arrange = null)
    {
        var settingsFolder = Path.Combine(VaultPaths.LocalRoot, SettingsService.AppId);
        if (Directory.Exists(settingsFolder)) Directory.Delete(settingsFolder, recursive: true);
        using (var settings = new SettingsService()) settings.Update(s => s.HotkeyGesture = hotkey);

        var fixture = new UiHostFixture();
        arrange?.Invoke(fixture);
        fixture.host = await ElectronTestHost.StartAsync(
            configure: o => { o.AppName = "Unstuck"; o.HostName = "Unstuck.UiHost"; },
            build: b => b.AddUnstuck(fixture.Runner, fixture.Reports, fixture.Desktop, () => fixture.Registrar, new HotkeyPolicy(registerHotkeys), fixture.Startup));
        (fixture.socket, _) = await fixture.host.HelloAsync(role: "electron");
        return fixture;
    }

    public static SettingsService OpenSettings() => new();

    /// <summary>Calls a method and returns its result; events that arrive meanwhile are kept for <see cref="EventAsync"/>.</summary>
    public async Task<JsonObject> CallAsync(string method, JsonObject? parameters = null)
    {
        var id = nextId++;
        var request = new JsonObject { ["jsonrpc"] = "2.0", ["id"] = id, ["method"] = method, ["params"] = parameters ?? new JsonObject() };
        await ElectronTestHost.SendAsync(socket, request.ToJsonString());
        while (true)
        {
            var frame = (JsonObject)(await ElectronTestHost.ReceiveAsync(socket, Timeout)).Message!;
            if (frame["id"]?.GetValue<int>() != id) { events.Enqueue(frame); continue; }
            Assert.That(frame["error"], Is.Null, () => $"{method} failed: {frame["error"]}");
            return (JsonObject)frame["result"]!;
        }
    }

    /// <summary>Calls a method that answers { ok }.</summary>
    public async Task<bool> OkAsync(string method, JsonObject? parameters = null) =>
        (await CallAsync(method, parameters))["ok"]!.GetValue<bool>();

    /// <summary>The payload of the next event named <paramref name="name"/>.</summary>
    public async Task<JsonObject> EventAsync(string name)
    {
        while (true)
        {
            var frame = events.TryDequeue(out var kept) ? kept : (JsonObject)(await ElectronTestHost.ReceiveAsync(socket, Timeout)).Message!;
            if (frame["method"]?.GetValue<string>() == "event." + name) return (JsonObject)frame["params"]!;
        }
    }

    /// <summary>The state at <paramref name="path"/>, now.</summary>
    public T State<T>(string path) => host.Service<IElectronState>().Get<T>(path)!;

    /// <summary>Waits until the state at <paramref name="path"/> satisfies <paramref name="condition"/>.</summary>
    public async Task<T> StateAsync<T>(string path, Func<T, bool> condition)
    {
        var deadline = DateTime.UtcNow + Timeout;
        while (true)
        {
            var value = State<T>(path);
            if (condition(value)) return value;
            Assert.That(DateTime.UtcNow, Is.LessThan(deadline), () => $"{path} is still {value}");
            await Task.Delay(20);
        }
    }

    public async ValueTask DisposeAsync()
    {
        socket.Dispose();
        await host.DisposeAsync();
        Directory.Delete(reportsFolder, recursive: true);
    }
}
