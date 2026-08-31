using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;

namespace WindowsWeather.Controls
{
    public sealed partial class NativeTileMapControl : UserControl
    {
        private const int TileSize = 256;
        private static readonly HttpClient _httpClient = new HttpClient();

        private bool _isPanning = false;
        private Point _lastPointerPos;
        private DispatcherTimer? _animationTimer;
        private bool _isPlaying = false;

        private string _activeLayer = "Radar"; // Radar, Temp, Wind, Cloud

        public NativeTileMapControl()
        {
            this.InitializeComponent();

            _animationTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(650) };
            _animationTimer.Tick += (s, e) =>
            {
                if (RadarTimeSlider.Value >= RadarTimeSlider.Maximum)
                {
                    RadarTimeSlider.Value = 0;
                }
                else
                {
                    RadarTimeSlider.Value += 1;
                }
            };

            this.Loaded += (s, e) => RequestRenderTiles();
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
            // Reset to target lat/lon
            RequestRenderTiles();
        }

        private void OnLayerRadarClicked(object sender, RoutedEventArgs e) => SetLayer("Radar");
        private void OnLayerTempClicked(object sender, RoutedEventArgs e) => SetLayer("Temp");
        private void OnLayerWindClicked(object sender, RoutedEventArgs e) => SetLayer("Wind");
        private void OnLayerCloudClicked(object sender, RoutedEventArgs e) => SetLayer("Cloud");

        private void SetLayer(string layer)
        {
            _activeLayer = layer;
            BtnLayerRadar.Style = (Style)Application.Current.Resources[layer == "Radar" ? "AccentButtonStyle" : "DefaultButtonStyle"];
            BtnLayerTemp.Style = (Style)Application.Current.Resources[layer == "Temp" ? "AccentButtonStyle" : "DefaultButtonStyle"];
            BtnLayerWind.Style = (Style)Application.Current.Resources[layer == "Wind" ? "AccentButtonStyle" : "DefaultButtonStyle"];
            BtnLayerCloud.Style = (Style)Application.Current.Resources[layer == "Cloud" ? "AccentButtonStyle" : "DefaultButtonStyle"];
            RequestRenderTiles();
        }

        private void OnPlayPauseClicked(object sender, RoutedEventArgs e)
        {
            _isPlaying = !_isPlaying;
            if (_isPlaying)
            {
                IconPlayPause.Glyph = "\uE769"; // Pause
                _animationTimer?.Start();
            }
            else
            {
                IconPlayPause.Glyph = "\uE768"; // Play
                _animationTimer?.Stop();
            }
        }

        private void OnRadarSliderValueChanged(object sender, Microsoft.UI.Xaml.Controls.Primitives.RangeBaseValueChangedEventArgs e)
        {
            int frame = (int)RadarTimeSlider.Value;
            int minsAgo = (12 - frame) * 10;
            if (minsAgo == 0)
            {
                FrameTimeText.Text = "Live (Now)";
            }
            else
            {
                FrameTimeText.Text = $"-{minsAgo} min";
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

                    // 1. Base Map Tile (OpenStreetMap)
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

                    // 2. Weather Overlay Layer (RainViewer radar or OpenWeather style layer)
                    // RainViewer API radar tile sample overlay
                    if (_activeLayer == "Radar")
                    {
                        // RainViewer public radar tile format
                        string radarUrl = $"https://tilecache.rainviewer.com/v2/radar/nowcast_5/256/{ZoomLevel}/{wrappedTx}/{ty}/2/1_1.png";
                        Image radarTile = new Image
                        {
                            Width = TileSize,
                            Height = TileSize,
                            Opacity = 0.75,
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
