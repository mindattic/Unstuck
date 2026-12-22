namespace Unstuck.UiHost;

/// <summary>Finds <c>unstuck.ps1</c> for a UiHost that doesn't sit beside it.</summary>
public static class ScriptLocator
{
    private const string ScriptName = "unstuck.ps1";

    /// <summary>Deployed, the UiHost runs from <c>resources\backend\</c> and the script is two folders up, beside
    /// <c>Unstuck.Electron.exe</c>. A dev build (under <c>bin\</c>) uses the repo's own, the nearest one above it. Only
    /// a dev build searches: a deploy that lost its script must say so, not run one from some folder above.</summary>
    public static string Find(string baseDirectory)
    {
        var deployed = Path.GetFullPath(Path.Combine(baseDirectory, "..", "..", ScriptName));
        if (File.Exists(deployed) || !baseDirectory.Contains(@"\bin\", StringComparison.OrdinalIgnoreCase)) return deployed;

        for (var folder = new DirectoryInfo(baseDirectory); folder is not null; folder = folder.Parent)
        {
            var candidate = Path.Combine(folder.FullName, ScriptName);
            if (File.Exists(candidate)) return candidate;
        }
        return deployed;
    }
}
