using System;
using System.Diagnostics;

namespace ricaun.Revit.Installation.Settings;

internal static class RevitWindowSettingsExtension
{
    private const string RunHiddenCommand = "/runhidden";

    public static Process ForceRevitWindowSettingsWhenRunHidden(this Process process, RevitInstallation revitInstallation)
    {
        if (process is null)
            return process;

        var hasRunHidden = process.StartInfo.Arguments
            .IndexOf(RunHiddenCommand, StringComparison.OrdinalIgnoreCase) >= 0;

        if (!hasRunHidden)
            return process;

        var windowSettings = RevitWindowSettings.Capture(revitInstallation.Version);
        process.EnableRaisingEvents = true;
        process.Exited += (s, e) =>
        {
            windowSettings.Restore();
        };
        return process;
    }
}