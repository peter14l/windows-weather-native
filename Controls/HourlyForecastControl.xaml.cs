using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Windows.UI;
using XamlPath = Microsoft.UI.Xaml.Shapes.Path;
using XamlLine = Microsoft.UI.Xaml.Shapes.Line;
using XamlEllipse = Microsoft.UI.Xaml.Shapes.Ellipse;
using XamlRectangle = Microsoft.UI.Xaml.Shapes.Rectangle;

namespace WindowsWeather.Controls
{
    public sealed partial class HourlyForecastControl : UserControl
    {
        private readonly string[] _categories = new[]
        {
            "Overview", "Precipitation", "Wind", "Air Quality", "Humidity", "Cloud cover", "Pressure", "UV", "Visibility", "Feels like"
        };

        private string _selectedCategory = "Overview";
        private int _selectedDayIndex = 1;

        public HourlyForecastControl()
        {
            this.InitializeComponent();
            this.Loaded += OnControlLoaded;
        }

        public static readonly DependencyProperty HourlyItemsProperty =
            DependencyProperty.Register(nameof(HourlyItems), typeof(IList<HourlyForecastItem>), typeof(HourlyForecastControl),
                new PropertyMetadata(null, (d, e) => ((HourlyForecastControl)d).OnHourlyItemsChanged()));

        public IList<HourlyForecastItem> HourlyItems
        {
            get => (IList<HourlyForecastItem>)GetValue(HourlyItemsProperty);
            set => SetValue(HourlyItemsProperty, value);
        }

        private void OnControlLoaded(object sender, RoutedEventArgs e)
        {
            BuildCategoryPills();
            BuildDailyStrip();
            RenderTimeline();
        }

        private void OnHourlyItemsChanged()
        {
            if (ForecastListView != null)
            {
                ForecastListView.ItemsSource = HourlyItems;
            }
            RenderTimeline();
        }

        private void BuildCategoryPills()
        {
            CategoryPillsPanel.Children.Clear();
            foreach (var cat in _categories)
            {
                var btn = new Button
                {
                    Content = cat,
                    CornerRadius = new CornerRadius(14),
                    Padding = new Thickness(12, 4, 12, 4),
                    Margin = new Thickness(0, 0, 4, 0),
                    Style = GetStyle(cat == _selectedCategory ? "AccentButtonStyle" : "DefaultButtonStyle")
                };

                btn.Click += (s, e) =>
                {
                    _selectedCategory = cat;
                    BuildCategoryPills();
                    RenderTimeline();
                };

                CategoryPillsPanel.Children.Add(btn);
            }
        }

        private void BuildDailyStrip()
        {
            DailyStripPanel.Children.Clear();
            var days = new[]
            {
                "Yesterday", "Today", DateTime.Now.AddDays(1).ToString("ddd, MMM d"),
                DateTime.Now.AddDays(2).ToString("ddd, MMM d"),
                DateTime.Now.AddDays(3).ToString("ddd, MMM d"),
                DateTime.Now.AddDays(4).ToString("ddd, MMM d"),
                DateTime.Now.AddDays(5).ToString("ddd, MMM d")
            };

            for (int i = 0; i < days.Length; i++)
            {
                int index = i;
                var btn = new Button
                {
                    Content = days[i],
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(14, 6, 14, 6),
                    Style = GetStyle(index == _selectedDayIndex ? "AccentButtonStyle" : "DefaultButtonStyle")
                };

                btn.Click += (s, e) =>
                {
                    _selectedDayIndex = index;
                    BuildDailyStrip();
                    RenderTimeline();
                };

                DailyStripPanel.Children.Add(btn);
            }
        }

        private void OnChartToggleClicked(object sender, RoutedEventArgs e)
        {
            BtnChartView.Style = GetStyle("AccentButtonStyle");
            BtnListView.Style = GetStyle("DefaultButtonStyle");
            ChartScrollViewer.Visibility = Visibility.Visible;
            ForecastListView.Visibility = Visibility.Collapsed;
        }

        private void OnListToggleClicked(object sender, RoutedEventArgs e)
        {
            BtnChartView.Style = GetStyle("DefaultButtonStyle");
            BtnListView.Style = GetStyle("AccentButtonStyle");
            ChartScrollViewer.Visibility = Visibility.Collapsed;
            ForecastListView.Visibility = Visibility.Visible;
        }

