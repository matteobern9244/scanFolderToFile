using Avalonia;
using Avalonia.Styling;
using ScanFolderToFile.Core.Abstractions;
using ScanFolderToFile.Core.Models;

namespace ScanFolderToFile.App;

internal interface IThemeService
{
    AppTheme CurrentTheme { get; }

    AppTheme Initialize();

    void ApplyTheme(AppTheme theme);

    AppTheme ToggleTheme();
}

internal sealed class AppThemeService : IThemeService
{
    private readonly IAppPaths _appPaths;
    private readonly IThemePreferenceStore _preferenceStore;
    private readonly Func<Application?> _applicationProvider;

    public AppThemeService(
        IAppPaths appPaths,
        IThemePreferenceStore preferenceStore,
        Func<Application?>? applicationProvider = null)
    {
        _appPaths = appPaths;
        _preferenceStore = preferenceStore;
        _applicationProvider = applicationProvider ?? (() => Application.Current);
    }

    public AppTheme CurrentTheme { get; private set; } = AppTheme.Dark;

    public AppTheme Initialize()
    {
        var theme = _preferenceStore.Load(_appPaths.GetSettingsFilePath());
        CurrentTheme = theme;
        ApplyVariant(theme);
        return theme;
    }

    public void ApplyTheme(AppTheme theme)
    {
        CurrentTheme = theme;
        ApplyVariant(theme);
        _preferenceStore.Save(_appPaths.GetSettingsFilePath(), theme);
    }

    public AppTheme ToggleTheme()
    {
        var nextTheme = CurrentTheme == AppTheme.Light ? AppTheme.Dark : AppTheme.Light;
        ApplyTheme(nextTheme);
        return nextTheme;
    }

    internal static ThemeVariant ToThemeVariant(AppTheme theme)
    {
        return theme == AppTheme.Light ? ThemeVariant.Light : ThemeVariant.Dark;
    }

    private void ApplyVariant(AppTheme theme)
    {
        var application = _applicationProvider();
        if (application is not null)
        {
            application.RequestedThemeVariant = ToThemeVariant(theme);
        }
    }
}
