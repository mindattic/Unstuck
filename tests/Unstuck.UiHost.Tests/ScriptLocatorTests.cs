namespace Unstuck.UiHost.Tests;

public class ScriptLocatorTests
{
    private string root = "";

    [SetUp]
    public void SetUp() => root = Directory.CreateDirectory(Path.Combine(TestVaultRoots.Root, "script-" + Guid.NewGuid().ToString("N"))).FullName;

    private string Folder(params string[] parts) => Directory.CreateDirectory(Path.Combine([root, .. parts])).FullName + Path.DirectorySeparatorChar;

    [Test]
    public void Deployed_it_is_beside_the_Electron_exe()
    {
        var script = Path.Combine(root, "unstuck.ps1");
        File.WriteAllText(script, "");

        Assert.That(ScriptLocator.Find(Folder("resources", "backend")), Is.EqualTo(script));
    }

    [Test]
    public void A_dev_build_uses_the_repos_own()
    {
        var script = Path.Combine(root, "unstuck.ps1");
        File.WriteAllText(script, "");

        Assert.That(ScriptLocator.Find(Folder("src", "Unstuck.UiHost", "bin", "Debug", "net10.0-windows")), Is.EqualTo(script));
    }

    [Test]
    public void A_deploy_without_its_script_does_not_take_one_from_a_folder_above()
    {
        File.WriteAllText(Path.Combine(root, "unstuck.ps1"), "");

        Assert.That(ScriptLocator.Find(Folder("Apps", "Unstuck", "resources", "backend")),
            Is.EqualTo(Path.Combine(root, "Apps", "Unstuck", "unstuck.ps1")));
    }
}
