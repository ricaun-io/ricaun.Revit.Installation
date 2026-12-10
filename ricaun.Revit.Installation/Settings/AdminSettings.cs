using ricaun.Revit.Installation.Json;
using System;
using System.IO;
using System.Linq;

namespace ricaun.Revit.Installation.Settings;

internal class AdminSettings
{
    public bool DisableAllAddIns { get; set; } = true;
    public AddInManifestAdminSettings[] AddInManifestAdminSettings { get; set; }

    public static string Save(string folderPath, string addinPath, params Guid[] guids)
    {
        return Save(folderPath, new AddInManifestAdminSettings
        {
            Path = addinPath,
            AddInItemAdminSettings = guids.Select(g => new AddInItemAdminSettings
            {
                AddInId = g,
                LoadOption = AddInItemAdminLoadOptions.AlwaysEnabled
            }).ToArray()
        });
    }

    public static Guid[] GetAddInIds(string addinFile)
    {
        return System.Xml.Linq.XDocument.Load(addinFile)
            .Descendants("AddInId")
            .Select(x => Guid.TryParse(x.Value, out var guid) ? (Guid?)guid : null)
            .Where(x => x.HasValue)
            .Select(x => x.Value)
            .ToArray();
    }

    public static string Save(string folderPath, params AddInManifestAdminSettings[] addInManifestAdminSettings)
    {
        if (addInManifestAdminSettings.Length == 0)
        {
            var addins = Directory.GetFiles(folderPath, "*.addin");
            addInManifestAdminSettings = addins.Select(addin => new AddInManifestAdminSettings
            {
                Path = addin,
                AddInItemAdminSettings = GetAddInIds(addin)
                    .Select(g => new AddInItemAdminSettings
                    {
                        AddInId = g,
                        LoadOption = AddInItemAdminLoadOptions.AlwaysEnabled
                    }).ToArray()
            }).ToArray();
        }

        var adminSettings = new AdminSettings
        {
            AddInManifestAdminSettings = addInManifestAdminSettings
        };
        return adminSettings.Save(folderPath);
    }

    public string Save(string folderPath, string fileName = "AdminSettings.json")
    {
        var json = this.ToJson();
        var path = System.IO.Path.Combine(folderPath, fileName);
        System.IO.File.WriteAllText(path, json);
        return path;
    }
}

internal class AddInManifestAdminSettings
{
    public string Path { get; set; } = string.Empty;
    public AddInItemAdminSettings[] AddInItemAdminSettings { get; set; } = new AddInItemAdminSettings[0];
}

internal class AddInItemAdminSettings
{
    public Guid AddInId { get; set; } = Guid.Empty;
    public AddInItemAdminLoadOptions LoadOption { get; set; } = AddInItemAdminLoadOptions.ManagedByUser;
}

internal enum AddInItemAdminLoadOptions
{
    ManagedByUser,
    AlwaysEnabled,
    AlwaysDisabled
}