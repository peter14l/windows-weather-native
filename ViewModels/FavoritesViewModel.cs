using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WindowsWeather.Models;
using WindowsWeather.Services;

namespace WindowsWeather.ViewModels;

public partial class FavoritesViewModel : ObservableObject
{
    private readonly IWeatherService _weatherService;
    private readonly ISettingsService _settingsService;

    [ObservableProperty]
    private ObservableCollection<LocationItem> _favoriteLocations = new();

    [ObservableProperty]
    private LocationItem? _selectedLocation;

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private ObservableCollection<LocationItem> _searchResults = new();

    [ObservableProperty]
    private bool _isSearching;

    public FavoritesViewModel(IWeatherService weatherService, ISettingsService settingsService)
    {
        _weatherService = weatherService;
        _settingsService = settingsService;
        LoadFavorites();
    }

    public FavoritesViewModel() : this(new WeatherService(), SettingsService.Instance)
    {
    }

    public void LoadFavorites()
    {
        FavoriteLocations.Clear();
        foreach (var loc in _settingsService.Settings.SavedLocations)
        {
            FavoriteLocations.Add(loc);
        }
    }

    [RelayCommand]
    public async Task SearchLocationsAsync(string query)
    {
        SearchQuery = query;
        if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < 2)
        {
            SearchResults.Clear();
            return;
        }

        IsSearching = true;
        try
        {
            var results = await _weatherService.SearchLocationsAsync(query);
            SearchResults.Clear();
            foreach (var r in results)
            {
                SearchResults.Add(r);
            }
        }
        finally
        {
            IsSearching = false;
        }
    }

    [RelayCommand]
    public async Task AddFavoriteAsync(LocationItem location)
    {
        if (location == null) return;
        if (!FavoriteLocations.Contains(location))
        {
            location.IsFavorite = true;
            FavoriteLocations.Add(location);
            _settingsService.Settings.SavedLocations.Add(location);
            _settingsService.SaveSettings();

            // Refresh weather info for the new location
            try
            {
                var weather = await _weatherService.GetWeatherDataAsync(location);
                location.CurrentTemp = weather.CurrentTemp;
                location.ConditionText = weather.CurrentWeatherDescription;
                location.WeatherIconGlyph = weather.CurrentWeatherIconGlyph;
            }
            catch
            {
            }
        }
    }

    [RelayCommand]
    public void RemoveFavorite(LocationItem location)
    {
        if (location == null) return;
        FavoriteLocations.Remove(location);
        _settingsService.Settings.SavedLocations.Remove(location);
        _settingsService.SaveSettings();
    }

    [RelayCommand]
    public void SetDefaultLocation(LocationItem location)
    {
        if (location == null) return;
        _settingsService.Settings.DefaultLocation = location;
        _settingsService.SaveSettings();
    }

    [RelayCommand]
    public void PinToTop(LocationItem location)
    {
        if (location == null) return;
        int idx = FavoriteLocations.IndexOf(location);
        if (idx > 0)
        {
            FavoriteLocations.Move(idx, 0);
            _settingsService.Settings.SavedLocations.Clear();
            foreach (var f in FavoriteLocations)
            {
                _settingsService.Settings.SavedLocations.Add(f);
            }
            _settingsService.SaveSettings();
        }
    }
}
