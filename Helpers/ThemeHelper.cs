using System;
using Microsoft.UI.Xaml;
using WindowsWeather.Models;

namespace WindowsWeather.Helpers;

public static class ThemeHelper
{
    public static FrameworkElement? RootElement { get; set; }

    public static void ApplyTheme(AppThemePreference preference)
    {
        if (RootElement == null) return;

        RootElement.RequestedTheme = preference switch
        {
            AppThemePreference.Light => ElementTheme.Light,
            AppThemePreference.Dark => ElementTheme.Dark,
            _ => ElementTheme.Default
        };
    }
}
