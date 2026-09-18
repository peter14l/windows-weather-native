using CommunityToolkit.Mvvm.ComponentModel;

namespace WindowsWeather.Models;

public class HourlyWeatherItem : ObservableObject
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
    public string WeatherIconGlyph { get; set; } = "\uE706";
    public bool IsDay { get; set; } = true;

    public string FormattedTime => Time.ToString("h tt");
    public string FormattedTemp => $"{Math.Round(Temp)}°";
    public string FormattedPrecipProb => $"{PrecipitationProbability}%";
    public string FormattedWindSpeed => $"{Math.Round(WindSpeed)} km/h";
    public string FormattedHumidity => $"{Humidity}%";

    public string DisplayPrimaryValue { get; set; } = string.Empty;
    public string DisplaySecondaryValue { get; set; } = string.Empty;
    public string DisplayIconGlyph { get; set; } = "\uE706";
    public string DisplaySecondaryIconGlyph { get; set; } = "\uE774";

    public void UpdateCategoryDisplay(string category, int? aqi = null, string? aqiCategory = null)
    {
        switch (category?.ToLowerInvariant())
        {
            case "precip":
            case "precipitation":
                DisplayIconGlyph = "\uE754";
                DisplayPrimaryValue = FormattedPrecipProb;
                DisplaySecondaryValue = Rain > 0 ? $"{Rain:0.#} mm" : (PrecipitationProbability > 0 ? $"{PrecipitationProbability}%" : "0 mm");
                DisplaySecondaryIconGlyph = "\uE774";
                break;

            case "wind":
                DisplayIconGlyph = "\uE748";
                DisplayPrimaryValue = FormattedWindSpeed;
                DisplaySecondaryValue = $"{WindDirectionCompass} {WindDirection}°";
                DisplaySecondaryIconGlyph = "\uE70E";
                break;

            case "aqi":
            case "air quality":
                DisplayIconGlyph = "\uE81E";
                DisplayPrimaryValue = aqi.HasValue ? $"AQI {aqi.Value}" : "AQI 32";
                DisplaySecondaryValue = aqiCategory ?? "Good";
                DisplaySecondaryIconGlyph = "\uE73E";
                break;

            case "humidity":
                DisplayIconGlyph = "\uE774";
                DisplayPrimaryValue = FormattedHumidity;
                DisplaySecondaryValue = $"Dew {Math.Round(DewPoint)}°";
                DisplaySecondaryIconGlyph = "\uE7A3";
                break;

            case "cloud":
            case "cloud cover":
                DisplayIconGlyph = "\uE753";
                DisplayPrimaryValue = $"{CloudCover}%";
                DisplaySecondaryValue = CloudCover < 20 ? "Clear" : (CloudCover < 60 ? "Partly" : "Overcast");
                DisplaySecondaryIconGlyph = "\uE706";
                break;

            case "pressure":
                DisplayIconGlyph = "\uE81D";
                DisplayPrimaryValue = $"{Math.Round(Pressure)}";
                DisplaySecondaryValue = "hPa";
                DisplaySecondaryIconGlyph = "\uE70E";
                break;

            case "uv":
                DisplayIconGlyph = "\uE706";
                DisplayPrimaryValue = $"UV {Math.Round(UvIndex, 1)}";
                DisplaySecondaryValue = UvIndex < 3 ? "Low" : (UvIndex < 6 ? "Moderate" : (UvIndex < 8 ? "High" : "Very High"));
                DisplaySecondaryIconGlyph = "\uE706";
                break;

            case "visibility":
                DisplayIconGlyph = "\uE7B3";
                DisplayPrimaryValue = $"{Math.Round(Visibility)} km";
                DisplaySecondaryValue = Visibility >= 10 ? "Clear" : (Visibility >= 5 ? "Good" : "Moderate");
                DisplaySecondaryIconGlyph = "\uE73E";
                break;

            case "feelslike":
            case "feels like":
                DisplayIconGlyph = "\uE7A3";
                DisplayPrimaryValue = $"{Math.Round(FeelsLike)}°";
                DisplaySecondaryValue = $"Act {Math.Round(Temp)}°";
                DisplaySecondaryIconGlyph = "\uE706";
                break;

            case "overview":
            default:
                DisplayIconGlyph = WeatherIconGlyph;
                DisplayPrimaryValue = FormattedTemp;
                DisplaySecondaryValue = FormattedPrecipProb;
                DisplaySecondaryIconGlyph = "\uE774";
                break;
        }

        OnPropertyChanged(nameof(DisplayIconGlyph));
        OnPropertyChanged(nameof(DisplayPrimaryValue));
        OnPropertyChanged(nameof(DisplaySecondaryValue));
        OnPropertyChanged(nameof(DisplaySecondaryIconGlyph));
    }
}
