using Nuke.Common;
using Nuke.Common.IO;
using ricaun.Nuke.Components;

public interface ICompileBeforeRelease : ICompileBefore
{
    string IHazCompileBefore.Name => "RevitWindowRestore";
    Target CompileBeforeRelease => _ => _
        .TriggeredBy(CompileBefore)
        .Before(Compile)
        .Executes(() =>
        {
            var projects = GetProjects();
            var mainDirectory = MainProject.Directory;
            var directory = mainDirectory / "Settings" / "RevitWindowRestore";
            if (!directory.Exists())
            {
                Serilog.Log.Error($"Directory not found: {directory}");
            }
            foreach (var project in projects)
            {
                var releaseDirectory = GetReleaseDirectory(MainProject);
                Serilog.Log.Information($"Copying files from {releaseDirectory} to {directory}");
                var files = Globbing.GlobFiles(releaseDirectory, "**/*.zip");
                foreach (var file in files)
                {
                    Serilog.Log.Information($"Copying {file} to {directory}");
                    file.CopyToDirectory(directory, ExistsPolicy.FileOverwriteIfNewer);
                }
            }
        });
}