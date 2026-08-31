namespace WindowsWeather.Models;

public class HourlyWeatherItem
{
    public DateTime Time { get; set; }
    public double Temp { get; set; }
    public double FeelsLike { get; set; }
    public int PrecipitationProbability { get; set; } // 0 - 100 %
    public double Rain { get; set; } // mm
    public double Snow { get; set; } // cm/mm
    public double WindSpeed { get; set; } // km/h (or configured unit)
    public double WindGusts { get; set; }
    public int WindDirection { get; set; } // 0 - 360 deg
    public string WindDirectionCompass { get; set; } = "N";
    public int Humidity { get; set; } // 0 - 100 %
    public int CloudCover { get; set; } // 0 - 100 %
    public double Pressure { get; set; } // hPa
    public double UvIndex { get; set; }
    public double Visibility { get; set; } // km
    public double DewPoint { get; set; }
    public int WeatherCode { get; set; }
    public string WeatherDescription { get; set; } = string.Empty;
    public string WeatherIconGlyph { get; set; } = "\uE9BE";
    public bool IsDay { get; set; } = true;

    public string FormattedTime => Time.ToString("h tt");
    public string FormattedTemp => $"{Math.Round(Temp)}°";
    public string FormattedPrecipProb => $"{PrecipitationProbability}%";
    public string FormattedWindSpeed => $"{Math.Round(WindSpeed)} km/h";
    public string FormattedHumidity => $"{Humidity}%";
}
