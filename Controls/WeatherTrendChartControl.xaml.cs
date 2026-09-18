using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using WindowsWeather.Models;
using XamlPath = Microsoft.UI.Xaml.Shapes.Path;
using XamlLine = Microsoft.UI.Xaml.Shapes.Line;
using XamlEllipse = Microsoft.UI.Xaml.Shapes.Ellipse;
using XamlRectangle = Microsoft.UI.Xaml.Shapes.Rectangle;

namespace WindowsWeather.Controls
{
    public sealed partial class WeatherTrendChartControl : UserControl
    {
        private List<ClimateTrendPoint> _cachedPoints = new();
        private List<Point> _maxCoords = new();
        private List<Point> _minCoords = new();

        public WeatherTrendChartControl()
        {
            this.InitializeComponent();
            this.Loaded += (s, e) =>
            {
                if (TrendData == null || TrendData.Count == 0)
                {
                    TrendData = GenerateSampleTrends();
                }
                RedrawChart();
                RedrawDonut();
            };
        }

        public static readonly DependencyProperty TrendDataProperty =
            DependencyProperty.Register(nameof(TrendData), typeof(IList<ClimateTrendPoint>), typeof(WeatherTrendChartControl),
                new PropertyMetadata(null, (d, e) => ((WeatherTrendChartControl)d).OnTrendDataChanged()));

        public IList<ClimateTrendPoint> TrendData
        {
            get => (IList<ClimateTrendPoint>)GetValue(TrendDataProperty);
            set => SetValue(TrendDataProperty, value);
        }

        private void OnTrendDataChanged()
        {
            RedrawChart();
        }

        private void OnChartSizeChanged(object sender, SizeChangedEventArgs e)
        {
            RedrawChart();
        }

        private void OnDonutCanvasLoaded(object sender, RoutedEventArgs e)
        {
            RedrawDonut();
        }

