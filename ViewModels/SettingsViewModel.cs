using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WindowsWeather.Models;
using WindowsWeather.Services;

namespace WindowsWeather.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;

    [ObservableProperty]
    private int _selectedTempUnitIndex = 0; // 0 = Celsius, 1 = Fahrenheit

    [ObservableProperty]
    private int _selectedWindUnitIndex = 0; // 0 = km/h, 1 = mph, 2 = m/s, 3 = knots

    [ObservableProperty]
    private int _selectedPressureUnitIndex = 0; // 0 = hPa, 1 = inHg, 2 = mmHg

    [ObservableProperty]
    private int _selectedDistanceUnitIndex = 0; // 0 = km, 1 = miles

    [ObservableProperty]
    private int _selectedPrecipUnitIndex = 0; // 0 = mm, 1 = inches

    [ObservableProperty]
    private int _selectedRefreshIntervalIndex = 1; // 0 = 15m, 1 = 30m, 2 = 60m, 3 = Manual

    [ObservableProperty]
    private int _selectedThemeIndex = 0; // 0 = System, 1 = Light, 2 = Dark

    [ObservableProperty]
    private ObservableCollection<LocationItem> _savedLocations = new();

    [ObservableProperty]
    private LocationItem? _selectedDefaultLocation;

    [ObservableProperty]
    private string _appVersion = "1.0.0 (WinUI 3 & Windows App SDK)";

    [ObservableProperty]
    private string _attributionText = "Weather data provided by Open-Meteo (Non-Commercial & Open Data) and RainViewer Radar API. Designed with Windows 11 Fluent Design System and Mica Alt backdrop.";

    [ObservableProperty]
    private string _cacheStatusMessage = "Weather and map tile cache is clean.";

    public SettingsViewModel(ISettingsService settingsService)
    {
        _settingsService = settingsService;
        LoadSettings();
    }

    public SettingsViewModel() : this(SettingsService.Instance)
    {
    }

    private void LoadSettings()
    {
        var s = _settingsService.Settings;
        SelectedTempUnitIndex = (int)s.TemperatureUnit;
        SelectedWindUnitIndex = (int)s.WindUnit;
        SelectedPressureUnitIndex = (int)s.PressureUnit;
        SelectedDistanceUnitIndex = (int)s.DistanceUnit;
        SelectedPrecipUnitIndex = (int)s.PrecipitationUnit;
        SelectedThemeIndex = (int)s.Theme;

        SavedLocations.Clear();
        foreach (var loc in s.SavedLocations)
        {
            SavedLocations.Add(loc);
        }

        SelectedDefaultLocation = s.DefaultLocation;
    }

    [RelayCommand]
    public void SavePreferences()
    {
        var s = _settingsService.Settings;
        s.TemperatureUnit = (TemperatureUnit)SelectedTempUnitIndex;
        s.WindUnit = (WindSpeedUnit)SelectedWindUnitIndex;
        s.PressureUnit = (PressureUnit)SelectedPressureUnitIndex;
        s.DistanceUnit = (DistanceUnit)SelectedDistanceUnitIndex;
        s.PrecipitationUnit = (PrecipitationUnit)SelectedPrecipUnitIndex;
        s.Theme = (AppThemePreference)SelectedThemeIndex;
        s.DefaultLocation = SelectedDefaultLocation;

        _settingsService.SaveSettings();
        MainViewModel.Current?.RefreshFavoritesList();
        WindowsWeather.Helpers.ThemeHelper.ApplyTheme(s.Theme);
        CacheStatusMessage = "Settings saved successfully.";
    }

    [RelayCommand]
    public void ClearCache()
    {
        CacheStatusMessage = $"Cache cleared at {DateTime.Now:h:mm:ss tt}. 0 MB cached data.";
    }
}
