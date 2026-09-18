using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WindowsWeather.Models;
using WindowsWeather.ViewModels;

namespace WindowsWeather.Views;

public sealed partial class FavoritesPage : Page
{
    public FavoritesViewModel ViewModel { get; } = new();

    public FavoritesPage()
    {
        this.InitializeComponent();
    }

    protected override void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        ViewModel.LoadFavorites();
    }

    private async void OnSearchTextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        if (args.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
        {
            await ViewModel.SearchLocationsAsync(sender.Text);
        }
    }

    private async void OnSuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if (args.SelectedItem is LocationItem loc)
        {
            await ViewModel.AddFavoriteAsync(loc);
            sender.Text = string.Empty;
        }
    }

    private void OnCityCardClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is LocationItem loc)
        {
            // Switch main location and navigate to Forecast
            MainViewModel.Current?.SelectLocationCommand.Execute(loc);
            Frame.Navigate(typeof(ForecastPage), loc);
        }
    }

    private void OnPinToTopClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is LocationItem loc)
        {
            ViewModel.PinToTop(loc);
        }
    }

    private void OnSetDefaultClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is LocationItem loc)
        {
            ViewModel.SetDefaultLocation(loc);
            ViewModel.LoadFavorites();
            MainViewModel.Current?.RefreshFavoritesList();
        }
    }

    private void OnRemoveClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is LocationItem loc)
        {
            ViewModel.RemoveFavorite(loc);
            ViewModel.LoadFavorites();
            MainViewModel.Current?.RefreshFavoritesList();
        }
    }
}
