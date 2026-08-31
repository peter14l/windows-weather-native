namespace WindowsWeather.Models;

public class AirQualityData
{
    public int AqiUS { get; set; }
    public int AqiEuropean { get; set; }
    public double PM2_5 { get; set; }
    public double PM10 { get; set; }
    public double NitrogenDioxide { get; set; } // NO2
    public double Ozone { get; set; } // O3
    public double SulphurDioxide { get; set; } // SO2
    public double CarbonMonoxide { get; set; } // CO
    public double Dust { get; set; }
    public double Ammonia { get; set; }
    
    public string CategoryDescription { get; set; } = "Good";
    public string SeverityColorHex { get; set; } = "#10B981"; // Emerald green
    public string HealthAdvice { get; set; } = "Air quality is satisfactory, and air pollution poses little or no risk.";

    public static AirQualityData FromUsAqi(int aqiUs, double pm25 = 0, double pm10 = 0, double no2 = 0, double o3 = 0, double so2 = 0, double co = 0)
    {
        var data = new AirQualityData
        {
            AqiUS = aqiUs,
            PM2_5 = pm25,
            PM10 = pm10,
            NitrogenDioxide = no2,
            Ozone = o3,
            SulphurDioxide = so2,
            CarbonMonoxide = co
        };

        if (aqiUs <= 50)
        {
            data.CategoryDescription = "Good";
            data.SeverityColorHex = "#10B981"; // Green
            data.HealthAdvice = "Air quality is considered satisfactory, and air pollution poses little or no risk.";
        }
        else if (aqiUs <= 100)
        {
            data.CategoryDescription = "Moderate";
            data.SeverityColorHex = "#F59E0B"; // Amber
            data.HealthAdvice = "Air quality is acceptable; however, sensitive individuals may experience minor symptoms.";
        }
        else if (aqiUs <= 150)
        {
            data.CategoryDescription = "Unhealthy for Sensitive Groups";
            data.SeverityColorHex = "#F97316"; // Orange
            data.HealthAdvice = "Members of sensitive groups may experience health effects. The general public is not likely to be affected.";
        }
        else if (aqiUs <= 200)
        {
            data.CategoryDescription = "Unhealthy";
            data.SeverityColorHex = "#EF4444"; // Red
            data.HealthAdvice = "Everyone may begin to experience health effects; members of sensitive groups may experience more serious effects.";
        }
        else if (aqiUs <= 300)
        {
            data.CategoryDescription = "Very Unhealthy";
            data.SeverityColorHex = "#8B5CF6"; // Purple
            data.HealthAdvice = "Health alert: everyone may experience more serious health effects. Avoid prolonged outdoor exertion.";
        }
        else
        {
            data.CategoryDescription = "Hazardous";
            data.SeverityColorHex = "#881337"; // Maroon
            data.HealthAdvice = "Health warnings of emergency conditions. The entire population is more likely to be affected.";
        }

        return data;
    }
}