        public void RedrawChart()
        {
            if (ChartCanvas == null || ChartCanvas.ActualWidth <= 0 || ChartCanvas.ActualHeight <= 0) return;

            ChartCanvas.Children.Clear();
            _maxCoords.Clear();
            _minCoords.Clear();

            var data = TrendData ?? GenerateSampleTrends();
            _cachedPoints = data.ToList();
            if (_cachedPoints.Count < 2) return;

            double width = ChartCanvas.ActualWidth;
            double height = ChartCanvas.ActualHeight;

            double padLeft = 32;
            double padRight = 24;
            double padTop = 20;
            double padBottom = 30;

            double plotW = width - padLeft - padRight;
            double plotH = height - padTop - padBottom;

            double maxT = _cachedPoints.Max(p => Math.Max(p.MaxTemp, p.HistoricalAvgMax)) + 3;
            double minT = _cachedPoints.Min(p => Math.Min(p.MinTemp, p.HistoricalAvgMin)) - 3;
            if (Math.Abs(maxT - minT) < 1) { maxT += 5; minT -= 5; }

            // 1. Grid Lines
            int gridSteps = 4;
            for (int i = 0; i <= gridSteps; i++)
            {
                double gy = padTop + (plotH / gridSteps) * i;
                double val = maxT - (i / (double)gridSteps) * (maxT - minT);

                XamlLine gLine = new XamlLine
                {
                    X1 = padLeft,
                    Y1 = gy,
                    X2 = width - padRight,
                    Y2 = gy,
                    Stroke = GetResourceBrush("DividerStrokeColorDefaultBrush", ColorHelper.FromArgb(40, 128, 128, 128)),
                    StrokeDashArray = new DoubleCollection { 2, 2 }
                };
                ChartCanvas.Children.Add(gLine);

                TextBlock gText = new TextBlock
                {
                    Text = $"{Math.Round(val)}°",
                    FontSize = 10,
                    Foreground = GetResourceBrush("TextFillColorTertiaryBrush", ColorHelper.FromArgb(180, 160, 160, 160))
                };
                Canvas.SetLeft(gText, 4);
                Canvas.SetTop(gText, gy - 7);
                ChartCanvas.Children.Add(gText);
            }

            // 2. Screen Points
            double stepX = plotW / (_cachedPoints.Count - 1);
            List<Point> avgMaxPoints = new();
            List<Point> avgMinPoints = new();

            for (int i = 0; i < _cachedPoints.Count; i++)
            {
                double px = padLeft + i * stepX;
                double pyMax = padTop + (1.0 - (_cachedPoints[i].MaxTemp - minT) / (maxT - minT)) * plotH;
                double pyMin = padTop + (1.0 - (_cachedPoints[i].MinTemp - minT) / (maxT - minT)) * plotH;

                _maxCoords.Add(new Point(px, pyMax));
                _minCoords.Add(new Point(px, pyMin));

                double pyAvgMax = padTop + (1.0 - (_cachedPoints[i].HistoricalAvgMax - minT) / (maxT - minT)) * plotH;
                double pyAvgMin = padTop + (1.0 - (_cachedPoints[i].HistoricalAvgMin - minT) / (maxT - minT)) * plotH;
                avgMaxPoints.Add(new Point(px, pyAvgMax));
                avgMinPoints.Add(new Point(px, pyAvgMin));

                // Bottom Labels
                TextBlock lbl = new TextBlock
                {
                    Text = _cachedPoints[i].Label,
                    FontSize = 11,
                    Foreground = GetResourceBrush("TextFillColorSecondaryBrush", ColorHelper.FromArgb(200, 200, 200, 200))
                };
                Canvas.SetLeft(lbl, px - 10);
                Canvas.SetTop(lbl, height - padBottom + 6);
                ChartCanvas.Children.Add(lbl);
            }

            // 3. Historical Avg Band
            DrawBand(avgMaxPoints, avgMinPoints, ColorHelper.FromArgb(20, 149, 165, 166));

            // 4. Max Temp Curve
            DrawCurveWithFill(_maxCoords, height - padBottom,
                ColorHelper.FromArgb(255, 231, 76, 60),
                ColorHelper.FromArgb(40, 231, 76, 60));

            // 5. Min Temp Curve
            DrawCurveWithFill(_minCoords, height - padBottom,
                ColorHelper.FromArgb(255, 52, 152, 219),
                ColorHelper.FromArgb(40, 52, 152, 219));

            // 6. Dot Nodes
            foreach (var pt in _maxCoords)
            {
                XamlEllipse e = new XamlEllipse { Width = 6, Height = 6, Fill = new SolidColorBrush(ColorHelper.FromArgb(255, 231, 76, 60)) };
                Canvas.SetLeft(e, pt.X - 3); Canvas.SetTop(e, pt.Y - 3);
                ChartCanvas.Children.Add(e);
            }
            foreach (var pt in _minCoords)
            {
                XamlEllipse e = new XamlEllipse { Width = 6, Height = 6, Fill = new SolidColorBrush(ColorHelper.FromArgb(255, 52, 152, 219)) };
                Canvas.SetLeft(e, pt.X - 3); Canvas.SetTop(e, pt.Y - 3);
                ChartCanvas.Children.Add(e);
            }
        }

