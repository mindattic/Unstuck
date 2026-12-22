using System.Text.Json.Nodes;
using Unstuck.Contract;

namespace Unstuck.UiHost.Tests;

public class ReportsAndSettingsTests
{
    private UiHostFixture fixture = null!;

    [SetUp]
    public async Task SetUp() => fixture = await UiHostFixture.StartAsync();

    [TearDown]
    public async Task TearDown() => await fixture.DisposeAsync();

    private Task<bool> OpenAsync(string which) => fixture.OkAsync(UnstuckMethodNames.ReportsOpen, new JsonObject { ["which"] = which });

    [Test]
    public async Task The_reports_state_follows_the_files()
    {
        Assert.That(fixture.State<UnstuckReportsState>(UnstuckStatePaths.Reports),
            Is.EqualTo(new UnstuckReportsState(fixture.Reports.LastReport, false, fixture.Reports.History, false)));

        await File.WriteAllTextAsync(fixture.Reports.LastReport, "report");
        await fixture.StateAsync<UnstuckReportsState>(UnstuckStatePaths.Reports, s => s is { LastReportExists: true, HistoryExists: false });

        File.Delete(fixture.Reports.LastReport);
        await fixture.StateAsync<UnstuckReportsState>(UnstuckStatePaths.Reports, s => !s.LastReportExists);
    }

    [Test]
    public async Task Open_opens_the_report_asked_for()
    {
        await File.WriteAllTextAsync(fixture.Reports.LastReport, "report");
        await File.WriteAllTextAsync(fixture.Reports.History, "history");

        Assert.That(await OpenAsync("last"), Is.True);
        Assert.That(await OpenAsync("history"), Is.True);
        Assert.That(fixture.Desktop.Opened, Is.EqualTo(new[] { fixture.Reports.LastReport, fixture.Reports.History }));
    }

    [Test]
    public async Task Open_without_a_report_says_so()
    {
        Assert.That(await OpenAsync("last"), Is.False);
        Assert.That((await fixture.EventAsync(UnstuckEventNames.Notice))["title"]!.GetValue<string>(), Is.EqualTo("No report yet"));
    }

    [Test]
    public async Task Open_that_fails_warns_with_the_reason()
    {
        await File.WriteAllTextAsync(fixture.Reports.LastReport, "report");
        fixture.Desktop.OpenError = "access denied";

        Assert.That(await OpenAsync("last"), Is.False);
        var notice = await fixture.EventAsync(UnstuckEventNames.Notice);
        Assert.That(notice["title"]!.GetValue<string>(), Is.EqualTo("Couldn't open the report"));
        Assert.That(notice["text"]!.GetValue<string>(), Is.EqualTo("access denied"));
        Assert.That(notice["kind"]!.GetValue<string>(), Is.EqualTo("warning"));
    }

    [Test]
    public async Task Settings_open_Vault_or_say_it_is_not_installed()
    {
        Assert.That(await fixture.OkAsync(UnstuckMethodNames.SettingsOpen), Is.True);

        fixture.Desktop.VaultInstalled = false;
        Assert.That(await fixture.OkAsync(UnstuckMethodNames.SettingsOpen), Is.False);
        Assert.That((await fixture.EventAsync(UnstuckEventNames.Notice))["title"]!.GetValue<string>(), Is.EqualTo("MindAttic Vault isn't installed"));
    }
}
