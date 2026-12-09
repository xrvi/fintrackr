using Avalonia;
using Avalonia.Styling;
using FinTrackr.Models;

namespace FinTrackr.Services;

/// <summary>Byter tema (ljust/mörkt/system) för hela appen.</summary>
public static class ThemeService
{
    public static void Apply(AppTheme theme)
    {
        if (Application.Current is null)
            return;

        Application.Current.RequestedThemeVariant = theme switch
        {
            AppTheme.Light => ThemeVariant.Light,
            AppTheme.Dark  => ThemeVariant.Dark,
            _              => ThemeVariant.Default, // följ operativsystemet
        };
    }
}