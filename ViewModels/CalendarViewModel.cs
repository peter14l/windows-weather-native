using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WindowsWeather.Helpers;
using WindowsWeather.Models;
using WindowsWeather.Services;

namespace WindowsWeather.ViewModels;

public class CalendarDayItem : ObservableObject
{
    public DateTime Date { get; set; }
    public int DayNumber => Date.Day;
    public bool IsCurrentMonth { get; set; }
    public bool IsToday { get; set; }
    public bool IsSelected { get; set; }
    public double HighTemp { get; set; }
    public double LowTemp { get; set; }
    public string WeatherGlyph { get; set; } = "\uE706";
    public string WeatherDescription { get; set; } = "Sunny";
    public int RainProb { get; set; }
    public int Humidity { get; set; } = 55;
    public double WindSpeed { get; set; } = 14;
    public double UvIndex { get; set; } = 5.2;
    public double Opacity => IsCurrentMonth ? 1.0 : 0.38;
    public string FormattedHighLow => $"{Math.Round(HighTemp)}° / {Math.Round(LowTemp)}°";
    public string FormattedRainProb => RainProb > 0 ? $"{RainProb}% rain" : "No rain";
    public string FormattedFullDate => Date.ToString("dddd, MMMM d, yyyy");
    public string FormattedWindSpeed => $"{Math.Round(WindSpeed)} km/h";
    public string FormattedHumidity => $"{Humidity}%";
    public string FormattedUv => $"{UvIndex:0.0}";
    public string FormattedTypicalRange => $"{Math.Round(HighTemp - 2)}° to {Math.Round(HighTemp + 2)}°";
}

public partial class CalendarViewModel : ObservableObject
{
    [ObservableProperty]
    private DateTime _currentMonth = DateTime.Today;

    [ObservableProperty]
    private string _formattedMonthYear = DateTime.Today.ToString("MMMM yyyy");

    [ObservableProperty]
    private ObservableCollection<CalendarDayItem> _calendarDays = new();

    [ObservableProperty]
    private CalendarDayItem? _selectedDay;

    [ObservableProperty]
    private ObservableCollection<string> _months = new()
    {
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    };

    [ObservableProperty]
    private int _selectedMonthIndex = DateTime.Today.Month - 1;

    public CalendarViewModel()
    {
        GenerateCalendarMatrix();
    }

    [RelayCommand]
    public void SelectMonthByIndex(int index)
    {
        if (index >= 0 && index < 12)
        {
            SelectedMonthIndex = index;
            CurrentMonth = new DateTime(CurrentMonth.Year, index + 1, 1);
            FormattedMonthYear = CurrentMonth.ToString("MMMM yyyy");
            GenerateCalendarMatrix();
        }
    }

    [RelayCommand]
    public void NextMonth()
    {
        CurrentMonth = CurrentMonth.AddMonths(1);
        SelectedMonthIndex = CurrentMonth.Month - 1;
        FormattedMonthYear = CurrentMonth.ToString("MMMM yyyy");
        GenerateCalendarMatrix();
    }

    [RelayCommand]
    public void PreviousMonth()
    {
        CurrentMonth = CurrentMonth.AddMonths(-1);
        SelectedMonthIndex = CurrentMonth.Month - 1;
        FormattedMonthYear = CurrentMonth.ToString("MMMM yyyy");
        GenerateCalendarMatrix();
    }

    [RelayCommand]
    public void SelectDayItem(CalendarDayItem day)
    {
        if (day == null) return;

        foreach (var d in CalendarDays)
        {
            d.IsSelected = (d.Date.Date == day.Date.Date);
        }
        SelectedDay = day;
    }

    public void GenerateCalendarMatrix()
    {
        CalendarDays.Clear();
        var firstDayOfMonth = new DateTime(CurrentMonth.Year, CurrentMonth.Month, 1);
        int dayOfWeekOffset = (int)firstDayOfMonth.DayOfWeek;

        var startDate = firstDayOfMonth.AddDays(-dayOfWeekOffset);

        for (int i = 0; i < 42; i++)
        {
            var date = startDate.AddDays(i);
            bool isCurrentMonth = date.Month == CurrentMonth.Month;
            bool isToday = date.Date == DateTime.Today;

            double baseTemp = 18.0 + 8.0 * Math.Sin((date.Month - 4) * Math.PI / 6.0);
            int weatherCode = ((date.Day + date.Month) % 5 == 0) ? 61 : ((date.Day % 3 == 0) ? 2 : 1);
            int rainProb = weatherCode == 61 ? 70 : (weatherCode == 2 ? 25 : 5);

            var item = new CalendarDayItem
            {
                Date = date,
                IsCurrentMonth = isCurrentMonth,
                IsToday = isToday,
                IsSelected = isToday,
                HighTemp = baseTemp + 4.0 + (date.Day % 3),
                LowTemp = baseTemp - 4.0 - (date.Day % 2),
                WeatherGlyph = WeatherCodeHelper.GetFluentIconGlyph(weatherCode, true),
                WeatherDescription = WeatherCodeHelper.GetWeatherDescription(weatherCode),
                RainProb = rainProb
            };

            CalendarDays.Add(item);

            if (isToday)
            {
                SelectedDay = item;
            }
        }

        if (SelectedDay == null && CalendarDays.Count > 0)
        {
            SelectedDay = CalendarDays[15];
        }
    }
}
