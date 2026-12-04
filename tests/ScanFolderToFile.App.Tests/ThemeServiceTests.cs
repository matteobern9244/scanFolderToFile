using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Styling;
using AwesomeAssertions;
using ScanFolderToFile.App;
using ScanFolderToFile.Core.Abstractions;
using ScanFolderToFile.Core.Constants;
using ScanFolderToFile.Core.Models;
using ScanFolderToFile.Core.Services;

namespace ScanFolderToFile.App.Tests;

public sealed class ThemeServiceTests : IDisposable
{
    private readonly string _tempRoot;

    public ThemeServiceTests()
    {
        _tempRoot = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(_tempRoot);
    }

    [AvaloniaFact]
    public void App_Initialize_DefaultsToDarkAndProvidesDistinctThemePalettes()
    {
        var appPaths = new MacAppPaths(_tempRoot);
        var store = new JsonThemePreferenceStore();
        var app = new App(appPaths, store);

        app.Initialize();

        app.RequestedThemeVariant.Should().Be(ThemeVariant.Dark);
        app.Resources.TryGetResource("WindowBackgroundBrush", ThemeVariant.Dark, out var darkBrush).Should().BeTrue();
        app.Resources.TryGetResource("WindowBackgroundBrush", ThemeVariant.Light, out var lightBrush).Should().BeTrue();
        darkBrush.Should().BeOfType<SolidColorBrush>();
        lightBrush.Should().BeOfType<SolidColorBrush>();
        ((SolidColorBrush)darkBrush!).Color.Should().NotBe(((SolidColorBrush)lightBrush!).Color);
    }

    [AvaloniaFact]
    public void App_Initialize_RestoresPersistedLightThemeAndFallsBackOnCorruptSettings()
    {
        var appPaths = new MacAppPaths(_tempRoot);
        var store = new JsonThemePreferenceStore();
        store.Save(appPaths.GetSettingsFilePath(), AppTheme.Light);

        var lightApp = new App(appPaths, store);
        lightApp.Initialize();
        lightApp.RequestedThemeVariant.Should().Be(ThemeVariant.Light);

        File.WriteAllText(appPaths.GetSettingsFilePath(), "{corrupt");
        var fallbackApp = new App(appPaths, store);
        fallbackApp.Initialize();
        fallbackApp.RequestedThemeVariant.Should().Be(ThemeVariant.Dark);
    }

    [AvaloniaFact]
    public void AppThemeService_ToggleAndNullApplicationProvider_WorkCorrectly()
    {
        var appPaths = new MacAppPaths(_tempRoot);
        var store = new JsonThemePreferenceStore();
        var targetApp = new App(appPaths, store);
        targetApp.Initialize();

        var service = new AppThemeService(appPaths, store, () => targetApp);
        service.Initialize().Should().Be(AppTheme.Dark);
        targetApp.RequestedThemeVariant.Should().Be(ThemeVariant.Dark);

        service.ToggleTheme().Should().Be(AppTheme.Light);
        service.CurrentTheme.Should().Be(AppTheme.Light);
        targetApp.RequestedThemeVariant.Should().Be(ThemeVariant.Light);
        store.Load(appPaths.GetSettingsFilePath()).Should().Be(AppTheme.Light);

        service.ToggleTheme().Should().Be(AppTheme.Dark);
        service.CurrentTheme.Should().Be(AppTheme.Dark);
        targetApp.RequestedThemeVariant.Should().Be(ThemeVariant.Dark);
        store.Load(appPaths.GetSettingsFilePath()).Should().Be(AppTheme.Dark);

        var headlessService = new AppThemeService(appPaths, store, () => null);
        headlessService.Initialize().Should().Be(AppTheme.Dark);
        headlessService.ApplyTheme(AppTheme.Light);
        store.Load(appPaths.GetSettingsFilePath()).Should().Be(AppTheme.Light);
    }

