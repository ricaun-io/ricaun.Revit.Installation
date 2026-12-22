using ricaun.Revit.Installation.Settings;
using System.Diagnostics;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("RevitWindowRestore.exe <hostPid> <RevitVersion>");

        if (args.Length < 2)
        {
            Console.WriteLine("Insufficient arguments provided.");
            return;
        }

        Console.WriteLine($"RevitWindowRestore started with arguments: {string.Join(", ", args)}");
        var hostPid = args.Length > 0 && int.TryParse(args[0], out var pid) ? pid : -1;
        var revitVersion = args.Length > 1 && int.TryParse(args[1], out var year) ? year : -1;

        if (revitVersion < 0)
        {
            Console.WriteLine("Invalid Revit version.");
            return;
        }

        try
        {
            using (Process process = Process.GetProcessById(hostPid))
            {
                var revitWindowSettings = RevitWindowSettings.Capture(revitVersion);
                var windowPlacement = revitWindowSettings.GetRegistryWindowPlacement(out bool isWindowPlacementHidden);
                Console.WriteLine($"Window Placement: {windowPlacement}, Is Hidden: {isWindowPlacementHidden}");
                process.WaitForExit();
                revitWindowSettings.Restore();
                windowPlacement = revitWindowSettings.GetRegistryWindowPlacement(out isWindowPlacementHidden);
                Console.WriteLine($"Restore Window Placement: {windowPlacement}, Is Hidden: {isWindowPlacementHidden}");
            }
        }
        catch (ArgumentException)
        {
            Console.WriteLine($"Host process with PID {hostPid} does not exist.");
        }
    }
}