using Microsoft.UI.Xaml.Controls;
using WindowsWeather.ViewModels;

namespace WindowsWeather.Views;

public sealed partial class SettingsPage : Page
{
    private bool _isLoaded = false;
    public SettingsViewModel ViewModel { get; } = new();

    public SettingsPage()
    {
        this.InitializeComponent();
        this.Loaded += (s, e) => _isLoaded = true;
    }

    private void OnSettingChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_isLoaded) return;
        ViewModel.SavePreferencesCommand.Execute(null);
    }
}
