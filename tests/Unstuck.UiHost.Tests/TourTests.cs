using System.Text.Json.Nodes;
using MindAttic.Components.Electron.Host;
using MindAttic.Components.Electron.Host.Testing;
using MindAttic.Vault.Paths;
using Unstuck.Contract;
using Unstuck.Core.Recovery;
using Unstuck.Core.Settings;
using RecoveryResult = Unstuck.Core.Recovery.RecoveryResult;

namespace Unstuck.UiHost.Tests;

/// <summary>--tour's stand-ins (UNS-T86): the app answers and the machine stays as it was.</summary>
public class TourTests
{
    private readonly string folder = Path.Combine(TestVaultRoots.Root, "tour-" + Guid.NewGuid().ToString("N"));

    [TearDown]
    public void TearDown() { if (Directory.Exists(folder)) Directory.Delete(folder, recursive: true); }

    private Task<ElectronTestHost> StartAsync() => ElectronTestHost.StartAsync(
        configure: o => { o.AppName = "Unstuck"; o.HostName = "Unstuck.UiHost"; },
        build: b => b.AddUnstuckTour(folder));

    [Test]
    public async Task The_reports_and_settings_are_demo_files()
    {
        await using var host = await StartAsync();

        Assert.That(host.Service<IElectronState>().Get<UnstuckReportsState>(UnstuckStatePaths.Reports), Is.EqualTo(
            new UnstuckReportsState(Path.Combine(folder, "last-run.txt"), true, Path.Combine(folder, "history.log"), true)));
        Assert.That(Path.GetDirectoryName(host.Service<SettingsService>().FilePath), Is.EqualTo(folder));
        Assert.That(folder, Is.Not.EqualTo(Path.Combine(VaultPaths.LocalRoot, SettingsService.AppId)));
    }

    [Test]
    public async Task Settings_only_raises_a_notice()
    {
        await using var host = await StartAsync();
        var (socket, _) = await host.HelloAsync(role: "electron");
        using var open = socket;

        await ElectronTestHost.SendAsync(socket,
            new JsonObject { ["jsonrpc"] = "2.0", ["id"] = 100, ["method"] = UnstuckMethodNames.SettingsOpen, ["params"] = new JsonObject() }.ToJsonString());
        while (true)
        {
            var frame = (JsonObject)(await ElectronTestHost.ReceiveAsync(socket, TimeSpan.FromSeconds(5))).Message!;
            if (frame["method"]?.GetValue<string>() != "event.notice") continue;
            Assert.That(frame["params"]!["title"]!.GetValue<string>(), Is.EqualTo("Settings"));
            return;
        }
    }

    [Test]
    public async Task The_recovery_is_canned()
    {
        var result = await new TourRunner(TimeSpan.Zero).RunAsync(RecoveryOptions.Explorer);

        Assert.That(result, Is.EqualTo(new RecoveryResult(TourRunner.Summary, TourRunner.Report, 0)));
    }
}
