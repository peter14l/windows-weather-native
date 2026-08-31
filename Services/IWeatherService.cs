using WindowsWeather.Models;

namespace WindowsWeather.Services;

public interface IWeatherService
{
    Task<WeatherData> GetWeatherDataAsync(LocationItem location, bool forceRefresh = false, CancellationToken cancellationToken = default);
    Task<List<LocationItem>> SearchLocationsAsync(string query, CancellationToken cancellationToken = default);
    Task<AirQualityData> GetAirQualityAsync(double latitude, double longitude, CancellationToken cancellationToken = default);
    Task<HistoricalTrendData> GetHistoricalTrendsAsync(LocationItem location, int year = 2025, CancellationToken cancellationToken = default);
    Task<HistoricalTrendData> GetHistoricalTrendsAsync(double latitude, double longitude, CancellationToken cancellationToken = default);
    Task<List<HourlyWeatherItem>> GetHourlyForecastAsync(double latitude, double longitude, CancellationToken cancellationToken = default);
    Task<List<DailyWeatherItem>> GetDailyForecastAsync(double latitude, double longitude, CancellationToken cancellationToken = default);
    WeatherData GenerateOfflineMockData(LocationItem location);
}
