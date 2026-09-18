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
        this.InitializeComponent();
        this.Title = "Weather";

        try
        {
            this.SystemBackdrop = new Microsoft.UI.Xaml.Media.MicaBackdrop
            {
                Kind = Microsoft.UI.Composition.SystemBackdrops.MicaKind.BaseAlt
            };
        }
        catch { }

        WindowsWeather.Helpers.ThemeHelper.RootElement = RootGrid;
        WindowsWeather.Helpers.ThemeHelper.ApplyTheme(WindowsWeather.Services.SettingsService.Instance.Settings.Theme);

        // Initial default navigation to ForecastPage
        ContentFrame.Navigate(typeof(ForecastPage), null, new DrillInNavigationTransitionInfo());
        if (NavView.MenuItems.Count > 0)
        {
            NavView.SelectedItem = NavView.MenuItems[0];
        }

        _ = ViewModel.InitializeStartupLocationAsync();
    }

    private void OnRootGridLoaded(object sender, RoutedEventArgs e)
    {
        try
        {
            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);
            WindowsWeather.Helpers.ThemeHelper.RootElement = RootGrid;
            WindowsWeather.Helpers.ThemeHelper.ApplyTheme(WindowsWeather.Services.SettingsService.Instance.Settings.Theme);
        }
        catch { }
    }

    private void OnNavViewItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
    {
        if (args.IsSettingsInvoked)
        {
            if (ContentFrame.CurrentSourcePageType != typeof(SettingsPage))
            {
                ContentFrame.Navigate(typeof(SettingsPage), null, new DrillInNavigationTransitionInfo());
            }
            return;
        }

        if (args.InvokedItemContainer is NavigationViewItem item && item.Tag is string tag)
        {
            NavigateToTag(tag);
        }
    }

    private void NavigateToTag(string tag)
    {
        Type pageType = tag switch
        {
            "Forecast" => typeof(ForecastPage),
            "Maps" => typeof(MapsPage),
            "Historical" => typeof(HistoricalPage),
            "Calendar" => typeof(CalendarPage),
            "Favorites" => typeof(FavoritesPage),
            _ => typeof(ForecastPage)
        };

        if (ContentFrame.CurrentSourcePageType != pageType)
        {
            ContentFrame.Navigate(pageType, ViewModel.SelectedLocation, new DrillInNavigationTransitionInfo());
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

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);
}
