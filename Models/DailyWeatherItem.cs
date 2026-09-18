namespace WindowsWeather.Models;

public class DailyWeatherItem
{
    public DateTime Date { get; set; }
    public string DayOfWeek { get; set; } = string.Empty;
    public double MaxTemp { get; set; }
    public double MinTemp { get; set; }
    public int WeatherCode { get; set; }
    public string WeatherDescription { get; set; } = string.Empty;
    public string WeatherIconGlyph { get; set; } = "\uE706";
    public double PrecipitationSum { get; set; } // mm
    public int RainProbabilityMax { get; set; } // %
    public double WindSpeedMax { get; set; } // km/h
    public int WindDirectionDominant { get; set; }
    public double UvIndexMax { get; set; }
    public DateTime Sunrise { get; set; }
    public DateTime Sunset { get; set; }

    public string DisplayDate => Date.ToString("MMM d");
    public string FormattedHighLow => $"{Math.Round(MaxTemp)}° / {Math.Round(MinTemp)}°";
    public string FormattedPrecipitation => PrecipitationSum > 0 ? $"{PrecipitationSum:F1} mm" : "0 mm";
    public string FormattedRainProb => $"{RainProbabilityMax}%";
}
