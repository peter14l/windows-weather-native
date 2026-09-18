using System.Text.Json;
using WindowsWeather.Models;

namespace WindowsWeather.Services;

public class SettingsService : ISettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private static SettingsService? _instance;
    public static SettingsService Instance => _instance ??= new SettingsService();

    private readonly string _settingsFilePath;
    private AppSettings _currentSettings;

    public AppSettings CurrentSettings => _currentSettings;
    public AppSettings Settings => _currentSettings;
    public event EventHandler? SettingsChanged;

    public SettingsService()
    {
        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string appFolder = Path.Combine(localAppData, "WindowsWeather");

        try
        {
            if (!Directory.Exists(appFolder))
            {
                Directory.CreateDirectory(appFolder);
            }
        }
        catch
        {
            appFolder = Path.GetTempPath();
        }

        _settingsFilePath = Path.Combine(appFolder, "weather_settings.json");
        _currentSettings = GetDefaultSettings();
        LoadSettings();
    }

    public async Task<AppSettings> LoadSettingsAsync()
    {
        try
        {
            if (File.Exists(_settingsFilePath))
            {
                string json = await File.ReadAllTextAsync(_settingsFilePath);
                var loaded = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
                if (loaded != null)
                {
                    _currentSettings = loaded;
                    return _currentSettings;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[SettingsService] Failed to load settings: {ex.Message}");
        }

        _currentSettings = GetDefaultSettings();
        await SaveSettingsAsync(_currentSettings);
        return _currentSettings;
    }

    public void LoadSettings()
    {
        try
        {
            if (File.Exists(_settingsFilePath))
            {
                string json = File.ReadAllText(_settingsFilePath);
                var loaded = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
                if (loaded != null)
                {
                    _currentSettings = loaded;
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[SettingsService] Failed to load settings synchronously: {ex.Message}");
        }

        _currentSettings = GetDefaultSettings();
        SaveSettings();
    }

    public async Task SaveSettingsAsync(AppSettings? settings = null)
    {
        try
        {
            if (settings != null)
            {
                _currentSettings = settings;
            }

            string json = JsonSerializer.Serialize(_currentSettings, JsonOptions);
            await File.WriteAllTextAsync(_settingsFilePath, json);
            SettingsChanged?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[SettingsService] Failed to save settings: {ex.Message}");
        }
    }

    public void SaveSettings()
    {
        try
        {
            string json = JsonSerializer.Serialize(_currentSettings, JsonOptions);
            File.WriteAllText(_settingsFilePath, json);
            SettingsChanged?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[SettingsService] Failed to save settings synchronously: {ex.Message}");
        }
    }

    public async Task AddFavoriteLocationAsync(LocationItem location)
    {
        if (location == null) return;

        var existing = _currentSettings.SavedLocations.FirstOrDefault(l =>
            Math.Abs(l.Latitude - location.Latitude) < 0.01 &&
            Math.Abs(l.Longitude - location.Longitude) < 0.01);

        if (existing == null)
        {
            location.IsFavorite = true;
            _currentSettings.SavedLocations.Add(location);
            await SaveSettingsAsync(_currentSettings);
        }
    }

    public async Task RemoveFavoriteLocationAsync(LocationItem location)
    {
        if (location == null) return;

        if (_currentSettings.DefaultLocation != null &&
            Math.Abs(_currentSettings.DefaultLocation.Latitude - location.Latitude) < 0.01 &&
            Math.Abs(_currentSettings.DefaultLocation.Longitude - location.Longitude) < 0.01)
        {
            _currentSettings.DefaultLocation = null;
        }

        var count = _currentSettings.SavedLocations.RemoveAll(l =>
            Math.Abs(l.Latitude - location.Latitude) < 0.01 &&
            Math.Abs(l.Longitude - location.Longitude) < 0.01);

        await SaveSettingsAsync(_currentSettings);
    }

    public async Task SetDefaultLocationAsync(LocationItem location)
    {
        if (location == null) return;
        location.IsFavorite = true;
        _currentSettings.DefaultLocation = location;
        _currentSettings.UseCurrentLocationOnStartup = false;

        var existing = _currentSettings.SavedLocations.FirstOrDefault(l =>
            Math.Abs(l.Latitude - location.Latitude) < 0.01 &&
            Math.Abs(l.Longitude - location.Longitude) < 0.01);

        if (existing == null)
        {
            _currentSettings.SavedLocations.Add(location);
        }
        else
        {
            existing.IsFavorite = true;
        }

        await SaveSettingsAsync(_currentSettings);
    }

    public async Task UpdateUnitsAsync(TemperatureUnit tempUnit, WindSpeedUnit windUnit, PressureUnit pressureUnit, DistanceUnit distanceUnit)
    {
        _currentSettings.TemperatureUnit = tempUnit;
        _currentSettings.WindUnit = windUnit;
        _currentSettings.PressureUnit = pressureUnit;
        _currentSettings.DistanceUnit = distanceUnit;
        await SaveSettingsAsync(_currentSettings);
    }

    public static AppSettings GetDefaultSettings()
    {
        var defaultLoc = new LocationItem
        {
            Name = "Seattle",
            State = "Washington",
            Country = "United States",
            CountryCode = "US",
            Latitude = 47.6062,
            Longitude = -122.3321,
            Timezone = "America/Los_Angeles",
            Elevation = 54,
            IsFavorite = true,
            IsCurrentLocation = false,
            CurrentTemp = 18,
            WeatherIconGlyph = "\uE9BE",
            ConditionText = "Partly Cloudy"
        };

        var newYork = new LocationItem
        {
            Name = "New York",
            State = "New York",
            Country = "United States",
            CountryCode = "US",
            Latitude = 40.7128,
            Longitude = -74.0060,
            Timezone = "America/New_York",
            Elevation = 10,
            IsFavorite = true,
            CurrentTemp = 22,
            WeatherIconGlyph = "\uE706",
            ConditionText = "Sunny"
        };

        var london = new LocationItem
        {
            Name = "London",
            State = "England",
            Country = "United Kingdom",
            CountryCode = "GB",
            Latitude = 51.5074,
            Longitude = -0.1278,
            Timezone = "Europe/London",
            Elevation = 25,
            IsFavorite = true,
            CurrentTemp = 16,
            WeatherIconGlyph = "\uE774",
            ConditionText = "Light Rain"
        };

        var tokyo = new LocationItem
        {
            Name = "Tokyo",
            State = "Tokyo",
            Country = "Japan",
            CountryCode = "JP",
            Latitude = 35.6762,
            Longitude = 139.6503,
            Timezone = "Asia/Tokyo",
            Elevation = 40,
            IsFavorite = true,
            CurrentTemp = 25,
            WeatherIconGlyph = "\uE706",
            ConditionText = "Clear"
        };

        return new AppSettings
        {
            TemperatureUnit = TemperatureUnit.Celsius,
            WindUnit = WindSpeedUnit.Kmh,
            PressureUnit = PressureUnit.HPa,
            DistanceUnit = DistanceUnit.Kilometers,
            PrecipitationUnit = PrecipitationUnit.Millimeters,
            AutoRefreshMinutes = 30,
            Theme = AppThemePreference.System,
            DefaultLocation = null,
            SavedLocations = new List<LocationItem> { newYork, london, tokyo },
            UseCurrentLocationOnStartup = true,
            EnableWeatherAlertNotifications = true,
            EnableRadarAnimation = true,
            RadarLoopSpeedMs = 600
        };
    }
}
