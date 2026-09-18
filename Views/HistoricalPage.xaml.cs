using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using WindowsWeather.Models;
using WindowsWeather.ViewModels;

namespace WindowsWeather.Views;

public sealed partial class HistoricalPage : Page
{
    public HistoricalViewModel ViewModel { get; } = new();

    public HistoricalPage()
    {
        this.InitializeComponent();
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (e.Parameter is LocationItem loc)
        {
            ViewModel.Location = loc;
        }
        await ViewModel.InitializeAsync();
    }

    private void OnRangeClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string tag)
        {
            ViewModel.SelectRange(tag);
        }
    }

    private void OnMetricClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string tag)
        {
            ViewModel.SelectMetric(tag);
        }
    }
}
