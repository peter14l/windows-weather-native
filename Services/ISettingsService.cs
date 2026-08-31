using WindowsWeather.Models;

namespace WindowsWeather.Services;

public interface ISettingsService
{
    AppSettings CurrentSettings { get; }
    AppSettings Settings { get; }
    event EventHandler? SettingsChanged;

    Task<AppSettings> LoadSettingsAsync();
    void LoadSettings();
    Task SaveSettingsAsync(AppSettings? settings = null);
    void SaveSettings();
    Task AddFavoriteLocationAsync(LocationItem location);
    Task RemoveFavoriteLocationAsync(LocationItem location);
    Task SetDefaultLocationAsync(LocationItem location);
    Task UpdateUnitsAsync(TemperatureUnit tempUnit, WindSpeedUnit windUnit, PressureUnit pressureUnit, DistanceUnit distanceUnit);
}
