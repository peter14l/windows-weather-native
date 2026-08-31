using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WindowsWeather.ViewModels;

namespace WindowsWeather.Views;

public sealed partial class MapsPage : Page
{
    public MapsViewModel ViewModel { get; } = new();

    public MapsPage()
    {
        this.InitializeComponent();
    }

    private void OnLayerButtonClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string tag)
        {
            ViewModel.SelectLayer(tag);
        }
    }
}
