namespace WindowsWeather.Models;

public enum MapLayerType
{
    Radar,
    Satellite,
    Precipitation,
    Temperature,
    Wind,
    Clouds
}

public class MapTileLayer
{
    public string LayerId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string UrlTemplate { get; set; } = string.Empty;
    public MapLayerType LayerType { get; set; } = MapLayerType.Radar;
    public double Opacity { get; set; } = 0.75;
    public bool IsVisible { get; set; } = true;
    public int ColorScheme { get; set; } = 2; // RainViewer color scheme (2 = Universal Blue)
    public bool SmoothTiles { get; set; } = true;
    public bool SnowColors { get; set; } = true;
}
