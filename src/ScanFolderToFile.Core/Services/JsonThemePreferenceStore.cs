using System.Text.Json;
using ScanFolderToFile.Core.Abstractions;
using ScanFolderToFile.Core.Models;

namespace ScanFolderToFile.Core.Services;

public sealed class JsonThemePreferenceStore : IThemePreferenceStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
    };

    public AppTheme Load(string settingsFilePath)
    {
        if (string.IsNullOrWhiteSpace(settingsFilePath) || !File.Exists(settingsFilePath))
        {
            return AppTheme.Dark;
        }

        try
        {
            var json = File.ReadAllText(settingsFilePath);
            var settings = JsonSerializer.Deserialize<AppSettings>(json, SerializerOptions);
            return settings is not null && Enum.IsDefined(settings.Theme)
                ? settings.Theme
                : AppTheme.Dark;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            return AppTheme.Dark;
        }
    }

    public void Save(string settingsFilePath, AppTheme theme)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(settingsFilePath);

        var settingsDirectory = Path.GetDirectoryName(settingsFilePath);
        if (!string.IsNullOrWhiteSpace(settingsDirectory))
        {
            Directory.CreateDirectory(settingsDirectory);
        }

        var settings = new AppSettings
        {
            Theme = Enum.IsDefined(theme) ? theme : AppTheme.Dark,
        };
        var json = JsonSerializer.Serialize(settings, SerializerOptions);
        File.WriteAllText(settingsFilePath, json);
    }
}
