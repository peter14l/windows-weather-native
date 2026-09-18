namespace WindowsWeather.Helpers;

public static class WeatherCodeHelper
{
    public static string GetWeatherDescription(int weatherCode)
    {
        return weatherCode switch
        {
            0 => "Clear Sky",
            1 => "Mainly Clear",
            2 => "Partly Cloudy",
            3 => "Overcast",
            45 => "Foggy",
            48 => "Depositing Rime Fog",
            51 => "Light Drizzle",
            53 => "Moderate Drizzle",
            55 => "Dense Drizzle",
            56 => "Light Freezing Drizzle",
            57 => "Dense Freezing Drizzle",
            61 => "Slight Rain",
            63 => "Moderate Rain",
            65 => "Heavy Rain",
            66 => "Light Freezing Rain",
            67 => "Heavy Freezing Rain",
            71 => "Slight Snow Fall",
            73 => "Moderate Snow Fall",
            75 => "Heavy Snow Fall",
            77 => "Snow Grains",
            80 => "Slight Rain Showers",
            81 => "Moderate Rain Showers",
            82 => "Violent Rain Showers",
            85 => "Slight Snow Showers",
            86 => "Heavy Snow Showers",
            95 => "Thunderstorm",
            96 => "Thunderstorm with Slight Hail",
            99 => "Thunderstorm with Heavy Hail",
            _ => "Unknown Weather"
        };
    }

    public static string GetFluentIconGlyph(int weatherCode, bool isDay = true)
    {
        // Fluent System Icons glyphs in Segoe Fluent Icons / Segoe MDL2 Assets
        return weatherCode switch
        {
            0 => isDay ? "\uE706" : "\uE708", // Sun or Moon
            1 => isDay ? "\uE706" : "\uE708", // Sunny or Moon
            2 => isDay ? "\uE706" : "\uE708", // Partly Cloudy / Sun or Moon
            3 => "\uE753",                   // Cloud
            45 or 48 => "\uE753",            // Fog
            51 or 53 or 55 => "\uE754",      // Drizzle / Rain
            56 or 57 => "\uE754",            // Freezing Drizzle
            61 or 63 => "\uE754",            // Moderate Rain
            65 => "\uE754",                  // Heavy Rain
            66 or 67 => "\uE754",            // Freezing Rain
            71 or 73 or 75 or 77 => "\uE753",// Snow / Flurries
            80 or 81 or 82 => "\uE754",      // Showers
            85 or 86 => "\uE753",            // Snow Showers
            95 or 96 or 99 => "\uE753",      // Thunderstorm
            _ => isDay ? "\uE706" : "\uE708"
        };
    }

    public static string GetEmoji(int weatherCode, bool isDay = true)
    {
        return weatherCode switch
        {
            0 => isDay ? "☀️" : "🌙",
            1 => isDay ? "🌤️" : "🌑",
            2 => "⛅",
            3 => "☁️",
            45 or 48 => "🌫️",
            51 or 53 or 55 => "🌦️",
            56 or 57 => "🌧️",
            61 or 63 or 65 => "🌧️",
            66 or 67 => "🌨️",
            71 or 73 or 75 or 77 => "🌨️",
            80 or 81 or 82 => "🌧️",
            85 or 86 => "🌨️",
            95 or 96 or 99 => "⛈️",
            _ => "🌤️"
        };
    }

    public static string DegreesToCompass(int degrees)
    {
        degrees = ((degrees % 360) + 360) % 360;
        string[] directions = { "N", "NNE", "NE", "ENE", "E", "ESE", "SE", "SSE", "S", "SSW", "SW", "WSW", "W", "WNW", "NW", "NNW" };
        int index = (int)Math.Round(degrees / 22.5) % 16;
        return directions[index];
    }
}
