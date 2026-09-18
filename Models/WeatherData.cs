namespace WindowsWeather.Models;

public class WeatherData
{
    public LocationItem Location { get; set; } = new();
    public DateTime LastUpdated { get; set; } = DateTime.Now;

    // Current conditions
    public double CurrentTemp { get; set; }
    public double CurrentFeelsLike { get; set; }
    public double CurrentHumidity { get; set; }
    public double CurrentWindSpeed { get; set; }
    public int CurrentWindDirection { get; set; }
    public string CurrentWindDirectionCompass { get; set; } = "N";
    public double CurrentWindGusts { get; set; }
    public double CurrentPressure { get; set; }
    public double CurrentUvIndex { get; set; }
    public double CurrentVisibility { get; set; }
    public double CurrentDewPoint { get; set; }
    public int CurrentCloudCover { get; set; }
    public int CurrentWeatherCode { get; set; }
    public string CurrentWeatherDescription { get; set; } = "Clear Sky";
    public string CurrentWeatherIconGlyph { get; set; } = "\uE706";
    public bool IsDay { get; set; } = true;

    // Forecast collections
    public List<HourlyWeatherItem> HourlyForecast { get; set; } = new();
    public List<DailyWeatherItem> DailyForecast { get; set; } = new();

    // Additional weather modules
    public AirQualityData AirQuality { get; set; } = new();
    public SunMoonData SunMoon { get; set; } = new();
    public HistoricalTrendData? HistoricalTrends { get; set; }
    public List<WeatherAlertItem> Alerts { get; set; } = new();

    // Metadata
    public bool IsOfflineFallback { get; set; } = false;
    public string DataSource { get; set; } = "Open-Meteo";

    // Formatted presentation properties
    public string FormattedCurrentTemp => $"{Math.Round(CurrentTemp)}°";
    public string FormattedFeelsLike => $"Feels like {Math.Round(CurrentFeelsLike)}°";
    public string FormattedHumidity => $"{Math.Round(CurrentHumidity)}%";
    public string FormattedWindSpeed => $"{Math.Round(CurrentWindSpeed)} km/h {CurrentWindDirectionCompass}";
    public string FormattedPressure => $"{Math.Round(CurrentPressure)} hPa";
    public string FormattedUvIndex => $"{CurrentUvIndex:F1}";
    public string FormattedVisibility => $"{CurrentVisibility:F1} km";
    public string FormattedDewPoint => $"{Math.Round(CurrentDewPoint)}°";
    public string FormattedCloudCover => $"{CurrentCloudCover}%";
    public string FormattedLastUpdated => LastUpdated.ToString("h:mm tt");
}
