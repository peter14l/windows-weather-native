using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WindowsWeather.Models;
using WindowsWeather.Services;

namespace WindowsWeather.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IWeatherService _weatherService;
    private readonly ISettingsService _settingsService;

    [ObservableProperty]
    private LocationItem? _selectedLocation;

    [ObservableProperty]
    private WeatherData? _currentWeather;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private ObservableCollection<LocationItem> _searchSuggestions = new();

    [ObservableProperty]
    private ObservableCollection<LocationItem> _savedLocations = new();

    [ObservableProperty]
    private bool _isCelsius = true;

    [ObservableProperty]
    private string _temperatureUnitLabel = "°C";

    [ObservableProperty]
    private bool _isDarkMode = true;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public static MainViewModel? Current { get; private set; }

    public MainViewModel(IWeatherService weatherService, ISettingsService settingsService)
    {
        _weatherService = weatherService;
        _settingsService = settingsService;
        Current = this;

        LoadInitialSettings();
    }

    public MainViewModel() : this(new WeatherService(), SettingsService.Instance)
    {
    }

    private void LoadInitialSettings()
    {
        var settings = _settingsService.Settings;
        IsCelsius = settings.TemperatureUnit == TemperatureUnit.Celsius;
        TemperatureUnitLabel = IsCelsius ? "°C" : "°F";
        
        SavedLocations.Clear();
        foreach (var loc in settings.SavedLocations)
        {
            SavedLocations.Add(loc);
        }

        SelectedLocation = settings.DefaultLocation ?? (SavedLocations.Count > 0 ? SavedLocations[0] : WeatherService.GetPredefinedCities()[0]);
    }

    public async Task InitializeWithCurrentLocationAsync()
    {
        try
        {
            StatusMessage = "Detecting location...";
            var locationService = new LocationService();
            var detected = await locationService.GetCurrentLocationAsync();
            if (detected != null)
            {
                SelectedLocation = detected;
                bool exists = false;
                foreach (var l in SavedLocations)
                {
                    if (l.Name.Equals(detected.Name, StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true;
                        break;
                    }
                }
                if (!exists)
                {
                    SavedLocations.Insert(0, detected);
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[MainViewModel] Geolocation failed: {ex.Message}");
        }

        await RefreshAsync();
    }

    [RelayCommand]
    public async Task RefreshAsync()
    {
        if (SelectedLocation == null) return;
        IsLoading = true;
        StatusMessage = "Updating forecast...";
        try
        {
            CurrentWeather = await _weatherService.GetWeatherDataAsync(SelectedLocation, forceRefresh: true);
            SelectedLocation.CurrentTemp = CurrentWeather.CurrentTemp;
            SelectedLocation.ConditionText = CurrentWeather.CurrentWeatherDescription;
            SelectedLocation.WeatherIconGlyph = CurrentWeather.CurrentWeatherIconGlyph;
            StatusMessage = $"Updated at {DateTime.Now:h:mm tt}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Update failed: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task SelectLocationAsync(LocationItem location)
    {
        if (location == null) return;
        SelectedLocation = location;
        await RefreshAsync();
    }

    [RelayCommand]
    public async Task SearchQueryChangedAsync(string query)
    {
        SearchQuery = query;
        if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < 2)
        {
            SearchSuggestions.Clear();
            return;
        }

        try
        {
            var results = await _weatherService.SearchLocationsAsync(query);
            SearchSuggestions.Clear();
            foreach (var r in results)
            {
                SearchSuggestions.Add(r);
            }
        }
        catch
        {
            SearchSuggestions.Clear();
        }
    }

    [RelayCommand]
    public async Task AddLocationToSavedAsync(LocationItem location)
    {
        if (location == null) return;
        if (!SavedLocations.Contains(location))
        {
            location.IsFavorite = true;
            SavedLocations.Add(location);
            _settingsService.Settings.SavedLocations.Add(location);
            _settingsService.SaveSettings();
        }
        await SelectLocationAsync(location);
    }

    [RelayCommand]
    public void RemoveLocationFromSaved(LocationItem location)
    {
        if (location == null) return;
        SavedLocations.Remove(location);
        _settingsService.Settings.SavedLocations.Remove(location);
        _settingsService.SaveSettings();
    }

    [RelayCommand]
    public void ToggleTemperatureUnit()
    {
        IsCelsius = !IsCelsius;
        TemperatureUnitLabel = IsCelsius ? "°C" : "°F";
        _settingsService.Settings.TemperatureUnit = IsCelsius ? TemperatureUnit.Celsius : TemperatureUnit.Fahrenheit;
        _settingsService.SaveSettings();
    }

    [RelayCommand]
    public void ToggleTheme()
    {
        IsDarkMode = !IsDarkMode;
        _settingsService.Settings.Theme = IsDarkMode ? AppThemePreference.Dark : AppThemePreference.Light;
        _settingsService.SaveSettings();
    }
}
