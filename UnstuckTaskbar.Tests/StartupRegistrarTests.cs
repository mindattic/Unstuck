using NUnit.Framework;
using UnstuckTaskbar.Startup;

namespace UnstuckTaskbar.Tests;

/// <summary>The installed app's startup housekeeping (UNS-T54); split from the hotkey tests by UNS-T56.</summary>
public class StartupRegistrarTests
{
    [TestCase(@"D:\Projects\MindAttic\Unstuck\UnstuckTaskbar\bin\Debug\net10.0-windows\UnstuckTaskbar.exe", true)]
    [TestCase(@"D:\Projects\MindAttic\Unstuck\UnstuckTaskbar\bin\Release\net10.0-windows\win-x64\UnstuckTaskbar.exe", true)]
    [TestCase(@"R:\MindAttic\Apps\Unstuck\Release\UnstuckTaskbar.exe", false)]
    public void Dev_builds_are_detected(string exe, bool expected) =>
        Assert.That(StartupRegistrar.IsDevBuild(exe), Is.EqualTo(expected));
}
