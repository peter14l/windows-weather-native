using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;

namespace WindowsWeather.Controls
{
    [ContentProperty(Name = nameof(CardContent))]
    public sealed partial class WeatherCard : UserControl
    {
        public WeatherCard()
        {
            this.InitializeComponent();
        }

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(nameof(Title), typeof(string), typeof(WeatherCard), new PropertyMetadata(string.Empty));

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public static readonly DependencyProperty HeaderIconProperty =
            DependencyProperty.Register(nameof(HeaderIcon), typeof(string), typeof(WeatherCard), new PropertyMetadata("\uE946"));

        public string HeaderIcon
        {
            get => (string)GetValue(HeaderIconProperty);
            set => SetValue(HeaderIconProperty, value);
        }

        public static readonly DependencyProperty HeaderTrailingContentProperty =
            DependencyProperty.Register(nameof(HeaderTrailingContent), typeof(object), typeof(WeatherCard), new PropertyMetadata(null));

        public object HeaderTrailingContent
        {
            get => GetValue(HeaderTrailingContentProperty);
            set => SetValue(HeaderTrailingContentProperty, value);
        }

        public static readonly DependencyProperty CardContentProperty =
            DependencyProperty.Register(nameof(CardContent), typeof(object), typeof(WeatherCard), new PropertyMetadata(null));

        public object CardContent
        {
            get => GetValue(CardContentProperty);
            set => SetValue(CardContentProperty, value);
        }
    }
}
