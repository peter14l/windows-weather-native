using System;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;

namespace WindowsWeather.Controls
{
    public sealed partial class SunMoonArcControl : UserControl
    {
        public SunMoonArcControl()
        {
            this.InitializeComponent();
            this.Loaded += (s, e) => Redraw();
        }

        public static readonly DependencyProperty SunriseTimeProperty =
            DependencyProperty.Register(nameof(SunriseTime), typeof(string), typeof(SunMoonArcControl),
                new PropertyMetadata("06:00 AM", (d, e) => ((SunMoonArcControl)d).Redraw()));

        public string SunriseTime
        {
            get => (string)GetValue(SunriseTimeProperty);
            set => SetValue(SunriseTimeProperty, value);
        }

        public static readonly DependencyProperty SunsetTimeProperty =
            DependencyProperty.Register(nameof(SunsetTime), typeof(string), typeof(SunMoonArcControl),
                new PropertyMetadata("06:30 PM", (d, e) => ((SunMoonArcControl)d).Redraw()));

        public string SunsetTime
        {
            get => (string)GetValue(SunsetTimeProperty);
            set => SetValue(SunsetTimeProperty, value);
        }

        public static readonly DependencyProperty CurrentTimeProperty =
            DependencyProperty.Register(nameof(CurrentTime), typeof(DateTimeOffset), typeof(SunMoonArcControl),
                new PropertyMetadata(DateTimeOffset.Now, (d, e) => ((SunMoonArcControl)d).Redraw()));

        public DateTimeOffset CurrentTime
        {
            get => (DateTimeOffset)GetValue(CurrentTimeProperty);
            set => SetValue(CurrentTimeProperty, value);
        }

        public static readonly DependencyProperty TotalDaylightTextProperty =
            DependencyProperty.Register(nameof(TotalDaylightText), typeof(string), typeof(SunMoonArcControl),
                new PropertyMetadata("12 hrs 30 mins daylight"));

        public string TotalDaylightText
        {
            get => (string)GetValue(TotalDaylightTextProperty);
            set => SetValue(TotalDaylightTextProperty, value);
        }

        public static readonly DependencyProperty DawnTimeTextProperty =
            DependencyProperty.Register(nameof(DawnTimeText), typeof(string), typeof(SunMoonArcControl),
                new PropertyMetadata("Dawn: 05:35 AM"));

        public string DawnTimeText
        {
            get => (string)GetValue(DawnTimeTextProperty);
            set => SetValue(DawnTimeTextProperty, value);
        }

        public static readonly DependencyProperty DuskTimeTextProperty =
            DependencyProperty.Register(nameof(DuskTimeText), typeof(string), typeof(SunMoonArcControl),
                new PropertyMetadata("Dusk: 07:05 PM"));

        public string DuskTimeText
        {
            get => (string)GetValue(DuskTimeTextProperty);
            set => SetValue(DuskTimeTextProperty, value);
        }

        public static readonly DependencyProperty RemainingDaylightTextProperty =
            DependencyProperty.Register(nameof(RemainingDaylightText), typeof(string), typeof(SunMoonArcControl),
                new PropertyMetadata("4 hrs left"));

        public string RemainingDaylightText
        {
            get => (string)GetValue(RemainingDaylightTextProperty);
            set => SetValue(RemainingDaylightTextProperty, value);
        }

        private void OnCanvasSizeChanged(object sender, SizeChangedEventArgs e)
        {
            Redraw();
        }

