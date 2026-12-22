using System.Text.Json.Nodes;
using Unstuck.Contract;
using Unstuck.Core.Recovery;

namespace Unstuck.UiHost.Tests;

public class RecoveryTests
{
    private UiHostFixture fixture = null!;

    [SetUp]
    public async Task SetUp() => fixture = await UiHostFixture.StartAsync();

    [TearDown]
    public async Task TearDown() => await fixture.DisposeAsync();

    private Task<bool> RunAsync(bool check = false, bool explorer = false, bool hooks = false, bool overlays = false) =>
        fixture.OkAsync(UnstuckMethodNames.RecoveryRun,
            new JsonObject { ["check"] = check, ["explorer"] = explorer, ["hooks"] = hooks, ["overlays"] = overlays });

    private UnstuckRecoveryState State => fixture.State<UnstuckRecoveryState>(UnstuckStatePaths.Recovery);

    [Test]
    public void Starts_idle_with_no_result() => Assert.That(State, Is.EqualTo(new UnstuckRecoveryState(false, null)));

    [Test]
    public async Task A_run_is_running_until_it_finishes_with_its_result()
    {
        await File.WriteAllTextAsync(fixture.Reports.LastReport, "report");
        Assert.That(await RunAsync(), Is.True);
        Assert.That(State.Running, Is.True);

        fixture.Runner.Finish("restarted Explorer", exitCode: 0, needsAttention: true);
        var finished = await fixture.EventAsync(UnstuckEventNames.RecoveryFinished);

        Assert.That(finished["summary"]!.GetValue<string>(), Is.EqualTo("restarted Explorer"));
        Assert.That(State, Is.EqualTo(new UnstuckRecoveryState(false,
            new Contract.RecoveryResult("restarted Explorer", 0, NeedsAttention: true, Check: false, ReportExists: true))));
    }

    [Test]
    public async Task The_switches_reach_the_script()
    {
        await RunAsync(explorer: true, hooks: true, overlays: true);
        fixture.Runner.Finish("done");
        await fixture.EventAsync(UnstuckEventNames.RecoveryFinished);
        await RunAsync(check: true);
        fixture.Runner.Finish("checked");
        var finished = await fixture.EventAsync(UnstuckEventNames.RecoveryFinished);

        Assert.That(fixture.Runner.Runs, Is.EqualTo(new[]
        {
            RecoveryOptions.Explorer | RecoveryOptions.Hooks | RecoveryOptions.Overlays,
            RecoveryOptions.Check,
        }));
        Assert.That(finished["check"]!.GetValue<bool>(), Is.True);
        Assert.That(finished["reportExists"]!.GetValue<bool>(), Is.False);
    }

    [Test]
    public async Task A_second_run_is_refused_while_one_is_going()
    {
        await RunAsync();

        Assert.That(await RunAsync(), Is.False);
        Assert.That(fixture.Runner.Runs, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task A_run_within_the_cooldown_is_refused_and_never_shows_as_running()
    {
        fixture.Runner.Cooldown = true;

        Assert.That(await RunAsync(), Is.False);
        Assert.That(State.Running, Is.False);
    }

    [Test]
    public async Task A_run_that_throws_reports_it_and_the_next_one_can_start()
    {
        await RunAsync();
        fixture.Runner.Fail("boom");

        Assert.That((await fixture.EventAsync(UnstuckEventNames.RecoveryFailed))["message"]!.GetValue<string>(), Is.EqualTo("boom"));
        Assert.That(State.Running, Is.False);
        Assert.That(await RunAsync(), Is.True);
    }
}