        private void DrawCurveWithFill(List<Point> points, double bottomY, Windows.UI.Color strokeColor, Windows.UI.Color fillColor)
        {
            if (points.Count < 2) return;

            PathGeometry fillGeom = new PathGeometry();
            PathFigure fillFigure = new PathFigure { StartPoint = new Point(points[0].X, bottomY), IsClosed = true };
            fillFigure.Segments.Add(new LineSegment { Point = points[0] });

            for (int i = 0; i < points.Count - 1; i++)
            {
                Point p0 = points[i];
                Point p1 = points[i + 1];
                Point cp1 = new Point((p0.X + p1.X) / 2, p0.Y);
                Point cp2 = new Point((p0.X + p1.X) / 2, p1.Y);
                fillFigure.Segments.Add(new BezierSegment { Point1 = cp1, Point2 = cp2, Point3 = p1 });
            }
            fillFigure.Segments.Add(new LineSegment { Point = new Point(points[points.Count - 1].X, bottomY) });
            fillGeom.Figures.Add(fillFigure);

            XamlPath fillPath = new XamlPath
            {
                Data = fillGeom,
                Fill = new SolidColorBrush(fillColor)
            };
            ChartCanvas.Children.Add(fillPath);

            PathGeometry strokeGeom = new PathGeometry();
            PathFigure strokeFigure = new PathFigure { StartPoint = points[0], IsClosed = false };
            for (int i = 0; i < points.Count - 1; i++)
            {
                Point p0 = points[i];
                Point p1 = points[i + 1];
                Point cp1 = new Point((p0.X + p1.X) / 2, p0.Y);
                Point cp2 = new Point((p0.X + p1.X) / 2, p1.Y);
                strokeFigure.Segments.Add(new BezierSegment { Point1 = cp1, Point2 = cp2, Point3 = p1 });
            }
            strokeGeom.Figures.Add(strokeFigure);

            XamlPath strokePath = new XamlPath
            {
                Data = strokeGeom,
                Stroke = new SolidColorBrush(strokeColor),
                StrokeThickness = 2.5
            };
            ChartCanvas.Children.Add(strokePath);
        }

        private void DrawBand(List<Point> topPoints, List<Point> btmPoints, Windows.UI.Color color)
        {
            if (topPoints.Count < 2) return;
            PathGeometry bandGeom = new PathGeometry();
            PathFigure bandFigure = new PathFigure { StartPoint = topPoints[0], IsClosed = true };

            for (int i = 1; i < topPoints.Count; i++)
            {
                bandFigure.Segments.Add(new LineSegment { Point = topPoints[i] });
            }
            for (int i = btmPoints.Count - 1; i >= 0; i--)
            {
                bandFigure.Segments.Add(new LineSegment { Point = btmPoints[i] });
            }
            bandGeom.Figures.Add(bandFigure);

            XamlPath bandPath = new XamlPath { Data = bandGeom, Fill = new SolidColorBrush(color) };
            ChartCanvas.Children.Add(bandPath);
        }

        private void OnChartPointerMoved(object sender, PointerRoutedEventArgs e)
        {
            var pos = e.GetCurrentPoint(ChartCanvas).Position;
            if (_maxCoords.Count < 2) return;

            int nearestIdx = 0;
            double minDiff = double.MaxValue;
            for (int i = 0; i < _maxCoords.Count; i++)
            {
                double diff = Math.Abs(_maxCoords[i].X - pos.X);
                if (diff < minDiff)
                {
                    minDiff = diff;
                    nearestIdx = i;
                }
            }

            if (minDiff < 50 && nearestIdx < _cachedPoints.Count)
            {
                var item = _cachedPoints[nearestIdx];
                double x = _maxCoords[nearestIdx].X;

                CursorLine.Visibility = Visibility.Visible;
                CursorLine.X1 = x;
                CursorLine.Y1 = 10;
                CursorLine.X2 = x;
                CursorLine.Y2 = ChartCanvas.ActualHeight - 20;

                CursorTooltip.Visibility = Visibility.Visible;
                TooltipTitle.Text = item.Label;
                TooltipMax.Text = $"Max: {item.MaxTemp:0.0}°C (Avg: {item.HistoricalAvgMax:0.0}°)";
                TooltipMin.Text = $"Min: {item.MinTemp:0.0}°C (Avg: {item.HistoricalAvgMin:0.0}°)";

                double tipX = x > ChartCanvas.ActualWidth - 140 ? x - 130 : x + 10;
                Canvas.SetLeft(CursorTooltip, tipX);
                Canvas.SetTop(CursorTooltip, 20);
            }
        }

        private void OnChartPointerExited(object sender, PointerRoutedEventArgs e)
        {
            CursorLine.Visibility = Visibility.Collapsed;
            CursorTooltip.Visibility = Visibility.Collapsed;
        }

