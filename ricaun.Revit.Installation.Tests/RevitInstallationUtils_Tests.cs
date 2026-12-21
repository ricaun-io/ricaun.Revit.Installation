using NUnit.Framework;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;

namespace ricaun.Revit.Installation.Tests
{
    public class RevitInstallationUtils_Tests
    {
        [Test]
        public void InstalledRevit_Test_Count()
        {
            foreach (var installedRevit in RevitInstallationUtils.InstalledRevit)
            {
                var count = RevitInstallationUtils.InstalledRevit.Count(e => e.Version == installedRevit.Version);
                Console.WriteLine($"{installedRevit} : {count}");
                Assert.That(count, Is.EqualTo(1));
            }
        }

        [Test]
        public void InstalledRevit_Test_Show()
        {
            foreach (var installedRevit in RevitInstallationUtils.InstalledRevit)
            {
                Console.WriteLine(installedRevit);
                foreach (var process in installedRevit.GetProcesses())
                {
                    Console.WriteLine($"\t {process} {process.Id}");
                }
            }
        }

        [Test]
        public void InstalledRevit_Test_Show_NoCompornent()
        {
            foreach (var installedRevit in RevitInstallationUtils.GetRevitInstallations())
            {
                Console.WriteLine(installedRevit);
                foreach (var process in installedRevit.GetProcesses())
                {
                    Console.WriteLine($"\t {process} {process.Id}");
                }
            }
        }

        [Test]
        [Explicit]
        public void InstalledRevit_Start_LastVersion()
        {
            var InstalledRevits = RevitInstallationUtils.InstalledRevit;
            var installedRevit = InstalledRevits.LastOrDefault();
            if (installedRevit is not null)
            {
                installedRevit.Start();
            }
        }

        [Test]
        [Explicit]
        [Ignore("This test will start Revit")]
        public void InstalledRevit_Test_Start()
        {
            var InstalledRevits = RevitInstallationUtils.InstalledRevit;
            var installedRevit = InstalledRevits.LastOrDefault();
            //foreach (var installedRevit in InstalledRevits)
            if (installedRevit is not null)
            {
                if (installedRevit.TryGetProcess(out Process process) == false)
                {
                    Console.WriteLine($"{installedRevit}: Start");
                    var forceToExited = false;
                    process = installedRevit.Start();
                    process.ErrorDataReceived += (s, e) =>
                    {
                        Console.WriteLine(e.Data);
                        forceToExited = true;
                    };
                    process.Exited += (s, e) =>
                    {
                        forceToExited = true;
                    };

                    for (int i = 0; i < 60; i++)
                    {
                        Console.WriteLine($"{installedRevit}: Wait {i}");
                        Thread.Sleep(1000);
                        if (forceToExited) break;
                    }

                    if (!process.HasExited)
                    {
                        process.Kill();
                        Console.WriteLine($"{installedRevit}: Kill");
                    }

                    Thread.Sleep(5000);
                }
            }
        }

        /// <summary>
        /// Copies the RevitAddin.Close files to the specified destination directory.
        /// </summary>
        /// <param name="destinationDirectory">The directory to copy the addin files to.</param>
        /// <remarks>
        /// The RevitAddin.Close.Revit.Application registers the Idling event to close Revit in the next idle event.
        /// </remarks>
        private static void Copy_RevitAddin_Close(string destinationDirectory)
        {
            Directory.CreateDirectory(destinationDirectory);
            var directory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            try
            {
                File.Copy(Path.Combine(directory, "Addins", "RevitAddin.Close.addin"), Path.Combine(destinationDirectory, "RevitAddin.Close.addin"), true);
                File.Copy(Path.Combine(directory, "Addins", "RevitAddin.Close.dll"), Path.Combine(destinationDirectory, "RevitAddin.Close.dll"), true);
            }
            catch { }
        }

        public static int[] GetRevitVersions()
        {
            return RevitInstallationUtils.InstalledRevit.Select(e => e.Version).ToArray();
        }

        [Test]
        [Explicit]
        [TestCaseSource(nameof(GetRevitVersions))]
        //[Ignore("This test will start Revit")]
        public void InstalledRevit_Test_StartWithJournal_Hidden(int version)
        {
            if (RevitInstallationUtils.InstalledRevit.TryGetRevitInstallation(version, out var revitInstallation) == false)
            {
                Assert.Ignore($"Revit {version} is not installed.");
                return;
            }

            var setting = Settings.RevitWindowSettings.Capture(version);
            var windowPlacement = setting.GetRegistryWindowPlacement(out bool isWindowPlacementHidden);
            Console.WriteLine(windowPlacement);
            Assert.IsFalse(isWindowPlacementHidden);

            string workingDirectory = Path.Combine(Path.GetTempPath(), "_RevitInstallation_Test_", $"{version}");
            Directory.CreateDirectory(workingDirectory);
            Copy_RevitAddin_Close(workingDirectory);

            var arguments = "/language ENU /runhidden /nosplash";
            var process = revitInstallation.StartWithJournal((info) =>
            {
                info.UseShellExecute = false;
            }, workingDirectory, arguments);
            Console.WriteLine($"{revitInstallation}: StartWithJournal {workingDirectory} {arguments}");
            process.WaitForExit(60000);
            if (!process.HasExited)
            {
                process.Kill();
                Assert.Fail($"{revitInstallation}: Kill Process, RevitAddin.Close.dll failed to close Revit.");
            }

            Thread.Sleep(1000);
            windowPlacement = setting.GetRegistryWindowPlacement(out isWindowPlacementHidden);
            Console.WriteLine(windowPlacement);
            Assert.IsFalse(isWindowPlacementHidden);
        }

        [Test]
        [Explicit]
        [Ignore("This test will start Revit")]
        public void InstalledRevit_Test_StartWithJournal()
        {
            var InstalledRevits = RevitInstallationUtils.InstalledRevit;
            var installedRevit = InstalledRevits.LastOrDefault();
            if (installedRevit is not null)
            {
                if (installedRevit.TryGetProcess(out Process process) == false)
                {
                    string workingDirectory = Path.Combine(Path.GetTempPath(), "_RevitInstallation_Test_");
                    Directory.CreateDirectory(workingDirectory);
                    Console.WriteLine($"{installedRevit}: StartWithJournal {workingDirectory}");
                    var forceToExited = false;
                    process = installedRevit.StartWithJournal(workingDirectory);
                    process.ErrorDataReceived += (s, e) =>
                    {
                        Console.WriteLine(e.Data);
                        forceToExited = true;
                    };
                    process.Exited += (s, e) =>
                    {
                        forceToExited = true;
                    };

                    for (int i = 0; i < 60; i++)
                    {
                        Console.WriteLine($"{installedRevit}: Wait {i}");
                        Thread.Sleep(1000);
                        if (forceToExited) break;
                    }

                    if (!process.HasExited)
                    {
                        process.Kill();
                        Console.WriteLine($"{installedRevit}: Kill");
                    }

                    Thread.Sleep(5000);
                }
            }
        }
    }
}