        public void RenderTimeline()
        {
            if (ForecastCanvas == null) return;
            ForecastCanvas.Children.Clear();

            var items = HourlyItems;
            if (items == null || items.Count == 0)
            {
                items = GenerateSampleHourlyItems();
            }

            double itemWidth = 72.0;
            double totalWidth = Math.Max(items.Count * itemWidth, 1200);
            ForecastCanvas.Width = totalWidth;

            double topTimeY = 16.0;
            double iconY = 46.0;
            double graphTopY = 85.0;
            double graphBottomY = 155.0;
            double bottomLabelY = 185.0;

            double minVal = items.Min(x => GetMetricValue(x, _selectedCategory));
            double maxVal = items.Max(x => GetMetricValue(x, _selectedCategory));
            if (Math.Abs(maxVal - minVal) < 0.1) { maxVal += 5; minVal -= 5; }

            // 1. Precipitation Bars
            if (_selectedCategory == "Overview" || _selectedCategory == "Precipitation")
            {
                for (int i = 0; i < items.Count; i++)
                {
                    double x = i * itemWidth + (itemWidth / 2);
                    double precipProb = items[i].PrecipitationProbability;
                    if (precipProb > 0)
                    {
                        double barHeight = (precipProb / 100.0) * 45.0;
                        XamlRectangle precipBar = new XamlRectangle
                        {
                            Width = 18,
                            Height = barHeight,
                            RadiusX = 3,
                            RadiusY = 3,
                            Fill = new SolidColorBrush(ColorHelper.FromArgb(120, 52, 152, 219))
                        };
                        Canvas.SetLeft(precipBar, x - 9);
                        Canvas.SetTop(precipBar, graphBottomY - barHeight);
                        ForecastCanvas.Children.Add(precipBar);
                    }
                }
            }

            // 2. Compute Points
            List<Point> points = new List<Point>();
            for (int i = 0; i < items.Count; i++)
            {
                double val = GetMetricValue(items[i], _selectedCategory);
                double norm = (val - minVal) / (maxVal - minVal);
                double x = i * itemWidth + (itemWidth / 2);
                double y = graphBottomY - norm * (graphBottomY - graphTopY);
                points.Add(new Point(x, y));
            }

            // Area fill
            if (points.Count > 1)
            {
                PathGeometry areaGeom = new PathGeometry();
                PathFigure areaFigure = new PathFigure
                {
                    StartPoint = new Point(points[0].X, graphBottomY + 10),
                    IsClosed = true
                };

                areaFigure.Segments.Add(new LineSegment { Point = points[0] });
                for (int i = 0; i < points.Count - 1; i++)
                {
                    Point p0 = points[i];
                    Point p1 = points[i + 1];
                    Point cp1 = new Point((p0.X + p1.X) / 2, p0.Y);
                    Point cp2 = new Point((p0.X + p1.X) / 2, p1.Y);
                    areaFigure.Segments.Add(new BezierSegment { Point1 = cp1, Point2 = cp2, Point3 = p1 });
                }
                areaFigure.Segments.Add(new LineSegment { Point = new Point(points[^1].X, graphBottomY + 10) });
                areaGeom.Figures.Add(areaFigure);

                XamlPath areaPath = new XamlPath
                {
                    Data = areaGeom,
                    Fill = new LinearGradientBrush
                    {
                        StartPoint = new Point(0, 0),
                        EndPoint = new Point(0, 1),
                        GradientStops = new GradientStopCollection
                        {
                            new GradientStop { Color = ColorHelper.FromArgb(60, 255, 165, 0), Offset = 0.0 },
                            new GradientStop { Color = ColorHelper.FromArgb(0, 255, 165, 0), Offset = 1.0 }
                        }
                    }
                };
                ForecastCanvas.Children.Add(areaPath);

                // Stroke line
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
                    Stroke = new SolidColorBrush(ColorHelper.FromArgb(255, 255, 165, 0)),
                    StrokeThickness = 2.5
                };
                ForecastCanvas.Children.Add(strokePath);
            }

            // 3. Draw Points, Glyphs & Labels
            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                double cx = points[i].X;
                double cy = points[i].Y;

