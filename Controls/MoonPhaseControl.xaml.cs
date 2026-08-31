using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;

namespace WindowsWeather.Controls
{
    public sealed partial class MoonPhaseControl : UserControl
    {
        public MoonPhaseControl()
        {
            this.InitializeComponent();
            this.Loaded += (s, e) => RedrawMoon();
        }

        public static readonly DependencyProperty MoonPhaseValueProperty =
            DependencyProperty.Register(nameof(MoonPhaseValue), typeof(double), typeof(MoonPhaseControl),
                new PropertyMetadata(0.5, (d, e) => ((MoonPhaseControl)d).RedrawMoon()));

        // Moon phase value from 0.0 (New Moon) -> 0.25 (First Quarter) -> 0.5 (Full Moon) -> 0.75 (Last Quarter) -> 1.0 (New Moon)
        public double MoonPhaseValue
        {
            get => (double)GetValue(MoonPhaseValueProperty);
            set => SetValue(MoonPhaseValueProperty, value);
        }

        public static readonly DependencyProperty PhasePercentageTextProperty =
            DependencyProperty.Register(nameof(PhasePercentageText), typeof(string), typeof(MoonPhaseControl), new PropertyMetadata("100%"));

        public string PhasePercentageText
        {
            get => (string)GetValue(PhasePercentageTextProperty);
            set => SetValue(PhasePercentageTextProperty, value);
        }

        public static readonly DependencyProperty PhaseNameProperty =
            DependencyProperty.Register(nameof(PhaseName), typeof(string), typeof(MoonPhaseControl), new PropertyMetadata("Full Moon"));

        public string PhaseName
        {
            get => (string)GetValue(PhaseNameProperty);
            set => SetValue(PhaseNameProperty, value);
        }

        public static readonly DependencyProperty NextFullMoonTextProperty =
            DependencyProperty.Register(nameof(NextFullMoonText), typeof(string), typeof(MoonPhaseControl), new PropertyMetadata("Next Full Moon: in 14 days"));

        public string NextFullMoonText
        {
            get => (string)GetValue(NextFullMoonTextProperty);
            set => SetValue(NextFullMoonTextProperty, value);
        }

        public void RedrawMoon()
        {
            if (IlluminatedMoonPath == null) return;

            double phase = MoonPhaseValue % 1.0;
            if (phase < 0) phase += 1.0;

            // Calculate illumination percentage
            double illumination = 0.5 * (1 - Math.Cos(phase * 2 * Math.PI));
            PhasePercentageText = $"{Math.Round(illumination * 100)}%";

            // Determine Phase Name
            if (phase < 0.03 || phase > 0.97) PhaseName = "New Moon";
            else if (phase < 0.22) PhaseName = "Waxing Crescent";
            else if (phase < 0.28) PhaseName = "First Quarter";
            else if (phase < 0.47) PhaseName = "Waxing Gibbous";
            else if (phase < 0.53) PhaseName = "Full Moon";
            else if (phase < 0.72) PhaseName = "Waning Gibbous";
            else if (phase < 0.78) PhaseName = "Last Quarter";
            else PhaseName = "Waning Crescent";

            // Next Full Moon days estimation
            double daysToFull = ((0.5 - phase + 1.0) % 1.0) * 29.53;
            if (daysToFull < 0.5)
            {
                NextFullMoonText = "Full Moon tonight";
            }
            else
            {
                NextFullMoonText = $"Next Full Moon: in {Math.Round(daysToFull)} days";
            }

            // Build Geometry for illuminated portion on 100x100 circle (cx=50, cy=50, r=50)
            double r = 50.0;
            double cx = 50.0;
            double cy = 50.0;

            Point topPoint = new Point(cx, cy - r);
            Point bottomPoint = new Point(cx, cy + r);

            PathGeometry geom = new PathGeometry();
            PathFigure figure = new PathFigure
            {
                StartPoint = topPoint,
                IsClosed = true
            };

            bool isWaxing = phase <= 0.5;
            // The terminator curvature width x: ranges between -r and +r
            double xRadius = Math.Abs(Math.Cos(phase * 2 * Math.PI) * r);

            if (isWaxing)
            {
                // Right side illuminated
                // Outer limb: right semicircle arc from top to bottom
                ArcSegment outerLimb = new ArcSegment
                {
                    Point = bottomPoint,
                    Size = new Size(r, r),
                    SweepDirection = SweepDirection.Clockwise,
                    IsLargeArc = false
                };
                figure.Segments.Add(outerLimb);

                // Terminator curve back to top
                if (phase <= 0.25)
                {
                    // Crescent: terminator curves to the right
                    ArcSegment terminator = new ArcSegment
                    {
                        Point = topPoint,
                        Size = new Size(xRadius, r),
                        SweepDirection = SweepDirection.Clockwise,
                        IsLargeArc = false
                    };
                    figure.Segments.Add(terminator);
                }
                else
                {
                    // Gibbous: terminator curves into the left side
                    ArcSegment terminator = new ArcSegment
                    {
                        Point = topPoint,
                        Size = new Size(xRadius, r),
                        SweepDirection = SweepDirection.Counterclockwise,
                        IsLargeArc = false
                    };
                    figure.Segments.Add(terminator);
                }
            }
            else
            {
                // Left side illuminated
                // Outer limb: left semicircle arc from top to bottom
                ArcSegment outerLimb = new ArcSegment
                {
                    Point = bottomPoint,
                    Size = new Size(r, r),
                    SweepDirection = SweepDirection.Counterclockwise,
                    IsLargeArc = false
                };
                figure.Segments.Add(outerLimb);

                // Terminator curve back to top
                if (phase <= 0.75)
                {
                    // Waning Gibbous: terminator curves to the right
                    ArcSegment terminator = new ArcSegment
                    {
                        Point = topPoint,
                        Size = new Size(xRadius, r),
                        SweepDirection = SweepDirection.Clockwise,
                        IsLargeArc = false
                    };
                    figure.Segments.Add(terminator);
                }
                else
                {
                    // Waning Crescent: terminator curves to the left
                    ArcSegment terminator = new ArcSegment
                    {
                        Point = topPoint,
                        Size = new Size(xRadius, r),
                        SweepDirection = SweepDirection.Counterclockwise,
                        IsLargeArc = false
                    };
                    figure.Segments.Add(terminator);
                }
            }

            geom.Figures.Add(figure);
            IlluminatedMoonPath.Data = geom;
        }
    }
}
