using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;

namespace ricaun.Revit.Installation.Settings.RevitWindowRestore;

internal static class RevitWindowRestore
{
    private const string RunHiddenCommand = "/runhidden";
    private const string Application = "RevitWindowRestore";

    public static Process StartRevitWindowRestoreWhenRunHidden(this Process process, RevitInstallation revitInstallation)
    {
        if (process is null)
            return process;

        var hasRunHidden = process.StartInfo.Arguments
            .IndexOf(RunHiddenCommand, StringComparison.OrdinalIgnoreCase) >= 0;

        if (!hasRunHidden)
            return process;

        Start(process.Id, revitInstallation.Version);

        return process;
    }

    public static Process Start(int hostPid, int revitVersion)
    {
        var exePath = GetRevitWindowRestoreExe();
        if (!File.Exists(exePath))
            return null;

        var info = new ProcessStartInfo
        {
            FileName = exePath,
            Arguments = $"{hostPid} {revitVersion}",
            UseShellExecute = false,
            CreateNoWindow = true,
            WindowStyle = ProcessWindowStyle.Hidden,
            RedirectStandardOutput = true,
        };
        var process = Process.Start(info);
        return process;
    }


    internal static string GetRevitWindowRestoreExe()
    {
        if (!OperatingSystem.IsWindows())
            return null;

        var assembly = typeof(RevitWindowRestore).Assembly;
        var versionFolder =
            assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion?.Split('+')[0] ??
            assembly.GetName().Version.ToString();

        var path = Path.Combine(Path.GetTempPath(), Application, versionFolder);

        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);

        var exePath = Path.Combine(path, $"{Application}.exe");
        if (File.Exists(exePath))
            return exePath;

        try
        {
            var zipPath = assembly.GetEmbeddedResourceToFile($"{Application}.zip",
            Path.Combine(path, $"{Application}.zip"));

            ZipFile.ExtractToDirectory(zipPath, path);
            try { File.Delete(zipPath); } catch { }

            exePath = Path.Combine(path, $"{Application}.exe");
            if (File.Exists(exePath))
                return exePath;
        }
        catch { }

        return null;
    }
}