    [AvaloniaFact]
    public void MainWindow_LightThemeMenuSwitch_TogglesThemeVariantAndPersistsChoice()
    {
        var appPaths = new MacAppPaths(_tempRoot);
        var store = new JsonThemePreferenceStore();
        var targetApp = new App(appPaths, store);
        targetApp.Initialize();
        var themeService = new AppThemeService(appPaths, store, () => targetApp);
        themeService.Initialize();

        var window = new MainWindow(AppServiceFactory.Create(appPaths, themeService));
        var rootMenu = NativeMenu.GetMenu(window);
        rootMenu.Should().NotBeNull();
        var otherMenu = rootMenu!.Items
            .OfType<NativeMenuItem>()
            .Single(item => item.Header == AppStrings.Ui.MenuOtherHeader)
            .Menu;
        otherMenu.Should().NotBeNull();

        var lightThemeMenuItem = otherMenu!.Items
            .OfType<NativeMenuItem>()
            .Single(item => item.Header == AppStrings.Ui.MenuLightTheme);

        lightThemeMenuItem.ToggleType.Should().Be(MenuItemToggleType.CheckBox);
        lightThemeMenuItem.IsChecked.Should().BeFalse();

        ((INativeMenuItemExporterEventsImplBridge)lightThemeMenuItem).RaiseClicked();
        lightThemeMenuItem.IsChecked.Should().BeTrue();
        targetApp.RequestedThemeVariant.Should().Be(ThemeVariant.Light);
        store.Load(appPaths.GetSettingsFilePath()).Should().Be(AppTheme.Light);

        ((INativeMenuItemExporterEventsImplBridge)lightThemeMenuItem).RaiseClicked();
        lightThemeMenuItem.IsChecked.Should().BeFalse();
        targetApp.RequestedThemeVariant.Should().Be(ThemeVariant.Dark);
        store.Load(appPaths.GetSettingsFilePath()).Should().Be(AppTheme.Dark);
    }

    [AvaloniaFact]
    public void MainWindow_WhenStartedInLightTheme_ChecksLightThemeMenuItem()
    {
        var appPaths = new MacAppPaths(_tempRoot);
        var store = new JsonThemePreferenceStore();
        store.Save(appPaths.GetSettingsFilePath(), AppTheme.Light);
        var targetApp = new App(appPaths, store);
        targetApp.Initialize();
        var themeService = new AppThemeService(appPaths, store, () => targetApp);
        themeService.Initialize();

        var window = new MainWindow(AppServiceFactory.Create(appPaths, themeService));
        var otherMenu = NativeMenu.GetMenu(window)!.Items
            .OfType<NativeMenuItem>()
            .Single(item => item.Header == AppStrings.Ui.MenuOtherHeader)
            .Menu!;
        var lightThemeMenuItem = otherMenu.Items
            .OfType<NativeMenuItem>()
            .Single(item => item.Header == AppStrings.Ui.MenuLightTheme);

        lightThemeMenuItem.IsChecked.Should().BeTrue();
        targetApp.RequestedThemeVariant.Should().Be(ThemeVariant.Light);
    }

    [AvaloniaFact]
    public void Windows_DoNotOverrideApplicationThemeVariant()
    {
        var appPaths = new MacAppPaths(_tempRoot);
        var themeService = new AppThemeService(appPaths, new JsonThemePreferenceStore());
        var mainWindow = new MainWindow(AppServiceFactory.Create(appPaths, themeService));
        var filterWindow = new FilterWindow();
        var historyWindow = new HistoryWindow();
        var utilitiesWindow = new UtilitiesWindow();
        var duplicatesWindow = new DuplicatesWindow(Array.Empty<DuplicateFileGroup>(), new MacExternalLauncher());
        var editorWindow = new EditorWindow(null, string.Empty, new MacExternalLauncher(), new MacPrintService());
        var printPreviewWindow = new PrintPreviewWindow();

        Window[] windows = [mainWindow, filterWindow, historyWindow, utilitiesWindow, duplicatesWindow, editorWindow, printPreviewWindow];
        foreach (var window in windows)
        {
            window.RequestedThemeVariant.Should().Be(ThemeVariant.Default);
        }
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempRoot))
        {
            Directory.Delete(_tempRoot, recursive: true);
        }
    }
}
