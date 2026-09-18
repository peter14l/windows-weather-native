using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WindowsWeather.ViewModels;

namespace WindowsWeather.Views;

public sealed partial class CalendarPage : Page
{
    public CalendarViewModel ViewModel { get; } = new();

    public CalendarPage()
    {
        this.InitializeComponent();
    }

    protected override void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        ViewModel.GenerateCalendarMatrix();
    }

    private void OnMonthTabClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Content is string monthName)
        {
            int index = ViewModel.Months.IndexOf(monthName);
            if (index >= 0)
            {
                ViewModel.SelectMonthByIndex(index);
            }
        }
    }

    private void OnCalendarDayClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is CalendarDayItem day)
        {
            ViewModel.SelectDayItem(day);
        }
    }
}
