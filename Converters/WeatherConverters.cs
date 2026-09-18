using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;

namespace WindowsWeather.Converters
{
    public class WeatherIconConverter : IValueConverter
    {
        public static string GetGlyph(int weatherCode, bool isDay = true)
        {
            return weatherCode switch
            {
                0 => isDay ? "\uE706" : "\uE708",
                1 => isDay ? "\uE706" : "\uE708",
                2 => isDay ? "\uE706" : "\uE708",
                3 => "\uE753",
                45 or 48 => "\uE753",
                51 or 53 or 55 => "\uE754",
                56 or 57 => "\uE754",
                61 or 63 => "\uE754",
                65 => "\uE754",
                66 or 67 => "\uE754",
                71 or 73 => "\uE753",
                75 => "\uE753",
                77 => "\uE753",
                80 or 81 => "\uE754",
                82 => "\uE754",
                85 or 86 => "\uE753",
                95 => "\uE753",
                96 or 99 => "\uE753",
                _ => "\uE753"
            };
        }

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is int code)
            {
                bool isDay = true;
                if (parameter is string paramStr && bool.TryParse(paramStr, out bool parsedDay))
                {
                    isDay = parsedDay;
                }
                return GetGlyph(code, isDay);
            }
            return "\uE753";
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language) => throw new NotImplementedException();
    }

    public class TemperatureConverter : IValueConverter
    {
        public static string Format(double? celsius, bool isFahrenheit = false)
        {
            if (!celsius.HasValue) return "--°";
            if (isFahrenheit)
            {
                double f = (celsius.Value * 9.0 / 5.0) + 32.0;
                return $"{Math.Round(f)}°F";
            }
            return $"{Math.Round(celsius.Value)}°C";
        }

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            bool isFahrenheit = false;
            if (parameter is string paramStr && bool.TryParse(paramStr, out bool parsedF))
            {
                isFahrenheit = parsedF;
            }

            if (value is double d) return Format(d, isFahrenheit);
            if (value is float f) return Format(f, isFahrenheit);
            if (value is int i) return Format(i, isFahrenheit);
            return "--°";
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language) => throw new NotImplementedException();
    }

    public class AqiColorConverter : IValueConverter
    {
        public static Windows.UI.Color GetAqiColor(int aqi)
        {
            if (aqi <= 50) return Windows.UI.Color.FromArgb(255, 46, 204, 113);
            if (aqi <= 100) return Windows.UI.Color.FromArgb(255, 241, 196, 15);
            if (aqi <= 150) return Windows.UI.Color.FromArgb(255, 230, 126, 34);
            if (aqi <= 200) return Windows.UI.Color.FromArgb(255, 231, 76, 60);
            if (aqi <= 300) return Windows.UI.Color.FromArgb(255, 155, 89, 182);
            return Windows.UI.Color.FromArgb(255, 142, 68, 173);
        }

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            int aqi = 0;
            if (value is int i) aqi = i;
            else if (value is double d) aqi = (int)d;
            var color = GetAqiColor(aqi);
            return new SolidColorBrush(color);
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language) => throw new NotImplementedException();
    }

    public class UvColorConverter : IValueConverter
    {
        public static Windows.UI.Color GetUvColor(double uv)
        {
            if (uv <= 2.9) return Windows.UI.Color.FromArgb(255, 46, 204, 113);
            if (uv <= 5.9) return Windows.UI.Color.FromArgb(255, 241, 196, 15);
            if (uv <= 7.9) return Windows.UI.Color.FromArgb(255, 230, 126, 34);
            if (uv <= 10.9) return Windows.UI.Color.FromArgb(255, 231, 76, 60);
            return Windows.UI.Color.FromArgb(255, 155, 89, 182);
        }

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            double uv = 0;
            if (value is double d) uv = d;
            else if (value is float f) uv = f;
            else if (value is int i) uv = i;
            var color = GetUvColor(uv);
            return new SolidColorBrush(color);
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language) => throw new NotImplementedException();
    }

    public class DateTimeFormatConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            string format = parameter as string ?? "t";
            if (value is DateTime dt) return dt.ToString(format);
            if (value is DateTimeOffset dto) return dto.ToString(format);
            if (value is string s && DateTime.TryParse(s, out var parsed)) return parsed.ToString(format);
            return value?.ToString() ?? string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language) => throw new NotImplementedException();
    }

    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            bool isVisible = false;
            if (value is bool b) isVisible = b;
            bool invert = parameter is string s && s.Equals("Inverse", StringComparison.OrdinalIgnoreCase);
            if (invert) isVisible = !isVisible;
            return isVisible ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            if (value is Visibility v)
            {
                bool isVisible = v == Visibility.Visible;
                bool invert = parameter is string s && s.Equals("Inverse", StringComparison.OrdinalIgnoreCase);
                return invert ? !isVisible : isVisible;
            }
            return false;
        }
    }

    public class TemperatureConverterWrapper : TemperatureConverter { }
    public class AqiColorConverterWrapper : AqiColorConverter { }
    public class UvColorConverterWrapper : UvColorConverter { }
    public class DateTimeFormatConverterWrapper : DateTimeFormatConverter { }
    public class BoolToVisibilityConverterWrapper : BoolToVisibilityConverter { }
}
