using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using WindowsWeather.Models;
using WindowsWeather.ViewModels;

namespace WindowsWeather.Views;

public sealed partial class MapsPage : Page
{
    public MapsViewModel ViewModel { get; } = new();

    public MapsPage()
    {
        this.InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (e.Parameter is LocationItem loc)
        {
            ViewModel.CurrentLocation = loc;
            if (MapControl != null)
            {
                MapControl.Latitude = loc.Latitude;
                MapControl.Longitude = loc.Longitude;
                MapControl.RequestRenderTiles();
            }
        }
    }
}
