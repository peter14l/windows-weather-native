using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WindowsWeather.Models;
using WindowsWeather.Services;

namespace WindowsWeather.ViewModels;

public partial class HistoricalViewModel : ObservableObject
{
    private readonly IWeatherService _weatherService;

    [ObservableProperty]
    private LocationItem? _location;

    [ObservableProperty]
    private HistoricalTrendData? _trendData;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _selectedTimeRange = "12 Months";

    [ObservableProperty]
    private ObservableCollection<string> _availableTimeRanges = new() { "30 Days", "12 Months", "All Records" };

    [ObservableProperty]
    private string _selectedMetric = "Temperature";

    [ObservableProperty]
    private ObservableCollection<string> _availableMetrics = new() { "Temperature", "Precipitation", "Humidity", "Wind" };

    [ObservableProperty]
    private ObservableCollection<MonthlyHistoricalRecord> _monthlyRecords = new();

    // Summary stats
    [ObservableProperty]
    private double _sunnyPercent = 51.0;

    [ObservableProperty]
    private double _cloudyPercent = 27.0;

    [ObservableProperty]
    private double _rainPercent = 20.0;

    [ObservableProperty]
    private double _snowPercent = 2.0;

    public HistoricalViewModel(IWeatherService weatherService)
    {
        _weatherService = weatherService;
        Location = MainViewModel.Current?.SelectedLocation ?? WeatherService.GetPredefinedCities()[0];
    }

    public HistoricalViewModel() : this(new WeatherService())
    {
    }

    public async Task InitializeAsync()
    {
        await LoadHistoricalTrendsAsync();
    }

    [RelayCommand]
    public async Task LoadHistoricalTrendsAsync()
    {
        if (Location == null) return;
        IsLoading = true;
        try
        {
            TrendData = await _weatherService.GetHistoricalTrendsAsync(Location, DateTime.Today.Year);
            MonthlyRecords.Clear();
            foreach (var record in TrendData.MonthlyRecords)
            {
                MonthlyRecords.Add(record);
            }

            int totalDays = TrendData.SunnyDaysCount + TrendData.CloudyDaysCount + TrendData.RainDaysCount + TrendData.SnowDaysCount;
            if (totalDays > 0)
            {
                SunnyPercent = Math.Round((double)TrendData.SunnyDaysCount / totalDays * 100.0, 1);
                CloudyPercent = Math.Round((double)TrendData.CloudyDaysCount / totalDays * 100.0, 1);
                RainPercent = Math.Round((double)TrendData.RainDaysCount / totalDays * 100.0, 1);
                SnowPercent = Math.Round((double)TrendData.SnowDaysCount / totalDays * 100.0, 1);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public void SelectMetric(string metric)
    {
        SelectedMetric = metric;
    }

    [RelayCommand]
    public void SelectRange(string range)
    {
        SelectedTimeRange = range;
    }
}
