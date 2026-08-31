using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Dispatching;
using WindowsWeather.Models;
using WindowsWeather.Services;

namespace WindowsWeather.ViewModels;

public partial class MapsViewModel : ObservableObject
{
    private DispatcherQueueTimer? _playbackTimer;

    [ObservableProperty]
    private LocationItem? _currentLocation;

    [ObservableProperty]
    private MapLayerType _selectedLayer = MapLayerType.Radar;

    [ObservableProperty]
    private ObservableCollection<RadarFrame> _radarFrames = new();

    [ObservableProperty]
    private int _activeFrameIndex = 0;

    [ObservableProperty]
    private RadarFrame? _activeFrame;

    [ObservableProperty]
    private bool _isPlaying = false;

    [ObservableProperty]
    private double _zoomLevel = 6.0;

    [ObservableProperty]
    private string _timeSpanOption = "4 Hours";

    [ObservableProperty]
    private ObservableCollection<string> _availableTimeSpans = new() { "4 Hours", "12 Hours", "24 Hours", "10 Days" };

    [ObservableProperty]
    private ObservableCollection<string> _layerNames = new() { "Radar", "Precipitation", "Temperature", "Wind", "Clouds", "Satellite" };

    [ObservableProperty]
    private string _selectedLayerName = "Radar";

    public MapsViewModel()
    {
        CurrentLocation = MainViewModel.Current?.SelectedLocation ?? WeatherService.GetPredefinedCities()[0];
        InitializeRadarFrames();
    }

    private void InitializeRadarFrames()
    {
        RadarFrames.Clear();
        var baseTime = DateTime.UtcNow.AddMinutes(-90);
        for (int i = 0; i < 10; i++)
        {
            var frameTime = baseTime.AddMinutes(i * 10);
            var isNowcast = i >= 8;
            var frame = new RadarFrame
            {
                Timestamp = new DateTimeOffset(frameTime).ToUnixTimeSeconds(),
                Time = frameTime,
                Type = isNowcast ? "nowcast" : "past",
                Path = $"/v2/radar/{new DateTimeOffset(frameTime).ToUnixTimeSeconds()}/256",
                FullTileUrl = $"https://tilecache.rainviewer.com/v2/radar/{new DateTimeOffset(frameTime).ToUnixTimeSeconds()}/256/{{z}}/{{x}}/{{y}}/2/1_1.png"
            };
            RadarFrames.Add(frame);
        }

        if (RadarFrames.Count > 0)
        {
            ActiveFrameIndex = RadarFrames.Count - 2;
            ActiveFrame = RadarFrames[ActiveFrameIndex];
        }
    }

    [RelayCommand]
    public void TogglePlayPause()
    {
        if (IsPlaying)
        {
            StopPlayback();
        }
        else
        {
            StartPlayback();
        }
    }

    [RelayCommand]
    public void SelectLayer(string layerName)
    {
        SelectedLayerName = layerName;
        SelectedLayer = layerName switch
        {
            "Precipitation" => MapLayerType.Precipitation,
            "Temperature" => MapLayerType.Temperature,
            "Wind" => MapLayerType.Wind,
            "Clouds" => MapLayerType.Clouds,
            "Satellite" => MapLayerType.Satellite,
            _ => MapLayerType.Radar
        };
    }

    [RelayCommand]
    public void SelectFrame(int index)
    {
        if (index >= 0 && index < RadarFrames.Count)
        {
            ActiveFrameIndex = index;
            ActiveFrame = RadarFrames[index];
        }
    }

    [RelayCommand]
    public void ZoomIn()
    {
        if (ZoomLevel < 18.0)
            ZoomLevel += 1.0;
    }

    [RelayCommand]
    public void ZoomOut()
    {
        if (ZoomLevel > 2.0)
            ZoomLevel -= 1.0;
    }

    public void StartPlayback()
    {
        IsPlaying = true;
        if (_playbackTimer == null)
        {
            var queue = DispatcherQueue.GetForCurrentThread();
            if (queue != null)
            {
                _playbackTimer = queue.CreateTimer();
                _playbackTimer.Interval = TimeSpan.FromMilliseconds(600);
                _playbackTimer.Tick += (s, e) =>
                {
                    if (RadarFrames.Count == 0) return;
                    ActiveFrameIndex = (ActiveFrameIndex + 1) % RadarFrames.Count;
                    ActiveFrame = RadarFrames[ActiveFrameIndex];
                };
            }
        }
        _playbackTimer?.Start();
    }

    public void StopPlayback()
    {
        IsPlaying = false;
        _playbackTimer?.Stop();
    }
}
