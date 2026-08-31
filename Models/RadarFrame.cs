namespace WindowsWeather.Models;

public class RadarFrame
{
    public long Timestamp { get; set; }
    public DateTime Time { get; set; }
    public string Path { get; set; } = string.Empty;
    public string Type { get; set; } = "past"; // "past" or "nowcast"
    public string FullTileUrl { get; set; } = string.Empty;

    public string FormattedTime => Time.ToLocalTime().ToString("h:mm tt");
    public bool IsNowcast => Type.Equals("nowcast", StringComparison.OrdinalIgnoreCase);
}
