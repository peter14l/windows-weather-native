using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using WindowsWeather.Models;
using WindowsWeather.ViewModels;

namespace WindowsWeather.Views;

public sealed partial class ForecastPage : Page
{
    public ForecastViewModel ViewModel { get; } = new();

    public ForecastPage()
    {
        this.InitializeComponent();
        if (MainViewModel.Current != null)
        {
            MainViewModel.Current.PropertyChanged += async (s, e) =>
            {
                if (e.PropertyName == nameof(MainViewModel.SelectedLocation) && MainViewModel.Current.SelectedLocation != null)
                {
                    await ViewModel.InitializeAsync(MainViewModel.Current.SelectedLocation);
                }
            };
        }
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (e.Parameter is LocationItem loc)
        {
            await ViewModel.InitializeAsync(loc);
        }
        else
        {
            await ViewModel.InitializeAsync();
        }
    }

    private void OnCategoryClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string tag)
        {
            ViewModel.SelectHourlyCategory(tag);
        }
    }

    private void OnDayButtonClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is DailyWeatherItem item)
        {
            int index = ViewModel.DailyItems.IndexOf(item);
            if (index >= 0)
            {
                ViewModel.SelectDay(index);
            }
        }
    }
}
