namespace WindowsWeather.Models;

public class SunMoonData
{
    public DateTime Sunrise { get; set; }
    public DateTime Sunset { get; set; }
    public TimeSpan DaylightDuration { get; set; }
    public double SunAltitudePercent { get; set; } // 0% to 100% position across daylight trajectory
    public bool IsSunUp { get; set; }

    public DateTime Moonrise { get; set; }
    public DateTime Moonset { get; set; }
    public double MoonPhasePercent { get; set; } // 0 to 1 (0 = New Moon, 0.5 = Full Moon, 1.0 = New Moon)
    public string MoonPhaseName { get; set; } = "New Moon";
    public string MoonIconGlyph { get; set; } = "\uE708";
    public int MoonIlluminationPercent => (int)Math.Round((1.0 - Math.Abs((MoonPhasePercent * 2.0) - 1.0)) * 100);

    public DateTime NextFullMoonDate { get; set; }
    public DateTime NextNewMoonDate { get; set; }

    public string DaylightDurationFormatted => $"{(int)DaylightDuration.TotalHours}h {DaylightDuration.Minutes}m";

    public static string GetMoonPhaseName(double phase)
    {
        // Open-Meteo moon phase: 0 = new moon, 0.25 = first quarter, 0.5 = full moon, 0.75 = last quarter
        phase = ((phase % 1.0) + 1.0) % 1.0;
        return phase switch
        {
            >= 0.98 or < 0.02 => "New Moon",
            >= 0.02 and < 0.23 => "Waxing Crescent",
            >= 0.23 and < 0.27 => "First Quarter",
            >= 0.27 and < 0.48 => "Waxing Gibbous",
            >= 0.48 and < 0.52 => "Full Moon",
            >= 0.52 and < 0.73 => "Waning Gibbous",
            >= 0.73 and < 0.77 => "Last Quarter",
            _ => "Waning Crescent"
        };
    }

    public static string GetMoonGlyph(string phaseName)
    {
        return phaseName switch
        {
            "New Moon" => "🌑",
            "Waxing Crescent" => "🌒",
            "First Quarter" => "🌓",
            "Waxing Gibbous" => "🌔",
            "Full Moon" => "🌕",
            "Waning Gibbous" => "🌖",
            "Last Quarter" => "🌗",
            "Waning Crescent" => "🌘",
            _ => "🌕"
        };
    }
}
