using WindowsWeather.Models;

namespace WindowsWeather.Services;

public interface ILocationService
{
    Task<LocationItem?> GetCurrentLocationAsync(CancellationToken cancellationToken = default);
    Task<List<LocationItem>> SearchLocationsAsync(string query, CancellationToken cancellationToken = default);
    Task<LocationItem?> ReverseGeocodeAsync(double latitude, double longitude, CancellationToken cancellationToken = default);
}
