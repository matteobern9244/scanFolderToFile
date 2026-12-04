using AwesomeAssertions;
using ScanFolderToFile.Core.Constants;
using ScanFolderToFile.Core.Models;
using ScanFolderToFile.Core.Services;
using ScanFolderToFile.Core.Tests.TestSupport;

namespace ScanFolderToFile.Core.Tests;

public sealed class ThemePreferenceStoreTests
{
    [Fact]
    public void Load_WhenSettingsFileIsMissingOrBlank_ReturnsDark()
    {
        using var directory = TestEnvironment.CreateTemporaryDirectory();
        var store = new JsonThemePreferenceStore();
        var missingPath = Path.Combine(directory.Path, AppStrings.Files.SettingsFileName);

        store.Load(string.Empty).Should().Be(AppTheme.Dark);
        store.Load("   ").Should().Be(AppTheme.Dark);
        store.Load(missingPath).Should().Be(AppTheme.Dark);
    }

    [Fact]
    public void Save_ThenLoad_RoundTripsLightAndDarkThemes()
    {
        using var directory = TestEnvironment.CreateTemporaryDirectory();
        var store = new JsonThemePreferenceStore();
        var nestedPath = Path.Combine(directory.Path, "nested", AppStrings.Files.SettingsFileName);

        store.Save(nestedPath, AppTheme.Light);
        store.Load(nestedPath).Should().Be(AppTheme.Light);

        store.Save(nestedPath, AppTheme.Dark);
        store.Load(nestedPath).Should().Be(AppTheme.Dark);
    }

    [Fact]
    public void Save_WithInvalidEnumValue_StoresDark()
    {
        using var directory = TestEnvironment.CreateTemporaryDirectory();
        var store = new JsonThemePreferenceStore();
        var settingsPath = Path.Combine(directory.Path, AppStrings.Files.SettingsFileName);

        store.Save(settingsPath, (AppTheme)999);

        store.Load(settingsPath).Should().Be(AppTheme.Dark);
    }

    [Fact]
    public void Save_WithRelativeFileNameWithoutDirectory_WritesFile()
    {
        using var directory = TestEnvironment.CreateTemporaryDirectory();
        var store = new JsonThemePreferenceStore();
        var originalDirectory = Directory.GetCurrentDirectory();
        try
        {
            Directory.SetCurrentDirectory(directory.Path);

            store.Save(AppStrings.Files.SettingsFileName, AppTheme.Light);

            store.Load(AppStrings.Files.SettingsFileName).Should().Be(AppTheme.Light);
        }
        finally
        {
            Directory.SetCurrentDirectory(originalDirectory);
        }
    }

    [Fact]
    public void Save_WithBlankPath_ThrowsArgumentException()
    {
        var store = new JsonThemePreferenceStore();

        var action = () => store.Save(" ", AppTheme.Light);

        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Load_WhenSettingsFileIsCorruptNullOrUndefinedEnum_ReturnsDark()
    {
        using var directory = TestEnvironment.CreateTemporaryDirectory();
        var store = new JsonThemePreferenceStore();
        var settingsPath = Path.Combine(directory.Path, AppStrings.Files.SettingsFileName);

        File.WriteAllText(settingsPath, "{not-valid-json");
        store.Load(settingsPath).Should().Be(AppTheme.Dark);

        File.WriteAllText(settingsPath, "null");
        store.Load(settingsPath).Should().Be(AppTheme.Dark);

        File.WriteAllText(settingsPath, "{\"theme\": 99}");
        store.Load(settingsPath).Should().Be(AppTheme.Dark);
    }

    [Fact]
    public void Load_WhenSettingsFileIsUnreadable_ReturnsDark()
    {
        using var directory = TestEnvironment.CreateTemporaryDirectory();
        var store = new JsonThemePreferenceStore();
        var unreadablePath = Path.Combine(directory.Path, "unreadable.json");
        File.WriteAllText(unreadablePath, "{\"theme\":\"Light\"}");

        using var exclusiveLock = new FileStream(unreadablePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        var loaded = store.Load(directory.Path);

        loaded.Should().Be(AppTheme.Dark);
    }
}
