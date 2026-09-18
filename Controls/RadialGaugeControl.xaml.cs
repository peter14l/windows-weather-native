using System;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;

namespace WindowsWeather.Controls
{
    public enum GaugeMode
    {
        AQI,
        UV
    }

    public sealed partial class RadialGaugeControl : UserControl
    {
        public RadialGaugeControl()
        {
            this.InitializeComponent();
            this.Loaded += (s, e) => Redraw();
        }

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(nameof(Value), typeof(double), typeof(RadialGaugeControl),
                new PropertyMetadata(0.0, (d, e) => ((RadialGaugeControl)d).Redraw()));

        public double Value
        {
            get => (double)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        public static readonly DependencyProperty MaxValueProperty =
            DependencyProperty.Register(nameof(MaxValue), typeof(double), typeof(RadialGaugeControl),
                new PropertyMetadata(100.0, (d, e) => ((RadialGaugeControl)d).Redraw()));

        public double MaxValue
        {
            get => (double)GetValue(MaxValueProperty);
            set => SetValue(MaxValueProperty, value);
        }

        public static readonly DependencyProperty ModeProperty =
            DependencyProperty.Register(nameof(Mode), typeof(GaugeMode), typeof(RadialGaugeControl),
                new PropertyMetadata(GaugeMode.AQI, (d, e) => ((RadialGaugeControl)d).Redraw()));

        public GaugeMode Mode
        {
            get => (GaugeMode)GetValue(ModeProperty);
            set => SetValue(ModeProperty, value);
        }

        public static readonly DependencyProperty ValueTextProperty =
            DependencyProperty.Register(nameof(ValueText), typeof(string), typeof(RadialGaugeControl),
                new PropertyMetadata("0"));

        public string ValueText
        {
            get => (string)GetValue(ValueTextProperty);
            set => SetValue(ValueTextProperty, value);
        }

        public static readonly DependencyProperty UnitTextProperty =
            DependencyProperty.Register(nameof(UnitText), typeof(string), typeof(RadialGaugeControl),
                new PropertyMetadata(string.Empty));

        public string UnitText
        {
            get => (string)GetValue(UnitTextProperty);
            set => SetValue(UnitTextProperty, value);
        }

        public static readonly DependencyProperty LevelDescriptionProperty =
            DependencyProperty.Register(nameof(LevelDescription), typeof(string), typeof(RadialGaugeControl),
                new PropertyMetadata("Good"));

        public string LevelDescription
        {
            get => (string)GetValue(LevelDescriptionProperty);
            set => SetValue(LevelDescriptionProperty, value);
        }

        public static readonly DependencyProperty SubtitleTextProperty =
            DependencyProperty.Register(nameof(SubtitleText), typeof(string), typeof(RadialGaugeControl),
                new PropertyMetadata(string.Empty));

        public string SubtitleText
        {
            get => (string)GetValue(SubtitleTextProperty);
            set => SetValue(SubtitleTextProperty, value);
        }

        public static readonly DependencyProperty LevelBrushProperty =
            DependencyProperty.Register(nameof(LevelBrush), typeof(Brush), typeof(RadialGaugeControl),
                new PropertyMetadata(new SolidColorBrush(ColorHelper.FromArgb(255, 46, 204, 113))));

        public Brush LevelBrush
        {
            get => (Brush)GetValue(LevelBrushProperty);
            set => SetValue(LevelBrushProperty, value);
        }

        private void OnGaugeCanvasLoaded(object sender, RoutedEventArgs e) => Redraw();
        private void OnGaugeCanvasSizeChanged(object sender, SizeChangedEventArgs e) => Redraw();

        public void Redraw()
        {
            if (GaugeCanvas == null || TrackPath == null || ProgressPath == null || NeedleIndicator == null) return;

            double cx = 90;
            double cy = 90;
            double radius = 65;

            // Arc goes from 140 degrees (bottom-left) to 400 degrees (bottom-right), span = 260 degrees
            double startAngle = 140;
            double totalSpan = 260;

            // Draw Track Arc
            TrackPath.Data = CreateArcGeometry(cx, cy, radius, startAngle, totalSpan);

            // Compute Progress
            double max = MaxValue > 0 ? MaxValue : (Mode == GaugeMode.UV ? 11 : 300);
            double progress = Math.Clamp(Value / max, 0.0, 1.0);
            double currentSpan = Math.Max(1.0, progress * totalSpan);

            ProgressPath.Data = CreateArcGeometry(cx, cy, radius, startAngle, currentSpan);

            // Color & Description evaluation
            Windows.UI.Color activeColor;
            if (Mode == GaugeMode.UV)
            {
                ValueText = Value.ToString("0.0");
                UnitText = "UV Index";
                if (Value <= 2.9) { activeColor = ColorHelper.FromArgb(255, 46, 204, 113); LevelDescription = "Low"; SubtitleText = "No protection required"; }
                else if (Value <= 5.9) { activeColor = ColorHelper.FromArgb(255, 241, 196, 15); LevelDescription = "Moderate"; SubtitleText = "Wear sunscreen & hat"; }
                else if (Value <= 7.9) { activeColor = ColorHelper.FromArgb(255, 230, 126, 34); LevelDescription = "High"; SubtitleText = "Seek shade midday"; }
                else if (Value <= 10.9) { activeColor = ColorHelper.FromArgb(255, 231, 76, 60); LevelDescription = "Very High"; SubtitleText = "Extra protection needed"; }
                else { activeColor = ColorHelper.FromArgb(255, 155, 89, 182); LevelDescription = "Extreme"; SubtitleText = "Avoid sun outside"; }
            }
            else
            {
                // AQI
                ValueText = Math.Round(Value).ToString();
                UnitText = "US AQI";
                if (Value <= 50) { activeColor = ColorHelper.FromArgb(255, 46, 204, 113); LevelDescription = "Good"; SubtitleText = "Air quality is satisfactory"; }
                else if (Value <= 100) { activeColor = ColorHelper.FromArgb(255, 241, 196, 15); LevelDescription = "Moderate"; SubtitleText = "Acceptable air quality"; }
                else if (Value <= 150) { activeColor = ColorHelper.FromArgb(255, 230, 126, 34); LevelDescription = "Unhealthy (Sensitive)"; SubtitleText = "Sensitive groups wear mask"; }
                else if (Value <= 200) { activeColor = ColorHelper.FromArgb(255, 231, 76, 60); LevelDescription = "Unhealthy"; SubtitleText = "Everyone may experience effects"; }
                else if (Value <= 300) { activeColor = ColorHelper.FromArgb(255, 155, 89, 182); LevelDescription = "Very Unhealthy"; SubtitleText = "Health alert for all"; }
                else { activeColor = ColorHelper.FromArgb(255, 142, 68, 173); LevelDescription = "Hazardous"; SubtitleText = "Emergency warning"; }
            }

            LevelBrush = new SolidColorBrush(activeColor);
            ProgressPath.Stroke = LevelBrush;

            // Needle indicator dot position at current angle
            double currentAngleRad = (startAngle + currentSpan) * Math.PI / 180.0;
            double needleX = cx + radius * Math.Cos(currentAngleRad);
            double needleY = cy + radius * Math.Sin(currentAngleRad);

            Canvas.SetLeft(NeedleIndicator, needleX - 8);
            Canvas.SetTop(NeedleIndicator, needleY - 8);
        }

        private static PathGeometry CreateArcGeometry(double cx, double cy, double r, double startAngleDeg, double sweepAngleDeg)
        {
            double endAngleDeg = startAngleDeg + sweepAngleDeg;
            double startRad = startAngleDeg * Math.PI / 180.0;
            double endRad = endAngleDeg * Math.PI / 180.0;

            Point startPoint = new Point(cx + r * Math.Cos(startRad), cy + r * Math.Sin(startRad));
            Point endPoint = new Point(cx + r * Math.Cos(endRad), cy + r * Math.Sin(endRad));

            PathFigure figure = new PathFigure
            {
                StartPoint = startPoint,
                IsClosed = false
            };

            ArcSegment arc = new ArcSegment
            {
                Point = endPoint,
                Size = new Size(r, r),
                SweepDirection = SweepDirection.Clockwise,
                IsLargeArc = sweepAngleDeg > 180.0
            };

            figure.Segments.Add(arc);

            PathGeometry geometry = new PathGeometry();
            geometry.Figures.Add(figure);
            return geometry;
        }
    }
}
