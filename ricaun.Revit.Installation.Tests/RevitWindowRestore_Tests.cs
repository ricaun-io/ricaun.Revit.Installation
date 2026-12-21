using NUnit.Framework;
using ricaun.Revit.Installation.Settings.RevitWindowRestore;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace ricaun.Revit.Installation.Tests
{
    public class RevitWindowRestore_Tests
    {
        [Test]
        public void RevitWindowRestore_Test()
        {
            var process = RevitWindowRestore.Start(-1, 2025);
            process.BeginOutputReadLine();
            process.OutputDataReceived += (sender, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                    Console.WriteLine($"RevitWindowRestore: {e.Data}");
            };
            Thread.Sleep(1000);
        }
    }
}