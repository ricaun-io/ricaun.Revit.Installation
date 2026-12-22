using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;

namespace ricaun.Revit.Installation.Settings.RevitWindowRestore;

internal static class EmbeddedResourceAssemblyExtensions
{
    public static string GetEmbeddedResourceName(this Assembly assembly, List<string> defaultEndWithNames)
    {
        var names = assembly.GetManifestResourceNames();
        foreach (var defaultEndWithName in defaultEndWithNames)
        {
            if (names.FirstOrDefault(e => e.EndsWith(defaultEndWithName)) is string resourceName)
            {
                return resourceName;
            }
        }
        return null;
    }

    public static string GetEmbeddedResourceName(this Assembly assembly, string defaultEndWithName)
    {
        return assembly.GetManifestResourceNames().FirstOrDefault(e => e.EndsWith(defaultEndWithName));
    }

    public static string GetEmbeddedResourceToFile(this Assembly assembly, string defaultEndWithName, string filePath)
    {
        var stream = assembly.GetEmbeddedResourceStream(defaultEndWithName);
        if (stream is null) return null;
        using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
        stream.CopyTo(fileStream);
        return filePath;
    }

    public static Stream GetEmbeddedResourceStream(this Assembly assembly, string defaultEndWithName)
    {
        var resourceName = assembly.GetEmbeddedResourceName(defaultEndWithName);
        if (resourceName is null) return null;
        return assembly.GetManifestResourceStream(resourceName);
    }

    public static string GetEmbeddedResourceString(this Assembly assembly, string defaultEndWithName)
    {
        var resourceName = assembly.GetEmbeddedResourceName(defaultEndWithName);
        if (resourceName is null) return null;
        using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream is null) return null;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
