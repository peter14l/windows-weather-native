using WindowsWeather.Models;

namespace WindowsWeather.Services;

/// <summary>
/// Alias and wrapper for OpenMeteoWeatherService to provide seamless backward compatibility with existing ViewModels.
/// </summary>
public class WeatherService : OpenMeteoWeatherService
{
    public WeatherService(HttpClient? httpClient = null) : base(httpClient)
    {
    }
}
