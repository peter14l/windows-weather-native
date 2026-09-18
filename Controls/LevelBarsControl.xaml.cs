using System;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace WindowsWeather.Controls
{
    public enum LevelType
    {
        Humidity,
        Visibility,
        Pressure
    }

    public sealed partial class LevelBarsControl : UserControl
    {
        public LevelBarsControl()
        {
            this.InitializeComponent();
            this.Loaded += (s, e) => UpdateBars();
        }

        public static readonly DependencyProperty TypeProperty =
            DependencyProperty.Register(nameof(Type), typeof(LevelType), typeof(LevelBarsControl),
                new PropertyMetadata(LevelType.Humidity, (d, e) => ((LevelBarsControl)d).UpdateBars()));

        public LevelType Type
        {
            get => (LevelType)GetValue(TypeProperty);
            set => SetValue(TypeProperty, value);
        }

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(nameof(Value), typeof(double), typeof(LevelBarsControl),
                new PropertyMetadata(0.0, (d, e) => ((LevelBarsControl)d).UpdateBars()));

        public double Value
        {
            get => (double)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        public static readonly DependencyProperty ValueTextProperty =
            DependencyProperty.Register(nameof(ValueText), typeof(string), typeof(LevelBarsControl), new PropertyMetadata("0"));

        public string ValueText
        {
            get => (string)GetValue(ValueTextProperty);
            set => SetValue(ValueTextProperty, value);
        }

        public static readonly DependencyProperty UnitTextProperty =
            DependencyProperty.Register(nameof(UnitText), typeof(string), typeof(LevelBarsControl), new PropertyMetadata("%"));

        public string UnitText
        {
            get => (string)GetValue(UnitTextProperty);
            set => SetValue(UnitTextProperty, value);
        }

        public static readonly DependencyProperty SecondaryTextProperty =
            DependencyProperty.Register(nameof(SecondaryText), typeof(string), typeof(LevelBarsControl), new PropertyMetadata(string.Empty));

        public string SecondaryText
        {
            get => (string)GetValue(SecondaryTextProperty);
            set => SetValue(SecondaryTextProperty, value);
        }

        public static readonly DependencyProperty RatingTextProperty =
            DependencyProperty.Register(nameof(RatingText), typeof(string), typeof(LevelBarsControl), new PropertyMetadata("Normal"));

        public string RatingText
        {
            get => (string)GetValue(RatingTextProperty);
            set => SetValue(RatingTextProperty, value);
        }

        public static readonly DependencyProperty RangeSummaryTextProperty =
            DependencyProperty.Register(nameof(RangeSummaryText), typeof(string), typeof(LevelBarsControl), new PropertyMetadata(string.Empty));

        public string RangeSummaryText
        {
            get => (string)GetValue(RangeSummaryTextProperty);
            set => SetValue(RangeSummaryTextProperty, value);
        }

        public static readonly DependencyProperty Bar1BrushProperty = DependencyProperty.Register(nameof(Bar1Brush), typeof(Brush), typeof(LevelBarsControl), new PropertyMetadata(null));
        public Brush Bar1Brush { get => (Brush)GetValue(Bar1BrushProperty); set => SetValue(Bar1BrushProperty, value); }

        public static readonly DependencyProperty Bar2BrushProperty = DependencyProperty.Register(nameof(Bar2Brush), typeof(Brush), typeof(LevelBarsControl), new PropertyMetadata(null));
        public Brush Bar2Brush { get => (Brush)GetValue(Bar2BrushProperty); set => SetValue(Bar2BrushProperty, value); }

        public static readonly DependencyProperty Bar3BrushProperty = DependencyProperty.Register(nameof(Bar3Brush), typeof(Brush), typeof(LevelBarsControl), new PropertyMetadata(null));
        public Brush Bar3Brush { get => (Brush)GetValue(Bar3BrushProperty); set => SetValue(Bar3BrushProperty, value); }

        public static readonly DependencyProperty Bar4BrushProperty = DependencyProperty.Register(nameof(Bar4Brush), typeof(Brush), typeof(LevelBarsControl), new PropertyMetadata(null));
        public Brush Bar4Brush { get => (Brush)GetValue(Bar4BrushProperty); set => SetValue(Bar4BrushProperty, value); }

        public static readonly DependencyProperty Bar5BrushProperty = DependencyProperty.Register(nameof(Bar5Brush), typeof(Brush), typeof(LevelBarsControl), new PropertyMetadata(null));
        public Brush Bar5Brush { get => (Brush)GetValue(Bar5BrushProperty); set => SetValue(Bar5BrushProperty, value); }

        public void UpdateBars()
        {
            Brush inactive = (Application.Current.Resources.TryGetValue("DividerStrokeColorDefaultBrush", out object inactRes) && inactRes is Brush ib)
                ? ib
                : new SolidColorBrush(ColorHelper.FromArgb(60, 128, 128, 128));
            Brush active = (Application.Current.Resources.TryGetValue("AccentFillColorDefaultBrush", out object actRes) && actRes is Brush ab)
                ? ab
                : new SolidColorBrush(ColorHelper.FromArgb(255, 0, 120, 215));

            int activeCount = 0;

            if (Type == LevelType.Humidity)
            {
                ValueText = $"{Math.Round(Value)}";
                UnitText = "%";
                if (Value < 30)
                {
                    activeCount = 1;
                    RatingText = "Dry";
                    RangeSummaryText = "Relative humidity is low";
                }
                else if (Value <= 50)
                {
                    activeCount = 2;
                    RatingText = "Comfortable";
                    RangeSummaryText = "Ideal indoor & outdoor level";
                }
                else if (Value <= 70)
                {
                    activeCount = 3;
                    RatingText = "Humid";
                    RangeSummaryText = "Slightly muggy";
                }
                else if (Value <= 85)
                {
                    activeCount = 4;
                    RatingText = "Very Humid";
                    RangeSummaryText = "High moisture content";
                }
                else
                {
                    activeCount = 5;
                    RatingText = "Extremely Humid";
                    RangeSummaryText = "Near saturation / rain possible";
                }
            }
            else if (Type == LevelType.Visibility)
            {
                double km = Value > 100 ? Value / 1000.0 : Value; // handle meters or km
                ValueText = $"{km:0.0}";
                UnitText = "km";
                if (km < 1.0)
                {
                    activeCount = 1;
                    RatingText = "Very Poor";
                    RangeSummaryText = "Dense fog or heavy precipitation";
                }
                else if (km < 4.0)
                {
                    activeCount = 2;
                    RatingText = "Poor";
                    RangeSummaryText = "Moderate fog, mist or haze";
                }
                else if (km < 10.0)
                {
                    activeCount = 3;
                    RatingText = "Moderate";
                    RangeSummaryText = "Slight haze";
                }
                else if (km < 20.0)
                {
                    activeCount = 4;
                    RatingText = "Good";
                    RangeSummaryText = "Clear conditions";
                }
                else
                {
                    activeCount = 5;
                    RatingText = "Excellent";
                    RangeSummaryText = "Crystal clear horizon";
                }
            }
            else
            {
                // Pressure (hPa / mbar)
                ValueText = $"{Math.Round(Value)}";
                UnitText = "hPa";
                if (Value < 1000) { activeCount = 1; RatingText = "Low"; RangeSummaryText = "Stormy / unsettled weather"; }
                else if (Value < 1010) { activeCount = 2; RatingText = "Below Normal"; RangeSummaryText = "Changeable conditions"; }
                else if (Value < 1018) { activeCount = 3; RatingText = "Normal"; RangeSummaryText = "Standard atmospheric level"; }
                else if (Value < 1025) { activeCount = 4; RatingText = "High"; RangeSummaryText = "Fair & stable weather"; }
                else { activeCount = 5; RatingText = "Very High"; RangeSummaryText = "Strong high pressure ridge"; }
            }

            Bar1Brush = activeCount >= 1 ? active : inactive;
            Bar2Brush = activeCount >= 2 ? active : inactive;
            Bar3Brush = activeCount >= 3 ? active : inactive;
            Bar4Brush = activeCount >= 4 ? active : inactive;
            Bar5Brush = activeCount >= 5 ? active : inactive;
        }
    }
}
