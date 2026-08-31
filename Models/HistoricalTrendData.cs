namespace WindowsWeather.Models;

public class ClimateTrendPoint
{
    public string Label { get; set; } = string.Empty;
    public double MaxTemp { get; set; }
    public double MinTemp { get; set; }
    public double HistoricalAvgMax { get; set; }
    public double HistoricalAvgMin { get; set; }
}

public class MonthlyHistoricalRecord
{
    public string MonthName { get; set; } = string.Empty;
    public int MonthNumber { get; set; }
    public double AvgTemp { get; set; }
    public double MaxTemp { get; set; }
    public double MinTemp { get; set; }
    public double PrecipitationTotal { get; set; }
    public int SunnyDays { get; set; }
    public int RainDays { get; set; }
    public int SnowDays { get; set; }

    public string FormattedAvgTemp => $"{Math.Round(AvgTemp)}°";
    public string FormattedHighLow => $"{Math.Round(MaxTemp)}° / {Math.Round(MinTemp)}°";
    public string FormattedPrecipitation => $"{PrecipitationTotal:F1} mm";
}

public class DailyHistoricalRecord
{
    public DateTime Date { get; set; }
    public double MaxTemp { get; set; }
    public double MinTemp { get; set; }
    public double MeanTemp { get; set; }
    public double Precipitation { get; set; }
    public int WeatherCode { get; set; }
}

public class HistoricalTrendData
{
    public int Year { get; set; }
    public List<MonthlyHistoricalRecord> MonthlyRecords { get; set; } = new();
    public List<DailyHistoricalRecord> DailyRecords { get; set; } = new();

    public double AnnualAvgTemp { get; set; }
    public double AnnualMaxTemp { get; set; }
    public double AnnualMinTemp { get; set; }
    public double AnnualPrecipitationSum { get; set; }
    public int SunnyDaysCount { get; set; }
    public int CloudyDaysCount { get; set; }
    public int RainDaysCount { get; set; }
    public int SnowDaysCount { get; set; }

    public string FormattedAnnualAvg => $"{Math.Round(AnnualAvgTemp, 1)}°";
    public string FormattedAnnualPrecip => $"{AnnualPrecipitationSum:F1} mm";
}
