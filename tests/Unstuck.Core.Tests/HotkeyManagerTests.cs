using NUnit.Framework;
using Unstuck.Core.Hotkeys;

namespace Unstuck.Core.Tests;

/// <summary>The registration bookkeeping and retry, over a fake registrar: no real hotkey is taken.</summary>
public class HotkeyManagerTests
{
    private const uint ControlAlt = 0x0003;
    private static readonly HotkeyGesture F12 = new(HotkeyModifiers.Control, 0x7B);
    private static readonly HotkeyGesture MediaStop = new(HotkeyModifiers.None, VirtualKeys.MediaStop);

    private FakeRegistrar registrar = null!;
    private HotkeyManager manager = null!;
    private List<HotkeyGesture> failures = null!;

    [SetUp]
    public void SetUp()
    {
        registrar = new FakeRegistrar();
        manager = new HotkeyManager(registrar);
        failures = [];
        manager.RegistrationFailed += failures.Add;
    }

    [TearDown]
    public void TearDown()
    {
        manager.Dispose();
        registrar.Dispose();
    }

    [Test]
    public void Break_is_registered_as_Pause_and_as_Cancel()
    {
        Assert.That(manager.RegisterBuiltIn(), Is.True);

        Assert.That(registrar.Held.Values, Is.EquivalentTo(new[] { (ControlAlt, VirtualKeys.Pause), (ControlAlt, VirtualKeys.Cancel) }));
        Assert.That(manager.BuiltInActive, Is.True);
        Assert.That(manager.BuiltInExtraActive, Is.False);
    }

    [Test]
    public void Break_is_active_when_only_one_of_its_two_codes_is_free()
    {
        registrar.Taken.Add((ControlAlt, VirtualKeys.Pause));

        Assert.That(manager.RegisterBuiltIn(), Is.True);
        Assert.That(manager.BuiltInActive, Is.True);
        Assert.That(failures, Is.Empty);
    }

    [Test]
    public void A_held_permanent_hotkey_is_reported_once_and_retried_until_free()
    {
        registrar.Taken.Add((ControlAlt, VirtualKeys.U));

        Assert.That(manager.RegisterBuiltInExtra(), Is.False);
        manager.RetryWaiting();
        Assert.That(failures, Is.EqualTo(new[] { HotkeyGesture.BuiltInExtra }), "once per outage");
        Assert.That(manager.BuiltInExtraActive, Is.False);

        registrar.Taken.Clear();
        var changes = 0;
        manager.Changed += () => changes++;
        manager.RetryWaiting();
        Assert.That(manager.BuiltInExtraActive, Is.True);
        Assert.That(changes, Is.EqualTo(1));

        manager.RetryWaiting();
        Assert.That(changes, Is.EqualTo(1), "nothing left to retry");
    }

    [Test]
    public void A_new_extra_hotkey_replaces_the_old_one_and_leaves_the_permanent_ones()
    {
        manager.RegisterBuiltInExtra();
        manager.RegisterCurrent(F12);
        Assert.That(manager.RegisterCurrent(MediaStop), Is.True);
        Assert.That(registrar.Held.Values, Is.EquivalentTo(new[] { (ControlAlt, VirtualKeys.U), (0u, VirtualKeys.MediaStop) }));

        manager.Unregister();
        Assert.That(manager.CurrentActive, Is.False);
        Assert.That(manager.BuiltInExtraActive, Is.True);
    }

    [Test]
    public void A_taken_extra_hotkey_is_reported_and_not_active()
    {
        registrar.Taken.Add(((uint)HotkeyModifiers.Control, 0x7B));

        Assert.That(manager.RegisterCurrent(F12), Is.False);
        Assert.That(failures, Is.EqualTo(new[] { F12 }));
        Assert.That(manager.CurrentActive, Is.False);
    }

    [Test]
    public void A_permanent_hotkey_as_the_extra_one_takes_nothing_and_fails_nothing()
    {
        manager.RegisterBuiltInExtra();

        Assert.That(manager.RegisterCurrent(HotkeyGesture.BuiltInExtra), Is.True);
        Assert.That(registrar.Held, Has.Count.EqualTo(1));
        Assert.That(failures, Is.Empty);
    }

    [Test]
    public void Only_a_registered_id_raises_HotkeyPressed()
    {
        var presses = 0;
        manager.HotkeyPressed += () => presses++;
        manager.RegisterCurrent(F12);
        var id = registrar.Held.Keys.Single();

        registrar.Press(id);
        manager.Unregister();
        registrar.Press(id);

        Assert.That(presses, Is.EqualTo(1));
    }

    [Test]
    public void Dispose_releases_everything()
    {
        manager.RegisterBuiltIn();
        manager.RegisterBuiltInExtra();
        manager.RegisterCurrent(F12);

        manager.Dispose();

        Assert.That(registrar.Held, Is.Empty);
        Assert.That(registrar.Disposed, Is.True);
        Assert.That(manager.RegisterBuiltIn(), Is.False);
    }

    private sealed class FakeRegistrar : IHotkeyRegistrar
    {
        /// <summary>Chords another app holds.</summary>
        public HashSet<(uint Modifiers, uint VirtualKey)> Taken { get; } = [];
        public Dictionary<int, (uint Modifiers, uint VirtualKey)> Held { get; } = [];
        public bool Disposed { get; private set; }

        public event Action<int>? Pressed;

        public bool Register(int id, uint modifiers, uint virtualKey) =>
            !Taken.Contains((modifiers, virtualKey)) && !Held.ContainsValue((modifiers, virtualKey)) && Held.TryAdd(id, (modifiers, virtualKey));

        public void Unregister(int id) => Held.Remove(id);

        public void Press(int id) => Pressed?.Invoke(id);

        public void Dispose() => Disposed = true;
    }
}
