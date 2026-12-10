using Microsoft.Win32;
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace ricaun.Revit.Installation.Settings;

/// <summary>
/// RevitWindowSettings
/// </summary>
/// <remarks>
/// Based: https://github.com/Nice3point/RevitUnit/issues/135
/// </remarks>
public sealed class RevitWindowSettings : IDisposable
{
    private const string RegistryPath = @"Software\Autodesk\Revit\Autodesk Revit {0}\App";
    private const string IniSection = "Windows";
    private const string IniKey = "Maximized";
    private const string RegistryValue = "windowPlacement";
    private const string WindowPlacementStartsWith = "30000,";
    private string _registryPath;
    private string _iniPath;
    private bool _hasWindowPlacement;
    private object _windowPlacement;
    private bool _hasMaximized;
    private string _maximized;
    private bool _restored;

    private static string GetIniPath(int year)
    {
        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Autodesk",
            "Revit",
            $"Autodesk Revit {year}",
            "Revit.ini");
    }

    private RevitWindowSettings(int year)
    {
        if (!OperatingSystem.IsWindows())
            return;

        InitializeRecord(year);
    }

    /// <summary>
    /// Captures the current Revit window settings for the specified year.
    /// </summary>
    /// <param name="year">The year of the Revit version.</param>
    /// <returns>A <see cref="RevitWindowSettings"/> instance containing the captured settings.</returns>
    public static RevitWindowSettings Capture(int year)
    {
        return new RevitWindowSettings(year);
    }

    /// <summary>
    /// Restores the captured Revit window settings.
    /// </summary>
    public void Dispose()
    {
        Restore();
    }

    /// <summary>
    /// Restores the captured Revit window settings.
    /// </summary>
    public void Restore()
    {
        if (_restored)
            return;

        _restored = true;

        if (!OperatingSystem.IsWindows())
            return;

        RestoreWindowPlacement();
        RestoreMaximized();
    }

    private void InitializeRecord(int year)
    {
        if (!OperatingSystem.IsWindows())
            return;

        _registryPath = string.Format(RegistryPath, year);
        _iniPath = GetIniPath(year);

        using (var key = Registry.CurrentUser.OpenSubKey(_registryPath))
        {
            _windowPlacement = key?.GetValue(
                RegistryValue, null, RegistryValueOptions.DoNotExpandEnvironmentNames);

            _hasWindowPlacement = _windowPlacement is string placement &&
                !placement.StartsWith(WindowPlacementStartsWith, StringComparison.Ordinal);
        }

        var value = ReadIniValue(_iniPath, IniSection, IniKey);

        _hasMaximized = value != null;
        _maximized = value;
    }

    private void RestoreWindowPlacement()
    {
        if (!OperatingSystem.IsWindows())
            return;

        using (var key = Registry.CurrentUser.OpenSubKey(_registryPath, writable: true))
        {
            if (key == null)
                return;

            if (_hasWindowPlacement)
            {
                key.SetValue(
                    RegistryValue,
                    _windowPlacement,
                    RegistryValueKind.String);
            }
            else
            {
                key.DeleteValue(RegistryValue, throwOnMissingValue: false);
            }
        }
    }

    private void RestoreMaximized()
    {
        if (!File.Exists(_iniPath))
            return;

        if (_hasMaximized)
        {
            WritePrivateProfileString(
                IniSection, IniKey, _maximized, _iniPath);
        }
        else
        {
            // Delete the key if it did not exist before the test.
            WritePrivateProfileString(
                IniSection, IniKey, null, _iniPath);
        }

        // Flush the Windows INI cache.
        WritePrivateProfileString(null, null, null, _iniPath);
    }

    private static string ReadIniValue(
        string path, string section, string key)
    {
        if (!File.Exists(path))
            return null;

        var buffer = new StringBuilder(1024);

        var length = GetPrivateProfileString(
            section, key, string.Empty,
            buffer, (uint)buffer.Capacity, path);

        var value = buffer.ToString();

        return length == 0 ? null : value;
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode,
        SetLastError = true)]
    private static extern uint GetPrivateProfileString(
        string section,
        string key,
        string defaultValue,
        StringBuilder returnedString,
        uint size,
        string fileName);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode,
        SetLastError = true)]
    private static extern bool WritePrivateProfileString(
        string section,
        string key,
        string value,
        string fileName);
}