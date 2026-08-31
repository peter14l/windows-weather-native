using System;
using System.Collections.Generic;

namespace WindowsWeather.Models;

public enum TemperatureUnit
{
    Celsius,
    Fahrenheit
}

public enum WindSpeedUnit
{
    Kmh,
    Mph,
    Ms,
    Knots
}

public enum PressureUnit
{
    HPa,
    InHg,
    MmHg
}

public enum DistanceUnit
{
    Kilometers,
    Miles
}

public enum PrecipitationUnit
{
    Millimeters,
    Inches
}

public enum AppThemePreference
{
    System,
    Light,
    Dark
}

public class AppSettings
{
    public TemperatureUnit TemperatureUnit { get; set; } = TemperatureUnit.Celsius;
    public WindSpeedUnit WindUnit { get; set; } = WindSpeedUnit.Kmh;
    public PressureUnit PressureUnit { get; set; } = PressureUnit.HPa;
    public DistanceUnit DistanceUnit { get; set; } = DistanceUnit.Kilometers;
    public PrecipitationUnit PrecipitationUnit { get; set; } = PrecipitationUnit.Millimeters;
    
    public int AutoRefreshMinutes { get; set; } = 30;
    public AppThemePreference Theme { get; set; } = AppThemePreference.System;
    
    public LocationItem? DefaultLocation { get; set; }
    public List<LocationItem> SavedLocations { get; set; } = new();
    
    public bool UseCurrentLocationOnStartup { get; set; } = true;
    public bool EnableWeatherAlertNotifications { get; set; } = true;
    public bool EnableRadarAnimation { get; set; } = true;
    public int RadarLoopSpeedMs { get; set; } = 600;
}