        public void RedrawDonut()
        {
            if (DonutCanvas == null) return;
            DonutCanvas.Children.Clear();

            var segments = new (double Value, Windows.UI.Color Color)[]
            {
                (18, ColorHelper.FromArgb(255, 241, 196, 15)),
                (7, ColorHelper.FromArgb(255, 149, 165, 166)),
                (5, ColorHelper.FromArgb(255, 52, 152, 219))
            };

            double total = segments.Sum(s => s.Value);
            double cx = 60;
            double cy = 60;
            double radius = 48;
            double thickness = 10;

            double startAngle = -90;
            foreach (var seg in segments)
            {
                double sweepAngle = (seg.Value / total) * 360.0;
                if (sweepAngle > 0.5)
                {
                    XamlPath p = new XamlPath
                    {
                        Stroke = new SolidColorBrush(seg.Color),
                        StrokeThickness = thickness,
                        Data = CreateArcGeometry(cx, cy, radius, startAngle, sweepAngle - 2)
                    };
                    DonutCanvas.Children.Add(p);
                }
                startAngle += sweepAngle;
            }
        }

        private static PathGeometry CreateArcGeometry(double cx, double cy, double r, double startAngleDeg, double sweepAngleDeg)
        {
            double endAngleDeg = startAngleDeg + sweepAngleDeg;
            double startRad = startAngleDeg * Math.PI / 180.0;
            double endRad = endAngleDeg * Math.PI / 180.0;

            Point startPoint = new Point(cx + r * Math.Cos(startRad), cy + r * Math.Sin(startRad));
            Point endPoint = new Point(cx + r * Math.Cos(endRad), cy + r * Math.Sin(endRad));

            PathFigure figure = new PathFigure { StartPoint = startPoint, IsClosed = false };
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

        private static List<ClimateTrendPoint> GenerateSampleTrends()
        {
            return new List<ClimateTrendPoint>
            {
                new() { Label = "Jan", MaxTemp = 12, MinTemp = 4, HistoricalAvgMax = 11, HistoricalAvgMin = 3 },
                new() { Label = "Feb", MaxTemp = 14, MinTemp = 5, HistoricalAvgMax = 13, HistoricalAvgMin = 4 },
                new() { Label = "Mar", MaxTemp = 18, MinTemp = 8, HistoricalAvgMax = 16, HistoricalAvgMin = 7 },
                new() { Label = "Apr", MaxTemp = 22, MinTemp = 11, HistoricalAvgMax = 20, HistoricalAvgMin = 10 },
                new() { Label = "May", MaxTemp = 26, MinTemp = 15, HistoricalAvgMax = 24, HistoricalAvgMin = 14 },
                new() { Label = "Jun", MaxTemp = 30, MinTemp = 19, HistoricalAvgMax = 28, HistoricalAvgMin = 18 },
                new() { Label = "Jul", MaxTemp = 33, MinTemp = 22, HistoricalAvgMax = 31, HistoricalAvgMin = 21 },
                new() { Label = "Aug", MaxTemp = 32, MinTemp = 21, HistoricalAvgMax = 30, HistoricalAvgMin = 20 },
                new() { Label = "Sep", MaxTemp = 28, MinTemp = 18, HistoricalAvgMax = 27, HistoricalAvgMin = 17 },
                new() { Label = "Oct", MaxTemp = 23, MinTemp = 13, HistoricalAvgMax = 22, HistoricalAvgMin = 12 },
                new() { Label = "Nov", MaxTemp = 17, MinTemp = 8, HistoricalAvgMax = 16, HistoricalAvgMin = 7 },
                new() { Label = "Dec", MaxTemp = 13, MinTemp = 4, HistoricalAvgMax = 12, HistoricalAvgMin = 3 },
            };
        }

        private static Brush GetResourceBrush(string key, Windows.UI.Color fallback)
        {
            if (Application.Current.Resources.TryGetValue(key, out object res) && res is Brush brush)
            {
                return brush;
            }
            return new SolidColorBrush(fallback);
        }
    }
}
