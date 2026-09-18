using System;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;

namespace WindowsWeather.Controls
{
    public sealed partial class CompassControl : UserControl
    {
        public CompassControl()
        {
            this.InitializeComponent();
            this.Loaded += (s, e) => UpdateCompass();
        }

        public static readonly DependencyProperty WindDegreesProperty =
            DependencyProperty.Register(nameof(WindDegrees), typeof(double), typeof(CompassControl),
                new PropertyMetadata(0.0, (d, e) => ((CompassControl)d).UpdateCompass()));

        public double WindDegrees
        {
            get => (double)GetValue(WindDegreesProperty);
            set => SetValue(WindDegreesProperty, value);
        }

        public static readonly DependencyProperty WindSpeedProperty =
            DependencyProperty.Register(nameof(WindSpeed), typeof(double), typeof(CompassControl),
                new PropertyMetadata(0.0, (d, e) => ((CompassControl)d).UpdateBeaufort()));

        public double WindSpeed
        {
            get => (double)GetValue(WindSpeedProperty);
            set => SetValue(WindSpeedProperty, value);
        }

        public static readonly DependencyProperty WindGustProperty =
            DependencyProperty.Register(nameof(WindGust), typeof(double), typeof(CompassControl),
                new PropertyMetadata(0.0));

        public double WindGust
        {
            get => (double)GetValue(WindGustProperty);
            set => SetValue(WindGustProperty, value);
        }

        public static readonly DependencyProperty SpeedUnitProperty =
            DependencyProperty.Register(nameof(SpeedUnit), typeof(string), typeof(CompassControl),
                new PropertyMetadata("km/h"));

        public string SpeedUnit
        {
            get => (string)GetValue(SpeedUnitProperty);
            set => SetValue(SpeedUnitProperty, value);
        }

        public static readonly DependencyProperty CardinalDirectionProperty =
            DependencyProperty.Register(nameof(CardinalDirection), typeof(string), typeof(CompassControl),
                new PropertyMetadata("N"));

        public string CardinalDirection
        {
            get => (string)GetValue(CardinalDirectionProperty);
            set => SetValue(CardinalDirectionProperty, value);
        }

        public static readonly DependencyProperty BeaufortScaleTextProperty =
            DependencyProperty.Register(nameof(BeaufortScaleText), typeof(string), typeof(CompassControl),
                new PropertyMetadata("Force 0: Calm"));

        public string BeaufortScaleText
        {
            get => (string)GetValue(BeaufortScaleTextProperty);
            set => SetValue(BeaufortScaleTextProperty, value);
        }

        private void OnTicksCanvasLoaded(object sender, RoutedEventArgs e)
        {
            DrawTicks();
        }

        private void DrawTicks()
        {
            if (TicksCanvas == null) return;
            TicksCanvas.Children.Clear();

            double center = 90;
            double radius = 76;

            for (int i = 0; i < 16; i++)
            {
                double angleDeg = i * 22.5;
                double angleRad = angleDeg * Math.PI / 180.0;

                bool isMajor = (i % 4 == 0);
                double tickLen = isMajor ? 8 : 4;
                double rInner = radius - tickLen;

                double x1 = center + radius * Math.Sin(angleRad);
                double y1 = center - radius * Math.Cos(angleRad);
                double x2 = center + rInner * Math.Sin(angleRad);
                double y2 = center - rInner * Math.Cos(angleRad);

                string brushKey = isMajor ? "TextFillColorSecondaryBrush" : "DividerStrokeColorDefaultBrush";
                Brush strokeBrush = (Application.Current.Resources.TryGetValue(brushKey, out object res) && res is Brush b)
                    ? b
                    : new SolidColorBrush(isMajor ? ColorHelper.FromArgb(200, 180, 180, 180) : ColorHelper.FromArgb(60, 128, 128, 128));

                Line line = new Line
                {
                    X1 = x1,
                    Y1 = y1,
                    X2 = x2,
                    Y2 = y2,
                    Stroke = strokeBrush,
                    StrokeThickness = isMajor ? 2 : 1
                };
                TicksCanvas.Children.Add(line);
            }
        }

        private void UpdateCompass()
        {
            if (NeedleRotation != null)
            {
                NeedleRotation.Angle = WindDegrees;
            }

            CardinalDirection = DegreesTo16Point(WindDegrees);
            UpdateBeaufort();
        }

        private void UpdateBeaufort()
        {
            // Wind speed in km/h
            double speed = WindSpeed;
            if (SpeedUnit.Equals("mph", StringComparison.OrdinalIgnoreCase))
            {
                speed *= 1.60934;
            }
            else if (SpeedUnit.Equals("m/s", StringComparison.OrdinalIgnoreCase))
            {
                speed *= 3.6;
            }

            BeaufortScaleText = speed switch
            {
                < 1 => "Force 0: Calm",
                < 6 => "Force 1: Light Air",
                < 12 => "Force 2: Light Breeze",
                < 20 => "Force 3: Gentle Breeze",
                < 29 => "Force 4: Moderate Breeze",
                < 39 => "Force 5: Fresh Breeze",
                < 50 => "Force 6: Strong Breeze",
                < 62 => "Force 7: High Wind",
                < 75 => "Force 8: Gale",
                < 89 => "Force 9: Strong Gale",
                < 103 => "Force 10: Storm",
                < 118 => "Force 11: Violent Storm",
                _ => "Force 12: Hurricane"
            };
        }

        public static string DegreesTo16Point(double deg)
        {
            string[] directions = { "N", "NNE", "NE", "ENE", "E", "ESE", "SE", "SSE", "S", "SSW", "SW", "WSW", "W", "WNW", "NW", "NNW" };
            int index = (int)Math.Round(((deg % 360) / 22.5)) % 16;
            if (index < 0) index += 16;
            return directions[index];
        }
    }
}
