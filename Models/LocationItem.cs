using System.Text.Json.Serialization;

namespace WindowsWeather.Models;

public class LocationItem
{
    public string Name { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Timezone { get; set; } = "auto";
    public double Elevation { get; set; }
    public bool IsFavorite { get; set; }
    public bool IsCurrentLocation { get; set; }
    public double? CurrentTemp { get; set; }
    public string WeatherIconGlyph { get; set; } = "\uE706"; // Default sun/cloud
    public string ConditionText { get; set; } = "Sunny";

    [JsonIgnore]
    public string DisplayName
    {
        get
        {
            if (string.IsNullOrWhiteSpace(State))
            {
                return string.IsNullOrWhiteSpace(Country) ? Name : $"{Name}, {Country}";
            }
            return string.IsNullOrWhiteSpace(Country) ? $"{Name}, {State}" : $"{Name}, {State}, {Country}";
        }
    }

    [JsonIgnore]
    public string FormattedCoordinates =>
        $"{Math.Abs(Latitude):F2}° {(Latitude >= 0 ? "N" : "S")}, {Math.Abs(Longitude):F2}° {(Longitude >= 0 ? "E" : "W")}";

    [JsonIgnore]
    public string FormattedTemp => CurrentTemp.HasValue ? $"{Math.Round(CurrentTemp.Value)}°" : "--°";

    [JsonIgnore]
    public bool IsDefaultStartup =>
        Services.SettingsService.Instance.Settings.DefaultLocation != null &&
        Math.Abs(Services.SettingsService.Instance.Settings.DefaultLocation.Latitude - Latitude) < 0.01 &&
        Math.Abs(Services.SettingsService.Instance.Settings.DefaultLocation.Longitude - Longitude) < 0.01;

    public override bool Equals(object? obj)
    {
        if (obj is LocationItem other)
        {
            return Math.Abs(Latitude - other.Latitude) < 0.001 &&
                   Math.Abs(Longitude - other.Longitude) < 0.001;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Math.Round(Latitude, 3), Math.Round(Longitude, 3));
    }

    public override string ToString() => DisplayName;
}
