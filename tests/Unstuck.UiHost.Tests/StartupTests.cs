using System.Collections.Concurrent;

namespace Unstuck.UiHost.Tests;

/// <summary>The Start Menu shortcut's upkeep (UNS-T83), over a fake that touches no shortcut or task.</summary>
public class StartupTests
{
    private const string AppExe = @"R:\Apps\Unstuck\Unstuck.Electron.exe";

    [Test]
    public async Task The_shortcut_points_at_the_app_once_the_page_connects()
    {
        var applied = new BlockingCollection<string>();
        await using var fixture = await UiHostFixture.StartAsync(arrange: f => f.Startup = new StartupOptions(AppExe, applied.Add));

        Assert.That(applied.TryTake(out var exe, TimeSpan.FromSeconds(5)), Is.True);
        Assert.That(exe, Is.EqualTo(AppExe));
    }

    [Test]
    public async Task A_failure_reaches_the_page()
    {
        await using var fixture = await UiHostFixture.StartAsync(
            arrange: f => f.Startup = new StartupOptions(AppExe, _ => throw new UnauthorizedAccessException("Access denied.")));

        Assert.That((await fixture.EventAsync("startupFailed"))["message"]!.GetValue<string>(), Is.EqualTo("Access denied."));
    }

    [Test]
    public async Task Without_an_app_path_nothing_is_touched()
    {
        var applied = new ConcurrentQueue<string>();
        await using (await UiHostFixture.StartAsync(arrange: f => f.Startup = new StartupOptions(null, applied.Enqueue)))
            await Task.Delay(200);

        Assert.That(applied, Is.Empty);
    }
}
