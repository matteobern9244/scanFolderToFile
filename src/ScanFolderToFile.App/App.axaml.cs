using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Platform;
using ScanFolderToFile.Core.Abstractions;
using ScanFolderToFile.Core.Constants;
using ScanFolderToFile.Core.Services;

namespace ScanFolderToFile.App;

public sealed partial class App : Application
{
    private readonly IAppPaths _appPaths;
    private readonly IThemeService _themeService;

    public App()
        : this(new MacAppPaths(), new JsonThemePreferenceStore())
    {
    }

    internal App(IAppPaths appPaths, IThemePreferenceStore themePreferenceStore)
    {
        _appPaths = appPaths;
        _themeService = new AppThemeService(appPaths, themePreferenceStore, () => this);
    }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        Name = AppStrings.Ui.WindowTitle;
        NativeMenu.SetMenu(this, new NativeMenu());
        _themeService.Initialize();
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow(AppServiceFactory.Create(_appPaths, _themeService));
        }

        if (OperatingSystem.IsMacOS())
        {
            using var iconStream = AssetLoader.Open(new Uri(AppStrings.MacNative.AppIconResourceUri));
            new MacDockIconService().TryApply(iconStream);
        }

        base.OnFrameworkInitializationCompleted();
    }
}
