using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WindowsWeather.Helpers;
using WindowsWeather.Models;
using WindowsWeather.Services;

namespace WindowsWeather.ViewModels;

public enum HourlyCategory
{
    Overview,
    Precip,
    Wind,
    Aqi,
    Humidity,
    Cloud,
    Pressure,
    Uv,
    Visibility,
    FeelsLike
}

public partial class ForecastViewModel : ObservableObject
{
    private readonly IWeatherService _weatherService;
    private readonly ISettingsService _settingsService;

    [ObservableProperty]
    private WeatherData? _weather;

    [ObservableProperty]
    private LocationItem? _location;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private HourlyCategory _selectedCategory = HourlyCategory.Overview;

    [ObservableProperty]
    private int _selectedDayIndex = 0;

    [ObservableProperty]
    private ObservableCollection<HourlyWeatherItem> _filteredHourlyItems = new();

    [ObservableProperty]
    private ObservableCollection<DailyWeatherItem> _dailyItems = new();

    // 12 Detail Cards Properties
    [ObservableProperty]
    private string _feelsLikeDominantFactor = "Humidity is making it feel slightly warmer";

    [ObservableProperty]
    private string _windBeaufortScale = "Moderate Breeze (Force 4)";

    [ObservableProperty]
    private double _windDirectionDegrees = 210;

    [ObservableProperty]
    private string _uvRiskLevel = "Moderate";

    [ObservableProperty]
    private string _visibilityRating = "Clear & Excellent";

    [ObservableProperty]
    private string _pressureTrend = "Steady";

    [ObservableProperty]
    private double _cloudCoverPercent = 25;

    [ObservableProperty]
    private double _humidityPercent = 58;

    [ObservableProperty]
    private double _sunProgressAngle = 120; // 0 to 180 deg for arc visual

    [ObservableProperty]
    private string _daylightSummary = "12h 30m of daylight";

    public ForecastViewModel(IWeatherService weatherService, ISettingsService settingsService)
    {
        _weatherService = weatherService;
        _settingsService = settingsService;
    }

    public ForecastViewModel() : this(new WeatherService(), SettingsService.Instance)
    {
    }

    public async Task InitializeAsync(LocationItem? location = null)
    {
        Location = location ?? MainViewModel.Current?.SelectedLocation ?? WeatherService.GetPredefinedCities()[0];
        await LoadForecastAsync();
    }

    [RelayCommand]
    public async Task LoadForecastAsync()
    {
        if (Location == null) return;
        IsLoading = true;
        try
        {
            Weather = await _weatherService.GetWeatherDataAsync(Location);
            DailyItems.Clear();
            foreach (var d in Weather.DailyForecast)
            {
                DailyItems.Add(d);
            }

            UpdateFilteredHourly();
            UpdateDetailCards();
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public void SelectHourlyCategory(string categoryName)
    {
        if (Enum.TryParse<HourlyCategory>(categoryName, true, out var cat))
        {
            SelectedCategory = cat;
            UpdateFilteredHourly();
        }
    }

    [RelayCommand]
    public void SelectDay(int index)
    {
        if (index >= 0 && index < DailyItems.Count)
        {
            SelectedDayIndex = index;
            UpdateFilteredHourly();
        }
    }

    private void UpdateFilteredHourly()
    {
        if (Weather == null || Weather.HourlyForecast == null) return;

        FilteredHourlyItems.Clear();
        var targetDate = DateTime.Today.AddDays(SelectedDayIndex);
        var dayHours = Weather.HourlyForecast
            .Where(h => h.Time.Date == targetDate.Date)
            .ToList();

        if (dayHours.Count == 0)
        {
            // fallback to first 24 items
            dayHours = Weather.HourlyForecast.Take(24).ToList();
        }

        foreach (var h in dayHours)
        {
            FilteredHourlyItems.Add(h);
        }
    }

    private void UpdateDetailCards()
    {
        if (Weather == null) return;

        // 1. Feels like dominant factor
        var diff = Weather.CurrentFeelsLike - Weather.CurrentTemp;
        if (Math.Abs(diff) < 1.0)
            FeelsLikeDominantFactor = "Similar to the actual temperature.";
        else if (diff > 0)
            FeelsLikeDominantFactor = "Humidity makes it feel warmer.";
        else
            FeelsLikeDominantFactor = "Wind chill is making it feel cooler.";

        // 2. Wind Beaufort Scale
        var speed = Weather.CurrentWindSpeed;
        WindDirectionDegrees = Weather.CurrentWindDirection;
        WindBeaufortScale = speed switch
        {
            < 1 => "Calm (Force 0)",
            < 6 => "Light Air (Force 1)",
            < 12 => "Light Breeze (Force 2)",
            < 20 => "Gentle Breeze (Force 3)",
            < 29 => "Moderate Breeze (Force 4)",
            < 39 => "Fresh Breeze (Force 5)",
            < 50 => "Strong Breeze (Force 6)",
            < 62 => "High Wind (Force 7)",
            _ => "Gale Force (Force 8+)"
        };

        // 3. UV Risk Level
        var uv = Weather.CurrentUvIndex;
        UvRiskLevel = uv switch
        {
            < 3 => "Low",
            < 6 => "Moderate",
            < 8 => "High",
            < 11 => "Very High",
            _ => "Extreme"
        };

        // 4. Visibility Rating
        var vis = Weather.CurrentVisibility;
        VisibilityRating = vis switch
        {
            > 10 => "Clear & Excellent",
            > 5 => "Good Visibility",
            > 2 => "Moderate Mist/Haze",
            _ => "Poor / Foggy"
        };

        // 5. Pressure Trend
        PressureTrend = Weather.CurrentPressure >= 1013.25 ? "High / Rising" : "Low / Falling";

        // 6. Cloud & Humidity
        CloudCoverPercent = Weather.CurrentCloudCover;
        HumidityPercent = Weather.CurrentHumidity;

        // 7. Sun Arc & Daylight
        if (Weather.SunMoon != null)
        {
            SunProgressAngle = (Weather.SunMoon.SunAltitudePercent / 100.0) * 180.0;
            DaylightSummary = $"{Weather.SunMoon.DaylightDurationFormatted} of daylight today";
        }
    }
}
