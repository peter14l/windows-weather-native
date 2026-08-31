using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using WindowsWeather.Models;
using WindowsWeather.ViewModels;
using WindowsWeather.Views;

namespace WindowsWeather;

public sealed partial class MainWindow : Window
{
    public MainViewModel ViewModel { get; } = new();

    public MainWindow()
    {
        try
        {
            System.IO.File.AppendAllText("F:\\Weather\\startup.log", $"MainWindow.ctor start\n");
            this.InitializeComponent();
            System.IO.File.AppendAllText("F:\\Weather\\startup.log", $"MainWindow.InitializeComponent done\n");

            this.Title = "Weather";
            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);

            try
            {
                if (this.AppWindow != null)
                {
                    this.AppWindow.Title = "Weather";
                    this.AppWindow.Resize(new Windows.Graphics.SizeInt32(1300, 840));
                    this.AppWindow.Show(true);
                }
            }
            catch { }

            // Initial default navigation to ForecastPage
            ContentFrame.Navigate(typeof(ForecastPage), null, new DrillInNavigationTransitionInfo());
            if (NavView.MenuItems.Count > 0)
            {
                NavView.SelectedItem = NavView.MenuItems[0];
            }

            _ = ViewModel.RefreshAsync();
            System.IO.File.AppendAllText("F:\\Weather\\startup.log", $"MainWindow.ctor completed successfully\n");
        }
        catch (Exception ex)
        {
            System.IO.File.AppendAllText("F:\\Weather\\startup.log", $"Exception in MainWindow ctor: {ex}\n");
        }
    }

    private void OnNavViewSelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.IsSettingsSelected)
        {
            ContentFrame.Navigate(typeof(SettingsPage), null, new DrillInNavigationTransitionInfo());
            return;
        }

        if (args.SelectedItem is NavigationViewItem item && item.Tag is string tag)
        {
            Type? pageType = tag switch
            {
                "Forecast" => typeof(ForecastPage),
                "Maps" => typeof(MapsPage),
                "Historical" => typeof(HistoricalPage),
                "Calendar" => typeof(CalendarPage),
                "Favorites" => typeof(FavoritesPage),
                _ => typeof(ForecastPage)
            };

            if (pageType != null && ContentFrame.CurrentSourcePageType != pageType)
            {
                ContentFrame.Navigate(pageType, ViewModel.SelectedLocation, new DrillInNavigationTransitionInfo());
            }
        }
    }

    private async void OnSearchTextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        if (args.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
        {
            await ViewModel.SearchQueryChangedAsync(sender.Text);
        }
    }

    private async void OnSuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if (args.SelectedItem is LocationItem loc)
        {
            await ViewModel.AddLocationToSavedAsync(loc);
            ContentFrame.Navigate(typeof(ForecastPage), loc, new DrillInNavigationTransitionInfo());
            sender.Text = string.Empty;
        }
    }

    private async void OnCityPillClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is LocationItem loc)
        {
            await ViewModel.SelectLocationAsync(loc);
            ContentFrame.Navigate(typeof(ForecastPage), loc, new DrillInNavigationTransitionInfo());
        }
    }
}
