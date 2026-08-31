using WindowsWeather.Models;

namespace WindowsWeather.Services;

public interface IRadarService
{
    Task<List<RadarFrame>> GetRadarFramesAsync(CancellationToken cancellationToken = default);
    Task<List<MapTileLayer>> GetAvailableLayersAsync(CancellationToken cancellationToken = default);
    string GetTileUrl(RadarFrame frame, int z, int x, int y, int colorScheme = 2, bool smooth = true, bool snow = true);
    string GetTileUrlTemplate(RadarFrame frame, int colorScheme = 2, bool smooth = true, bool snow = true);
}
