using System.Text.Json.Nodes;
using Unstuck.Contract;
using Unstuck.Core.Hotkeys;
using Unstuck.Core.Recovery;

namespace Unstuck.UiHost.Tests;

public class HotkeysTests
{
    private const uint F12 = 0x7B;
    private UiHostFixture? fixture;

    [TearDown]
    public async Task TearDown()
    {
        if (fixture is not null) await fixture.DisposeAsync();
        fixture = null;
    }

    private async Task<UiHostFixture> StartAsync(string? hotkey = null, bool registerHotkeys = true, Action<UiHostFixture>? arrange = null) =>
        fixture = await UiHostFixture.StartAsync(hotkey, registerHotkeys, arrange);

    private static UnstuckHotkeysState State(UiHostFixture host) => host.State<UnstuckHotkeysState>(UnstuckStatePaths.Hotkeys);

    private static async Task<(string? Settings, string? Display, string? Error)> ValidateAsync(UiHostFixture host, string key, params string[] modifiers)
    {
        var result = await host.CallAsync(UnstuckMethodNames.HotkeysValidate,
            new JsonObject { ["modifiers"] = new JsonArray([.. modifiers.Select(m => JsonValue.Create(m))]), ["key"] = key });
        return (result["gesture"]?["settings"]?.GetValue<string>(), result["gesture"]?["display"]?.GetValue<string>(), result["error"]?.GetValue<string>());
    }

    [Test]
    public async Task Start_takes_the_permanent_hotkeys_and_the_saved_one()
    {
        var host = await StartAsync("Control+Shift+F12");

        var state = State(host);
        Assert.That(state.BuiltIn, Is.EqualTo(new Hotkey(new Gesture("Control+Alt+Pause", "Ctrl+Alt+Break"), Active: true)));
        Assert.That(state.BuiltInExtra, Is.EqualTo(new Hotkey2(new Gesture("Control+Alt+U", "Ctrl+Alt+U"), Active: true)));
        Assert.That(state.Alternate, Is.EqualTo(new Hotkey3(new Gesture("Control+Shift+F12", "Ctrl+Shift+F12"), Active: true)));
    }

    [TestCase(null)]
    [TestCase("not a key")]
    [TestCase("Control+Alt+U")]
    public async Task No_alternate_when_it_is_unset_unreadable_or_a_permanent_one(string? saved) =>
        Assert.That(State(await StartAsync(saved)).Alternate, Is.Null);

    [Test]
    public async Task A_hotkey_another_app_holds_is_inactive()
    {
        var host = await StartAsync(arrange: f => f.Registrar.Taken.Add(VirtualKeys.U));

        Assert.That(State(host).BuiltInExtra.Active, Is.False);
        Assert.That(State(host).BuiltIn.Active, Is.True);
    }

    [Test]
    public async Task A_press_runs_the_plain_recovery()
    {
        var host = await StartAsync();

        host.Registrar.Press(VirtualKeys.U);

        Assert.That(host.Runner.Runs, Is.EqualTo(new[] { RecoveryOptions.None }));
        Assert.That(host.State<UnstuckRecoveryState>(UnstuckStatePaths.Recovery).Running, Is.True);
    }

    [Test]
    public async Task SetAlternate_saves_registers_and_notifies()
    {
        var host = await StartAsync();

        Assert.That(await host.OkAsync(UnstuckMethodNames.HotkeysSetAlternate, new JsonObject { ["gesture"] = "Control+Shift+F12" }), Is.True);

        var notice = await host.EventAsync(UnstuckEventNames.Notice);
        Assert.That(notice["title"]!.GetValue<string>(), Is.EqualTo("Alternate hotkey set"));
        Assert.That(notice["text"]!.GetValue<string>(), Is.EqualTo("Ctrl+Shift+F12 now runs recovery too."));
        await host.StateAsync<UnstuckHotkeysState>(UnstuckStatePaths.Hotkeys, s => s.Alternate is { Active: true });
        Assert.That(host.Registrar.Held.Values, Does.Contain(F12));
        using var settings = UiHostFixture.OpenSettings();
        Assert.That(settings.Load().HotkeyGesture, Is.EqualTo("Control+Shift+F12"));
    }

    [TestCase("Control+Alt+U")]
    [TestCase("U")]
    [TestCase("nonsense")]
    public async Task SetAlternate_refuses_what_validate_would_and_saves_nothing(string gesture)
    {
        var host = await StartAsync("Control+F12");

        Assert.That(await host.OkAsync(UnstuckMethodNames.HotkeysSetAlternate, new JsonObject { ["gesture"] = gesture }), Is.False);
        using var settings = UiHostFixture.OpenSettings();
        Assert.That(settings.Load().HotkeyGesture, Is.EqualTo("Control+F12"));
    }

    [Test]
    public async Task ClearAlternate_removes_it_and_notifies()
    {
        var host = await StartAsync("Control+F12");

        Assert.That(await host.OkAsync(UnstuckMethodNames.HotkeysClearAlternate), Is.True);

        Assert.That((await host.EventAsync(UnstuckEventNames.Notice))["title"]!.GetValue<string>(), Is.EqualTo("Alternate hotkey cleared"));
        await host.StateAsync<UnstuckHotkeysState>(UnstuckStatePaths.Hotkeys, s => s.Alternate is null);
        Assert.That(host.Registrar.Held.Values, Does.Not.Contain(F12));
    }

    [Test]
    public async Task An_alternate_another_app_holds_raises_hotkeyUnavailable()
    {
        var host = await StartAsync(arrange: f => f.Registrar.Taken.Add(F12));

        await host.OkAsync(UnstuckMethodNames.HotkeysSetAlternate, new JsonObject { ["gesture"] = "Control+F12" });

        var unavailable = await host.EventAsync(UnstuckEventNames.HotkeyUnavailable);
        Assert.That(unavailable["gesture"]!["display"]!.GetValue<string>(), Is.EqualTo("Ctrl+F12"));
        Assert.That(unavailable["permanent"]!.GetValue<bool>(), Is.False);
    }

    [Test]
    public async Task Validate_answers_as_the_capture_window_did()
    {
        var host = await StartAsync();

        Assert.That(await ValidateAsync(host, "F12", "control", "windows"), Is.EqualTo(("Control+Windows+F12", "Ctrl+Win+F12", (string?)null)));
        Assert.That((await ValidateAsync(host, "MediaPlayPause")).Error, Is.Null);
        Assert.That((await ValidateAsync(host, "U")).Error,
            Is.EqualTo("Needs at least one modifier (Ctrl/Alt/Shift/Win), unless it's a media or volume key."));
        Assert.That((await ValidateAsync(host, "Pause", "control", "alt")).Error,
            Is.EqualTo("Ctrl+Alt+Break is already a permanent hotkey - pick another."));
        Assert.That(await ValidateAsync(host, "NoSuchKey", "control"), Is.EqualTo(((string?)null, (string?)null, (string?)null)));
    }

    [Test]
    public async Task A_tour_shows_the_hotkeys_without_taking_them()
    {
        var host = await StartAsync("Control+F12", registerHotkeys: false);

        Assert.That(host.Registrar.Held, Is.Empty);
        Assert.That(State(host).BuiltIn.Active, Is.False);
        Assert.That(State(host).Alternate!.Active, Is.False);
    }
}
