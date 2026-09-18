using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;

namespace WindowsWeather.Controls
{
    public class RainViewerFrame
    {
        public long Time { get; set; }
        public string Path { get; set; } = string.Empty;
    }

    public sealed partial class NativeTileMapControl : UserControl
    {
        private const int TileSize = 256;
        private static readonly HttpClient _httpClient = new HttpClient();

        private bool _isPanning = false;
        private Point _lastPointerPos;
        private DispatcherTimer? _animationTimer;
        private bool _isPlaying = false;

        private string _activeLayer = "Radar"; // Radar, Temp, Wind, Cloud
        private List<RainViewerFrame> _radarFrames = new();
        private string _host = "https://tilecache.rainviewer.com";

        public NativeTileMapControl()
        {
            this.InitializeComponent();

            _animationTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(650) };
            _animationTimer.Tick += (s, e) =>
            {
                if (RadarTimeSlider == null) return;
                if (RadarTimeSlider.Value >= RadarTimeSlider.Maximum)
                {
                    RadarTimeSlider.Value = 0;
                }
                else
                {
                    RadarTimeSlider.Value += 1;
                }
            };

            this.Loaded += async (s, e) =>
            {
                await LoadRainViewerMetadataAsync();
                RequestRenderTiles();
            };
        }

        private async Task LoadRainViewerMetadataAsync()
        {
            try
            {
                string json = await _httpClient.GetStringAsync("https://api.rainviewer.com/public/weather-maps.json");
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                if (root.TryGetProperty("host", out var hostProp))
                {
                    _host = hostProp.GetString() ?? "https://tilecache.rainviewer.com";
                }
                var list = new List<RainViewerFrame>();
                if (root.TryGetProperty("radar", out var radarProp) && radarProp.TryGetProperty("past", out var pastProp))
                {
                    foreach (var item in pastProp.EnumerateArray())
                    {
                        long time = item.GetProperty("time").GetInt64();
                        string path = item.GetProperty("path").GetString() ?? string.Empty;
                        if (!string.IsNullOrEmpty(path))
                        {
                            list.Add(new RainViewerFrame { Time = time, Path = path });
                        }
                    }
                }
                if (root.TryGetProperty("radar", out var rProp) && rProp.TryGetProperty("nowcast", out var nowcastProp))
                {
                    foreach (var item in nowcastProp.EnumerateArray())
                    {
                        long time = item.GetProperty("time").GetInt64();
                        string path = item.GetProperty("path").GetString() ?? string.Empty;
                        if (!string.IsNullOrEmpty(path))
                        {
                            list.Add(new RainViewerFrame { Time = time, Path = path });
                        }
                    }
                }

                if (list.Count > 0)
                {
                    _radarFrames = list;
                    DispatcherQueue.TryEnqueue(() =>
                    {
                        if (RadarTimeSlider != null)
                        {
                            RadarTimeSlider.Minimum = 0;
                            RadarTimeSlider.Maximum = _radarFrames.Count - 1;
                            RadarTimeSlider.Value = _radarFrames.Count - 1;
                        }
                        RequestRenderTiles();
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RainViewer] Metadata load exception: {ex.Message}");
            }
        }

        public static readonly DependencyProperty LatitudeProperty =
            DependencyProperty.Register(nameof(Latitude), typeof(double), typeof(NativeTileMapControl),
                new PropertyMetadata(28.6139, (d, e) => ((NativeTileMapControl)d).RequestRenderTiles())); // Default New Delhi

        public double Latitude
        {
            get => (double)GetValue(LatitudeProperty);
            set => SetValue(LatitudeProperty, value);
        }

        public static readonly DependencyProperty LongitudeProperty =
            DependencyProperty.Register(nameof(Longitude), typeof(double), typeof(NativeTileMapControl),
                new PropertyMetadata(77.2090, (d, e) => ((NativeTileMapControl)d).RequestRenderTiles()));

        public double Longitude
        {
            get => (double)GetValue(LongitudeProperty);
            set => SetValue(LongitudeProperty, value);
        }

        public static readonly DependencyProperty ZoomLevelProperty =
            DependencyProperty.Register(nameof(ZoomLevel), typeof(int), typeof(NativeTileMapControl),
                new PropertyMetadata(8, (d, e) => ((NativeTileMapControl)d).RequestRenderTiles()));

        public int ZoomLevel
        {
            get => (int)GetValue(ZoomLevelProperty);
            set => SetValue(ZoomLevelProperty, Math.Clamp(value, 3, 16));
        }

        private void OnMapCanvasSizeChanged(object sender, SizeChangedEventArgs e)
        {
            RequestRenderTiles();
        }

        private void OnMapPointerPressed(object sender, PointerRoutedEventArgs e)
        {
            _isPanning = true;
            _lastPointerPos = e.GetCurrentPoint(this).Position;
            MapCanvas.CapturePointer(e.Pointer);
        }

        private void OnMapPointerMoved(object sender, PointerRoutedEventArgs e)
        {
            if (!_isPanning) return;
            var currentPos = e.GetCurrentPoint(this).Position;
            double deltaX = currentPos.X - _lastPointerPos.X;
            double deltaY = currentPos.Y - _lastPointerPos.Y;
            _lastPointerPos = currentPos;

            // Pan by shifting lat / lon based on zoom
            double worldSize = TileSize * Math.Pow(2, ZoomLevel);
            double lonDelta = (deltaX / worldSize) * 360.0;
            Longitude -= lonDelta;

            // Mercator latitude delta approximation
            double latDelta = (deltaY / worldSize) * 180.0;
            Latitude = Math.Clamp(Latitude + latDelta, -85.0, 85.0);

            RequestRenderTiles();
        }

        private void OnMapPointerReleased(object sender, PointerRoutedEventArgs e)
        {
            _isPanning = false;
            MapCanvas.ReleasePointerCapture(e.Pointer);
        }

        private void OnMapPointerWheelChanged(object sender, PointerRoutedEventArgs e)
        {
            int delta = e.GetCurrentPoint(this).Properties.MouseWheelDelta;
            if (delta > 0)
            {
                ZoomLevel = Math.Min(ZoomLevel + 1, 16);
            }
            else if (delta < 0)
            {
                ZoomLevel = Math.Max(ZoomLevel - 1, 3);
            }
            e.Handled = true;
        }

        private void OnZoomInClicked(object sender, RoutedEventArgs e) => ZoomLevel = Math.Min(ZoomLevel + 1, 16);
        private void OnZoomOutClicked(object sender, RoutedEventArgs e) => ZoomLevel = Math.Max(ZoomLevel - 1, 3);
        private void OnCenterLocationClicked(object sender, RoutedEventArgs e)
        {
            RequestRenderTiles();
        }

        private void OnLayerRadarClicked(object sender, RoutedEventArgs e) => SetLayer("Radar");
        private void OnLayerTempClicked(object sender, RoutedEventArgs e) => SetLayer("Temp");
        private void OnLayerWindClicked(object sender, RoutedEventArgs e) => SetLayer("Wind");
        private void OnLayerCloudClicked(object sender, RoutedEventArgs e) => SetLayer("Cloud");

        private void SetLayer(string layer)
        {
            _activeLayer = layer;
            ApplyButtonStyle(BtnLayerRadar, layer == "Radar");
            ApplyButtonStyle(BtnLayerTemp, layer == "Temp");
            ApplyButtonStyle(BtnLayerWind, layer == "Wind");
            ApplyButtonStyle(BtnLayerCloud, layer == "Cloud");
            RequestRenderTiles();
        }

        private static void ApplyButtonStyle(Button? btn, bool isAccent)
        {
            if (btn == null) return;
            string key = isAccent ? "AccentButtonStyle" : "DefaultButtonStyle";
            if (Application.Current.Resources.TryGetValue(key, out object res) && res is Style style)
            {
                btn.Style = style;
            }
        }

        private void OnPlayPauseClicked(object sender, RoutedEventArgs e)
        {
            _isPlaying = !_isPlaying;
            if (_isPlaying)
            {
                if (IconPlayPause != null) IconPlayPause.Glyph = "\uE769"; // Pause
                _animationTimer?.Start();
            }
            else
            {
                if (IconPlayPause != null) IconPlayPause.Glyph = "\uE768"; // Play
                _animationTimer?.Stop();
            }
        }

        private void OnRadarSliderValueChanged(object sender, Microsoft.UI.Xaml.Controls.Primitives.RangeBaseValueChangedEventArgs e)
        {
            if (RadarTimeSlider == null || FrameTimeText == null) return;
            int idx = (int)RadarTimeSlider.Value;
            if (_radarFrames != null && idx >= 0 && idx < _radarFrames.Count)
            {
                var frame = _radarFrames[idx];
                var localTime = DateTimeOffset.FromUnixTimeSeconds(frame.Time).ToLocalTime();
                var diff = DateTimeOffset.Now - localTime;
                if (Math.Abs(diff.TotalMinutes) < 6)
                {
                    FrameTimeText.Text = "Live (Now)";
                }
                else if (diff.TotalMinutes > 0)
                {
                    FrameTimeText.Text = $"-{Math.Round(diff.TotalMinutes)}m ({localTime:h:mm tt})";
                }
                else
                {
                    FrameTimeText.Text = $"+{Math.Round(-diff.TotalMinutes)}m ({localTime:h:mm tt})";
                }
            }
            else
            {
                FrameTimeText.Text = "Live (Now)";
            }
            RequestRenderTiles();
        }

        public void RequestRenderTiles()
        {
            if (MapCanvas == null || MapCanvas.ActualWidth <= 0 || MapCanvas.ActualHeight <= 0) return;

            MapCanvas.Children.Clear();

            double centerPixelX = LonToX(Longitude, ZoomLevel);
            double centerPixelY = LatToY(Latitude, ZoomLevel);

            double viewW = MapCanvas.ActualWidth;
            double viewH = MapCanvas.ActualHeight;

            double startScreenX = viewW / 2 - centerPixelX;
            double startScreenY = viewH / 2 - centerPixelY;

            int minTileX = (int)Math.Floor((centerPixelX - viewW / 2) / TileSize);
            int maxTileX = (int)Math.Floor((centerPixelX + viewW / 2) / TileSize);
            int minTileY = (int)Math.Floor((centerPixelY - viewH / 2) / TileSize);
            int maxTileY = (int)Math.Floor((centerPixelY + viewH / 2) / TileSize);

            int maxTilesInZoom = 1 << ZoomLevel;

            for (int tx = minTileX; tx <= maxTileX; tx++)
            {
                for (int ty = minTileY; ty <= maxTileY; ty++)
                {
                    if (ty < 0 || ty >= maxTilesInZoom) continue;
                    int wrappedTx = (tx % maxTilesInZoom + maxTilesInZoom) % maxTilesInZoom;

                    double screenX = tx * TileSize + startScreenX;
                    double screenY = ty * TileSize + startScreenY;

                    // 1. Base Map Tile (OpenStreetMap Standard)
                    string osmUrl = $"https://tile.openstreetmap.org/{ZoomLevel}/{wrappedTx}/{ty}.png";
                    Image baseTile = new Image
                    {
                        Width = TileSize,
                        Height = TileSize,
                        Source = new BitmapImage(new Uri(osmUrl))
                    };
                    Canvas.SetLeft(baseTile, screenX);
                    Canvas.SetTop(baseTile, screenY);
                    MapCanvas.Children.Add(baseTile);

                    // 2. Weather Overlay Layer (RainViewer Live Radar with real verified path IDs)
                    if (_activeLayer == "Radar" && ZoomLevel >= 3 && ZoomLevel <= 12 && _radarFrames.Count > 0)
                    {
                        int idx = Math.Clamp((int)(RadarTimeSlider?.Value ?? (_radarFrames.Count - 1)), 0, _radarFrames.Count - 1);
                        string framePath = _radarFrames[idx].Path;
                        string radarUrl = $"{_host}{framePath}/256/{ZoomLevel}/{wrappedTx}/{ty}/2/1_1.png";
                        Image radarTile = new Image
                        {
                            Width = TileSize,
                            Height = TileSize,
                            Opacity = 0.70,
                            Source = new BitmapImage(new Uri(radarUrl))
                        };
                        Canvas.SetLeft(radarTile, screenX);
                        Canvas.SetTop(radarTile, screenY);
                        MapCanvas.Children.Add(radarTile);
                    }
                }
            }
        }

        private static double LonToX(double lon, int zoom)
        {
            return (lon + 180.0) / 360.0 * (1 << zoom) * TileSize;
        }

        private static double LatToY(double lat, int zoom)
        {
            double latRad = lat * Math.PI / 180.0;
            return (1.0 - Math.Log(Math.Tan(latRad) + 1.0 / Math.Cos(latRad)) / Math.PI) / 2.0 * (1 << zoom) * TileSize;
        }
    }
}
