using System;

namespace WindowsWeather.Controls
{
    public class HourlyForecastItem
    {
        public DateTime Time { get; set; }
        public string TimeText => Time.ToString("h tt");
        public double Temperature { get; set; }
        public string TempText => $"{Math.Round(Temperature)}°";
        public double FeelsLike { get; set; }
        public string FeelsLikeText => $"{Math.Round(FeelsLike)}°";
        public int WeatherCode { get; set; }
        public bool IsDay { get; set; } = true;
        public double PrecipitationProbability { get; set; } // 0 - 100%
        public string PrecipProbText => $"{Math.Round(PrecipitationProbability)}%";
        public double PrecipitationAmount { get; set; } // mm
        public string PrecipAmountText => $"{PrecipitationAmount:0.0} mm";
        public double WindSpeed { get; set; } // km/h
        public string WindSpeedText => $"{Math.Round(WindSpeed)} km/h";
        public double WindDirection { get; set; } // degrees
        public int Humidity { get; set; } // %
        public string HumidityText => $"{Humidity}%";
        public int CloudCover { get; set; } // %
        public string CloudCoverText => $"{CloudCover}%";
        public double Pressure { get; set; } // hPa
        public string PressureText => $"{Math.Round(Pressure)} hPa";
        public double UvIndex { get; set; }
        public string UvIndexText => $"{UvIndex:0.0}";
        public double VisibilityKm { get; set; }
        public string VisibilityText => $"{VisibilityKm:0.0} km";
        public int Aqi { get; set; }
        public string AqiText => $"{Aqi}";
    }

    public class DailyTabItem
    {
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public bool IsSelected { get; set; }
    }
}
