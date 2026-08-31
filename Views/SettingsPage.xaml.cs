using Microsoft.UI.Xaml.Controls;
using WindowsWeather.ViewModels;

namespace WindowsWeather.Views;

public sealed partial class SettingsPage : Page
{
    public SettingsViewModel ViewModel { get; } = new();

    public SettingsPage()
    {
        this.InitializeComponent();
    }

    private void OnSettingChanged(object sender, SelectionChangedEventArgs e)
    {
        ViewModel.SavePreferencesCommand.Execute(null);
    }
}
