using System.Net.Http.Json;
using System.Text.Json.Serialization;
using WindowsWeather.Models;

namespace WindowsWeather.Services;

public class RainViewerRadarService : IRadarService
{
    private const string WeatherMapsApiUrl = "https://api.rainviewer.com/public/weather-maps.json";
    private readonly HttpClient _httpClient;
    private string _tileHost = "https://tilecache.rainviewer.com";
    private List<RadarFrame> _cachedFrames = new();
    private DateTime _lastFetched = DateTime.MinValue;

    public RainViewerRadarService(HttpClient? httpClient = null)
    {
        _httpClient = httpClient ?? new HttpClient();
        if (!_httpClient.DefaultRequestHeaders.Contains("User-Agent"))
        {
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "WindowsWeatherApp/1.0 (WinUI 3 Windows 11 Native)");
        }
    }

    public async Task<List<RadarFrame>> GetRadarFramesAsync(CancellationToken cancellationToken = default)
    {
        // Cache radar frames for 5 minutes
        if (_cachedFrames.Count > 0 && (DateTime.UtcNow - _lastFetched).TotalMinutes < 5)
        {
            return _cachedFrames;
        }

        try
        {
            var response = await _httpClient.GetFromJsonAsync<RainViewerApiResponse>(WeatherMapsApiUrl, cancellationToken);
            if (response != null && !string.IsNullOrWhiteSpace(response.Host))
            {
                _tileHost = response.Host;
                var frames = new List<RadarFrame>();

                // Add past radar frames
                if (response.Radar?.Past != null)
                {
                    foreach (var item in response.Radar.Past)
                    {
                        var frameTime = DateTimeOffset.FromUnixTimeSeconds(item.Time).UtcDateTime;
                        frames.Add(new RadarFrame
                        {
                            Timestamp = item.Time,
                            Time = frameTime,
                            Path = item.Path ?? "",
                            Type = "past",
                            FullTileUrl = $"{_tileHost}{item.Path}/256/{{z}}/{{x}}/{{y}}/2/1_1.png"
                        });
                    }
                }

                // Add nowcast radar predictions
                if (response.Radar?.Nowcast != null)
                {
                    foreach (var item in response.Radar.Nowcast)
                    {
                        var frameTime = DateTimeOffset.FromUnixTimeSeconds(item.Time).UtcDateTime;
                        frames.Add(new RadarFrame
                        {
                            Timestamp = item.Time,
                            Time = frameTime,
                            Path = item.Path ?? "",
                            Type = "nowcast",
                            FullTileUrl = $"{_tileHost}{item.Path}/256/{{z}}/{{x}}/{{y}}/2/1_1.png"
                        });
                    }
                }

                if (frames.Count > 0)
                {
                    _cachedFrames = frames;
                    _lastFetched = DateTime.UtcNow;
                    return frames;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[RainViewerRadarService] Failed to query RainViewer API: {ex.Message}");
        }

        // Generate synthetic fallback timestamps if offline
        return GetOfflineRadarFallback();
    }

    public Task<List<MapTileLayer>> GetAvailableLayersAsync(CancellationToken cancellationToken = default)
    {
        var layers = new List<MapTileLayer>
        {
            new()
            {
                LayerId = "radar_universal",
                Name = "Radar (Universal Blue)",
                UrlTemplate = $"{_tileHost}/v2/radar/{{timestamp}}/256/{{z}}/{{x}}/{{y}}/2/1_1.png",
                LayerType = MapLayerType.Radar,
                Opacity = 0.75,
                ColorScheme = 2,
                IsVisible = true
            },
            new()
            {
                LayerId = "radar_nexrad",
                Name = "Radar (NEXRAD Level III)",
                UrlTemplate = $"{_tileHost}/v2/radar/{{timestamp}}/256/{{z}}/{{x}}/{{y}}/4/1_1.png",
                LayerType = MapLayerType.Radar,
                Opacity = 0.75,
                ColorScheme = 4,
                IsVisible = false
            },
            new()
            {
                LayerId = "radar_rainbow",
                Name = "Radar (Rainbow)",
                UrlTemplate = $"{_tileHost}/v2/radar/{{timestamp}}/256/{{z}}/{{x}}/{{y}}/3/1_1.png",
                LayerType = MapLayerType.Radar,
                Opacity = 0.75,
                ColorScheme = 3,
                IsVisible = false
            },
            new()
            {
                LayerId = "satellite_ir",
                Name = "Infrared Satellite",
                UrlTemplate = $"{_tileHost}/v2/satellite/{{timestamp}}/256/{{z}}/{{x}}/{{y}}/0/1_0.png",
                LayerType = MapLayerType.Satellite,
                Opacity = 0.65,
                ColorScheme = 0,
                IsVisible = false
            },
            new()
            {
                LayerId = "precipitation_openmeteo",
                Name = "Precipitation Forecast",
                UrlTemplate = "https://tile.openstreetmap.org/{z}/{x}/{y}.png",
                LayerType = MapLayerType.Precipitation,
                Opacity = 0.60,
                IsVisible = false
            }
        };

        return Task.FromResult(layers);
    }

    public string GetTileUrl(RadarFrame frame, int z, int x, int y, int colorScheme = 2, bool smooth = true, bool snow = true)
    {
        string smoothSnow = $"{(smooth ? "1" : "0")}_{(snow ? "1" : "0")}";
        return $"{_tileHost}{frame.Path}/256/{z}/{x}/{y}/{colorScheme}/{smoothSnow}.png";
    }

    public string GetTileUrlTemplate(RadarFrame frame, int colorScheme = 2, bool smooth = true, bool snow = true)
    {
        string smoothSnow = $"{(smooth ? "1" : "0")}_{(snow ? "1" : "0")}";
        return $"{_tileHost}{frame.Path}/256/{{z}}/{{x}}/{{y}}/{colorScheme}/{smoothSnow}.png";
    }

    private static List<RadarFrame> GetOfflineRadarFallback()
    {
        var frames = new List<RadarFrame>();
        var now = DateTime.UtcNow;

        for (int i = -6; i <= 3; i++)
        {
            var time = now.AddMinutes(i * 10);
            long unix = new DateTimeOffset(time).ToUnixTimeSeconds();
            bool isNowcast = i > 0;

            frames.Add(new RadarFrame
            {
                Timestamp = unix,
                Time = time,
                Path = isNowcast ? $"/v2/radar/nowcast_{unix}" : $"/v2/radar/{unix}",
                Type = isNowcast ? "nowcast" : "past",
                FullTileUrl = $"https://tilecache.rainviewer.com/v2/radar/{(isNowcast ? "nowcast_" : "")}{unix}/256/{{z}}/{{x}}/{{y}}/2/1_1.png"
            });
        }

        return frames;
    }

    private class RainViewerApiResponse
    {
        [JsonPropertyName("version")]
        public string? Version { get; set; }

        [JsonPropertyName("generated")]
        public long Generated { get; set; }

        [JsonPropertyName("host")]
        public string? Host { get; set; }

        [JsonPropertyName("radar")]
        public RainViewerRadarCollection? Radar { get; set; }

        [JsonPropertyName("satellite")]
        public RainViewerSatelliteCollection? Satellite { get; set; }
    }

    private class RainViewerRadarCollection
    {
        [JsonPropertyName("past")]
        public List<RainViewerTimeItem>? Past { get; set; }

        [JsonPropertyName("nowcast")]
        public List<RainViewerTimeItem>? Nowcast { get; set; }
    }

    private class RainViewerSatelliteCollection
    {
        [JsonPropertyName("infrared")]
        public List<RainViewerTimeItem>? Infrared { get; set; }
    }

    private class RainViewerTimeItem
    {
        [JsonPropertyName("time")]
        public long Time { get; set; }

        [JsonPropertyName("path")]
        public string? Path { get; set; }
    }
}