        public void Redraw()
        {
            if (ArcCanvas == null || ArcCanvas.ActualWidth <= 0 || ArcCanvas.ActualHeight <= 0 ||
                HorizonLine == null || DayArcFigure == null || DayArcSegment == null ||
                NightArcFigure == null || NightArcSegment == null || CelestialOrb == null ||
                OrbBody == null || OrbIcon == null) return;

            double width = ArcCanvas.ActualWidth;
            double height = ArcCanvas.ActualHeight;

            double horizonY = height * 0.75;
            double marginX = 24;

            HorizonLine.X1 = marginX;
            HorizonLine.Y1 = horizonY;
            HorizonLine.X2 = width - marginX;
            HorizonLine.Y2 = horizonY;

            // Daylight curve (parabola from (marginX, horizonY) to (width-marginX, horizonY), apex at (width/2, 20))
            Point startPoint = new Point(marginX, horizonY);
            Point endPoint = new Point(width - marginX, horizonY);
            double apexY = 16;
            
            // Cubic Bezier control points to form smooth parabolic curve
            Point c1 = new Point(marginX + (width - 2 * marginX) * 0.2, apexY);
            Point c2 = new Point(width - marginX - (width - 2 * marginX) * 0.2, apexY);

            DayArcFigure.StartPoint = startPoint;
            DayArcSegment.Points.Clear();
            DayArcSegment.Points.Add(c1);
            DayArcSegment.Points.Add(c2);
            DayArcSegment.Points.Add(endPoint);

            // Night curve below horizon
            double nightApexY = height - 10;
            Point nc1 = new Point(width - marginX - (width - 2 * marginX) * 0.2, nightApexY);
            Point nc2 = new Point(marginX + (width - 2 * marginX) * 0.2, nightApexY);

            NightArcFigure.StartPoint = endPoint;
            NightArcSegment.Points.Clear();
            NightArcSegment.Points.Add(nc1);
            NightArcSegment.Points.Add(nc2);
            NightArcSegment.Points.Add(startPoint);

            // Calculate current progress (0.0 to 1.0) between sunrise and sunset
            DateTime now = CurrentTime.LocalDateTime;
            TimeSpan sunriseTs = TimeSpan.FromHours(6);
            TimeSpan sunsetTs = TimeSpan.FromHours(18.5);

            if (DateTime.TryParse(SunriseTime, out DateTime parsedRise))
                sunriseTs = parsedRise.TimeOfDay;
            if (DateTime.TryParse(SunsetTime, out DateTime parsedSet))
                sunsetTs = parsedSet.TimeOfDay;

            TimeSpan currentTs = now.TimeOfDay;
            bool isDaytime = currentTs >= sunriseTs && currentTs <= sunsetTs;

            double progress = 0.5;
            if (isDaytime && (sunsetTs - sunriseTs).TotalMinutes > 0)
            {
                progress = (currentTs - sunriseTs).TotalMinutes / (sunsetTs - sunriseTs).TotalMinutes;
                progress = Math.Clamp(progress, 0.0, 1.0);

                // Position on daylight bezier curve
                Point orbPos = EvaluateBezier(startPoint, c1, c2, endPoint, progress);
                Canvas.SetLeft(CelestialOrb, orbPos.X - 14);
                Canvas.SetTop(CelestialOrb, orbPos.Y - 14);

                OrbBody.Fill = new SolidColorBrush(ColorHelper.FromArgb(255, 255, 215, 0)); // Gold
                OrbIcon.Glyph = "\uE706"; // Sun
                OrbIcon.Foreground = new SolidColorBrush(ColorHelper.FromArgb(255, 139, 69, 0));
            }
            else
            {
                // Night time
                double nightLength = 24.0 * 60 - (sunsetTs - sunriseTs).TotalMinutes;
                double minutesPastSunset = (currentTs > sunsetTs) 
                    ? (currentTs - sunsetTs).TotalMinutes 
                    : (24 * 60 - sunsetTs.TotalMinutes) + currentTs.TotalMinutes;

                if (nightLength > 0)
                    progress = Math.Clamp(minutesPastSunset / nightLength, 0.0, 1.0);

                Point orbPos = EvaluateBezier(endPoint, nc1, nc2, startPoint, progress);
                Canvas.SetLeft(CelestialOrb, orbPos.X - 14);
                Canvas.SetTop(CelestialOrb, orbPos.Y - 14);

                OrbBody.Fill = new SolidColorBrush(ColorHelper.FromArgb(255, 173, 216, 230)); // Moon silver/blue
                OrbIcon.Glyph = "\uE708"; // Moon
                OrbIcon.Foreground = new SolidColorBrush(ColorHelper.FromArgb(255, 25, 25, 112));
            }
        }

        private static Point EvaluateBezier(Point p0, Point p1, Point p2, Point p3, double t)
        {
            double u = 1 - t;
            double tt = t * t;
            double uu = u * u;
            double uuu = uu * u;
            double ttt = tt * t;

            double x = uuu * p0.X + 3 * uu * t * p1.X + 3 * u * tt * p2.X + ttt * p3.X;
            double y = uuu * p0.Y + 3 * uu * t * p1.Y + 3 * u * tt * p2.Y + ttt * p3.Y;

            return new Point(x, y);
        }
    }
}