                TextBlock timeTb = new TextBlock
                {
                    Text = item.TimeText,
                    FontSize = 11,
                    Foreground = GetResourceBrush("TextFillColorSecondaryBrush", ColorHelper.FromArgb(200, 200, 200, 200)),
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                Canvas.SetLeft(timeTb, cx - 20);
                Canvas.SetTop(timeTb, topTimeY);
                ForecastCanvas.Children.Add(timeTb);

                FontIcon icon = new FontIcon
                {
                    Glyph = Converters.WeatherIconConverter.GetGlyph(item.WeatherCode, item.IsDay),
                    FontSize = 18,
                    Foreground = GetResourceBrush("AccentTextFillColorPrimaryBrush", ColorHelper.FromArgb(255, 0, 120, 215))
                };
                Canvas.SetLeft(icon, cx - 9);
                Canvas.SetTop(icon, iconY);
                ForecastCanvas.Children.Add(icon);

                XamlEllipse dot = new XamlEllipse
                {
                    Width = 6,
                    Height = 6,
                    Fill = new SolidColorBrush(ColorHelper.FromArgb(255, 255, 165, 0))
                };
                Canvas.SetLeft(dot, cx - 3);
                Canvas.SetTop(dot, cy - 3);
                ForecastCanvas.Children.Add(dot);

                TextBlock valTb = new TextBlock
                {
                    Text = FormatMetricLabel(item, _selectedCategory),
                    FontSize = 12,
                    FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                Canvas.SetLeft(valTb, cx - 16);
                Canvas.SetTop(valTb, Math.Max(cy - 20, graphTopY - 20));
                ForecastCanvas.Children.Add(valTb);

                if (_selectedCategory == "Wind")
                {
                    FontIcon arrow = new FontIcon
                    {
                        Glyph = "\uE74B",
                        FontSize = 14,
                        Foreground = GetResourceBrush("AccentTextFillColorPrimaryBrush", ColorHelper.FromArgb(255, 0, 120, 215)),
                        RenderTransform = new RotateTransform { Angle = item.WindDirection, CenterX = 7, CenterY = 7 }
                    };
                    Canvas.SetLeft(arrow, cx - 7);
                    Canvas.SetTop(arrow, bottomLabelY);
                    ForecastCanvas.Children.Add(arrow);
                }
                else
                {
                    string bottomText = _selectedCategory == "Precipitation" ? $"{item.PrecipitationProbability:0}%" : $"{item.Humidity}%";
                    TextBlock btmTb = new TextBlock
                    {
                        Text = bottomText,
                        FontSize = 11,
                        Foreground = GetResourceBrush("TextFillColorTertiaryBrush", ColorHelper.FromArgb(160, 160, 160, 160))
                    };
                    Canvas.SetLeft(btmTb, cx - 14);
                    Canvas.SetTop(btmTb, bottomLabelY);
                    ForecastCanvas.Children.Add(btmTb);
                }
            }
        }

        private static double GetMetricValue(HourlyForecastItem item, string category)
        {
            return category switch
            {
                "Precipitation" => item.PrecipitationProbability,
                "Wind" => item.WindSpeed,
                "Air Quality" => item.Aqi,
                "Humidity" => item.Humidity,
                "Cloud cover" => item.CloudCover,
                "Pressure" => item.Pressure,
                "UV" => item.UvIndex,
                "Visibility" => item.VisibilityKm,
                "Feels like" => item.FeelsLike,
                _ => item.Temperature
            };
        }

        private static string FormatMetricLabel(HourlyForecastItem item, string category)
        {
            return category switch
            {
                "Precipitation" => $"{Math.Round(item.PrecipitationProbability)}%",
                "Wind" => $"{Math.Round(item.WindSpeed)}",
                "Air Quality" => $"{item.Aqi}",
                "Humidity" => $"{item.Humidity}%",
                "Cloud cover" => $"{item.CloudCover}%",
                "Pressure" => $"{Math.Round(item.Pressure)}",
                "UV" => $"{item.UvIndex:0.0}",
                "Visibility" => $"{item.VisibilityKm:0}k",
                "Feels like" => $"{Math.Round(item.FeelsLike)}°",
                _ => $"{Math.Round(item.Temperature)}°"
            };
        }

        private static List<HourlyForecastItem> GenerateSampleHourlyItems()
        {
            var list = new List<HourlyForecastItem>();
            var start = DateTime.Now;
            for (int i = 0; i < 24; i++)
            {
                var time = start.AddHours(i);
                double t = 20.0 + Math.Sin(i / 24.0 * 2 * Math.PI) * 6.0;
                list.Add(new HourlyForecastItem
                {
                    Time = time,
                    Temperature = t,
                    FeelsLike = t - 1,
                    WeatherCode = i % 4 == 0 ? 1 : (i % 6 == 0 ? 61 : 2),
                    IsDay = time.Hour >= 6 && time.Hour <= 18,
                    PrecipitationProbability = (i >= 8 && i <= 14) ? 40 + i * 4 : 5,
                    PrecipitationAmount = 0.2,
                    WindSpeed = 12 + (i % 5),
                    WindDirection = (i * 30) % 360,
                    Humidity = 55 + (i % 20),
                    CloudCover = 20 + (i * 3) % 80,
                    Pressure = 1013 + Math.Sin(i) * 3,
                    UvIndex = (time.Hour >= 9 && time.Hour <= 16) ? 5.8 : 0.0,
                    VisibilityKm = 10.0,
                    Aqi = 42
                });
            }
            return list;
        }

        private static Style? GetStyle(string key)
        {
            if (Application.Current.Resources.TryGetValue(key, out object res) && res is Style style)
            {
                return style;
            }
            return null;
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
