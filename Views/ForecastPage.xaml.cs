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
        UpdateCategoryPillStyles(ViewModel.SelectedCategory.ToString());
    }

    private void OnCategoryClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string tag)
        {
            UpdateCategoryPillStyles(tag);
            ViewModel.SelectHourlyCategory(tag);
        }
    }

    private void UpdateCategoryPillStyles(string activeTag)
    {
        if (CategoryPillsPanel == null) return;
        foreach (var child in CategoryPillsPanel.Children)
        {
            if (child is Button btn)
            {
                bool isSelected = string.Equals(btn.Tag as string, activeTag, StringComparison.OrdinalIgnoreCase);
                btn.Style = (Style)Application.Current.Resources[isSelected ? "AccentButtonStyle" : "SubtleButtonStyle"];
            }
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
