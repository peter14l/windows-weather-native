using System;

namespace WindowsWeather.Controls
{
    public class ClimateTrendPoint
    {
        public string Label { get; set; } = string.Empty; // e.g. "Jan", "Mon", or "Day 1"
        public double MaxTemp { get; set; }
        public double MinTemp { get; set; }
        public double HistoricalAvgMax { get; set; }
        public double HistoricalAvgMin { get; set; }
        public double RainfallMm { get; set; }
    }

    public class DonutSegment
    {
        public string Label { get; set; } = string.Empty;
        public double Value { get; set; }
        public Windows.UI.Color Color { get; set; }
    }
}
