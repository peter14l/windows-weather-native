using WindowsWeather.Models;

namespace WindowsWeather.Helpers;

public static class UnitConverter
{
    // Temperature conversion
    public static double CelsiusToFahrenheit(double celsius) => (celsius * 9.0 / 5.0) + 32.0;
    public static double FahrenheitToCelsius(double fahrenheit) => (fahrenheit - 32.0) * 5.0 / 9.0;

    public static double ConvertTemperature(double celsius, TemperatureUnit targetUnit)
    {
        return targetUnit == TemperatureUnit.Fahrenheit ? CelsiusToFahrenheit(celsius) : celsius;
    }

    public static string FormatTemperature(double celsius, TemperatureUnit unit)
    {
        double converted = ConvertTemperature(celsius, unit);
        string symbol = unit == TemperatureUnit.Fahrenheit ? "°F" : "°C";
        return $"{Math.Round(converted)}{symbol}";
    }

    // Wind speed conversion (source is km/h)
    public static double ConvertWindSpeed(double kmh, WindSpeedUnit targetUnit)
    {
        return targetUnit switch
        {
            WindSpeedUnit.Mph => kmh * 0.621371,
            WindSpeedUnit.Ms => kmh / 3.6,
            WindSpeedUnit.Knots => kmh * 0.539957,
            _ => kmh
        };
    }

    public static string GetWindUnitSuffix(WindSpeedUnit unit)
    {
        return unit switch
        {
            WindSpeedUnit.Mph => "mph",
            WindSpeedUnit.Ms => "m/s",
            WindSpeedUnit.Knots => "kn",
            _ => "km/h"
        };
    }

    // Pressure conversion (source is hPa)
    public static double ConvertPressure(double hPa, PressureUnit targetUnit)
    {
        return targetUnit switch
        {
            PressureUnit.InHg => hPa * 0.0295299830714,
            PressureUnit.MmHg => hPa * 0.750062,
            _ => hPa
        };
    }

    public static string GetPressureUnitSuffix(PressureUnit unit)
    {
        return unit switch
        {
            PressureUnit.InHg => "inHg",
            PressureUnit.MmHg => "mmHg",
            _ => "hPa"
        };
    }

    // Distance conversion (source is km)
    public static double ConvertDistance(double km, DistanceUnit targetUnit)
    {
        return targetUnit == DistanceUnit.Miles ? km * 0.621371 : km;
    }

    public static string GetDistanceUnitSuffix(DistanceUnit unit)
    {
        return targetUnitToString(unit);

        static string targetUnitToString(DistanceUnit u) => u == DistanceUnit.Miles ? "mi" : "km";
    }

    // Precipitation conversion (source is mm)
    public static double ConvertPrecipitation(double mm, PrecipitationUnit targetUnit)
    {
        return targetUnit == PrecipitationUnit.Inches ? mm * 0.0393701 : mm;
    }

    public static string GetPrecipitationUnitSuffix(PrecipitationUnit unit)
    {
        return unit == PrecipitationUnit.Inches ? "in" : "mm";
    }
}
