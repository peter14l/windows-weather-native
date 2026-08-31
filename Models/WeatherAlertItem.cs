namespace WindowsWeather.Models;

public enum AlertSeverity
{
    Minor,
    Moderate,
    Severe,
    Extreme
}

public class WeatherAlertItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Event { get; set; } = string.Empty;
    public string Headline { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Instruction { get; set; } = string.Empty;
    public AlertSeverity Severity { get; set; } = AlertSeverity.Moderate;
    public string SenderName { get; set; } = "National Weather Service / Meteorological Agency";
    public DateTime Effective { get; set; } = DateTime.UtcNow;
    public DateTime Expires { get; set; } = DateTime.UtcNow.AddHours(12);

    public string SeverityColorHex => Severity switch
    {
        AlertSeverity.Minor => "#3B82F6",    // Blue
        AlertSeverity.Moderate => "#F59E0B", // Amber
        AlertSeverity.Severe => "#EF4444",   // Red
        AlertSeverity.Extreme => "#881337",  // Maroon
        _ => "#F59E0B"
    };

    public string SeverityIconGlyph => Severity switch
    {
        AlertSeverity.Extreme => "\uE7BA", // Warning / Shield
        AlertSeverity.Severe => "\uE7BA",
        AlertSeverity.Moderate => "\uE7BA",
        _ => "\uE946" // Info
    };
}
