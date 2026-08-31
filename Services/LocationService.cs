using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Windows.Devices.Geolocation;
using WindowsWeather.Models;

namespace WindowsWeather.Services;

public class LocationService : ILocationService
{
    private readonly HttpClient _httpClient;

    public LocationService(HttpClient? httpClient = null)
    {
        _httpClient = httpClient ?? new HttpClient();
        if (!_httpClient.DefaultRequestHeaders.Contains("User-Agent"))
        {
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "WindowsWeatherApp/1.0 (WinUI 3 Windows 11 Native)");
        }
    }

    public async Task<LocationItem?> GetCurrentLocationAsync(CancellationToken cancellationToken = default)
    {
        // 1. Try Windows Geolocation API
        try
        {
            var accessStatus = await Geolocator.RequestAccessAsync().AsTask(cancellationToken);
            if (accessStatus == GeolocationAccessStatus.Allowed)
            {
                var geolocator = new Geolocator
                {
                    DesiredAccuracy = PositionAccuracy.Default,
                    ReportInterval = 2000
                };

                using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                timeoutCts.CancelAfter(TimeSpan.FromSeconds(5));

                var position = await geolocator.GetGeopositionAsync().AsTask(timeoutCts.Token);
                if (position?.Coordinate?.Point?.Position != null)
                {
                    double lat = position.Coordinate.Point.Position.Latitude;
                    double lon = position.Coordinate.Point.Position.Longitude;

                    var reverseLocation = await ReverseGeocodeAsync(lat, lon, cancellationToken);
                    if (reverseLocation != null)
                    {
                        reverseLocation.IsCurrentLocation = true;
                        return reverseLocation;
                    }

                    return new LocationItem
                    {
                        Name = "Current Location",
                        Latitude = lat,
                        Longitude = lon,
                        IsCurrentLocation = true
                    };
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LocationService] Windows Geolocator failed: {ex.Message}");
        }

        // 2. Fallback to IP-based Geolocation
        try
        {
            var ipLocation = await GetLocationByIpAsync(cancellationToken);
            if (ipLocation != null)
            {
                ipLocation.IsCurrentLocation = true;
                return ipLocation;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LocationService] IP Geolocation failed: {ex.Message}");
        }

        // 3. Ultimate Fallback: Default city (Seattle)
        return new LocationItem
        {
            Name = "Seattle",
            State = "Washington",
            Country = "United States",
            CountryCode = "US",
            Latitude = 47.6062,
            Longitude = -122.3321,
            Timezone = "America/Los_Angeles",
            Elevation = 54,
            IsCurrentLocation = true,
            CurrentTemp = 18,
            WeatherIconGlyph = "\uE9BE",
            ConditionText = "Partly Cloudy"
        };
    }

    public async Task<List<LocationItem>> SearchLocationsAsync(string query, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < 2)
        {
            return new List<LocationItem>();
        }

        try
        {
            string encodedQuery = Uri.EscapeDataString(query.Trim());
            string url = $"https://geocoding-api.open-meteo.com/v1/search?name={encodedQuery}&count=10&language=en&format=json";

            var response = await _httpClient.GetFromJsonAsync<OpenMeteoGeocodingResponse>(url, cancellationToken);
            if (response?.Results != null && response.Results.Count > 0)
            {
                return response.Results.Select(r => new LocationItem
                {
                    Name = r.Name ?? query,
                    State = r.Admin1 ?? string.Empty,
                    Country = r.Country ?? string.Empty,
                    CountryCode = r.CountryCode ?? string.Empty,
                    Latitude = r.Latitude,
                    Longitude = r.Longitude,
                    Elevation = r.Elevation,
                    Timezone = string.IsNullOrWhiteSpace(r.Timezone) ? "auto" : r.Timezone
                }).ToList();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LocationService] SearchLocationsAsync failed: {ex.Message}");
        }

        // Fallback static matches for offline demo / search
        return GetOfflineSearchFallback(query);
    }

    public async Task<LocationItem?> ReverseGeocodeAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        try
        {
            // Nominatim reverse geocoding
            string url = $"https://nominatim.openstreetmap.org/reverse?format=json&lat={latitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}&lon={longitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}&zoom=10&addressdetails=1";
            
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("User-Agent", "WindowsWeatherApp/1.0 (WinUI 3)");

            var httpResponse = await _httpClient.SendAsync(request, cancellationToken);
            if (httpResponse.IsSuccessStatusCode)
            {
                var content = await httpResponse.Content.ReadAsStringAsync(cancellationToken);
                var doc = JsonDocument.Parse(content);
                var root = doc.RootElement;

                string name = "";
                string state = "";
                string country = "";
                string countryCode = "";

                if (root.TryGetProperty("address", out var addr))
                {
                    if (addr.TryGetProperty("city", out var c)) name = c.GetString() ?? "";
                    else if (addr.TryGetProperty("town", out var t)) name = t.GetString() ?? "";
                    else if (addr.TryGetProperty("municipality", out var m)) name = m.GetString() ?? "";
                    else if (addr.TryGetProperty("county", out var cnt)) name = cnt.GetString() ?? "";

                    if (addr.TryGetProperty("state", out var s)) state = s.GetString() ?? "";
                    if (addr.TryGetProperty("country", out var cntry)) country = cntry.GetString() ?? "";
                    if (addr.TryGetProperty("country_code", out var cc)) countryCode = cc.GetString()?.ToUpperInvariant() ?? "";
                }

                if (string.IsNullOrWhiteSpace(name) && root.TryGetProperty("name", out var n))
                {
                    name = n.GetString() ?? "";
                }

                if (!string.IsNullOrWhiteSpace(name))
                {
                    return new LocationItem
                    {
                        Name = name,
                        State = state,
                        Country = country,
                        CountryCode = countryCode,
                        Latitude = latitude,
                        Longitude = longitude
                    };
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LocationService] ReverseGeocodeAsync failed: {ex.Message}");
        }

        return new LocationItem
        {
            Name = "Local Location",
            Latitude = latitude,
            Longitude = longitude
        };
    }

    private async Task<LocationItem?> GetLocationByIpAsync(CancellationToken cancellationToken)
    {
        // 1. Try freeipapi.com (HTTPS)
        try
        {
            string url = "https://freeipapi.com/api/json";
            var doc = await _httpClient.GetFromJsonAsync<JsonElement>(url, cancellationToken);
            if (doc.TryGetProperty("latitude", out var latEl) && doc.TryGetProperty("longitude", out var lonEl))
            {
                double lat = latEl.GetDouble();
                double lon = lonEl.GetDouble();
                string city = doc.TryGetProperty("cityName", out var c) ? c.GetString() ?? "" : "";
                string region = doc.TryGetProperty("regionName", out var r) ? r.GetString() ?? "" : "";
                string country = doc.TryGetProperty("countryName", out var cntry) ? cntry.GetString() ?? "" : "";
                string countryCode = doc.TryGetProperty("countryCode", out var cc) ? cc.GetString() ?? "" : "";

                if (lat != 0 || lon != 0)
                {
                    return new LocationItem
                    {
                        Name = !string.IsNullOrWhiteSpace(city) ? city : "Current Location",
                        State = region,
                        Country = country,
                        CountryCode = countryCode,
                        Latitude = lat,
                        Longitude = lon,
                        IsCurrentLocation = true
                    };
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LocationService] freeipapi failed: {ex.Message}");
        }

        // 2. Try ip-api.com (HTTP)
        try
        {
            string url = "http://ip-api.com/json/?fields=status,message,country,countryCode,regionName,city,lat,lon,timezone";
            var doc = await _httpClient.GetFromJsonAsync<JsonElement>(url, cancellationToken);

            if (doc.TryGetProperty("status", out var status) && status.GetString() == "success")
            {
                string city = doc.GetProperty("city").GetString() ?? "Current Location";
                string region = doc.GetProperty("regionName").GetString() ?? "";
                string country = doc.GetProperty("country").GetString() ?? "";
                string countryCode = doc.GetProperty("countryCode").GetString() ?? "";
                double lat = doc.GetProperty("lat").GetDouble();
                double lon = doc.GetProperty("lon").GetDouble();
                string timezone = doc.GetProperty("timezone").GetString() ?? "auto";

                return new LocationItem
                {
                    Name = city,
                    State = region,
                    Country = country,
                    CountryCode = countryCode,
                    Latitude = lat,
                    Longitude = lon,
                    Timezone = timezone,
                    IsCurrentLocation = true
                };
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LocationService] ip-api failed: {ex.Message}");
        }

        return null;
    }

    private static List<LocationItem> GetOfflineSearchFallback(string query)
    {
        var popularCities = new List<LocationItem>
        {
            new() { Name = "New York", State = "New York", Country = "United States", CountryCode = "US", Latitude = 40.7128, Longitude = -74.0060, Timezone = "America/New_York" },
            new() { Name = "London", State = "England", Country = "United Kingdom", CountryCode = "GB", Latitude = 51.5074, Longitude = -0.1278, Timezone = "Europe/London" },
            new() { Name = "Tokyo", State = "Tokyo", Country = "Japan", CountryCode = "JP", Latitude = 35.6762, Longitude = 139.6503, Timezone = "Asia/Tokyo" },
            new() { Name = "Paris", State = "Île-de-France", Country = "France", CountryCode = "FR", Latitude = 48.8566, Longitude = 2.3522, Timezone = "Europe/Paris" },
            new() { Name = "San Francisco", State = "California", Country = "United States", CountryCode = "US", Latitude = 37.7749, Longitude = -122.4194, Timezone = "America/Los_Angeles" },
            new() { Name = "Seattle", State = "Washington", Country = "United States", CountryCode = "US", Latitude = 47.6062, Longitude = -122.3321, Timezone = "America/Los_Angeles" },
            new() { Name = "Sydney", State = "New South Wales", Country = "Australia", CountryCode = "AU", Latitude = -33.8688, Longitude = 151.2093, Timezone = "Australia/Sydney" },
            new() { Name = "Toronto", State = "Ontario", Country = "Canada", CountryCode = "CA", Latitude = 43.6532, Longitude = -79.3832, Timezone = "America/Toronto" },
            new() { Name = "Berlin", State = "Berlin", Country = "Germany", CountryCode = "DE", Latitude = 52.5200, Longitude = 13.4050, Timezone = "Europe/Berlin" },
            new() { Name = "Singapore", State = "", Country = "Singapore", CountryCode = "SG", Latitude = 1.3521, Longitude = 103.8198, Timezone = "Asia/Singapore" },
            new() { Name = "Dubai", State = "Dubai", Country = "United Arab Emirates", CountryCode = "AE", Latitude = 25.2048, Longitude = 55.2708, Timezone = "Asia/Dubai" },
            new() { Name = "Rome", State = "Lazio", Country = "Italy", CountryCode = "IT", Latitude = 41.9028, Longitude = 12.4964, Timezone = "Europe/Rome" }
        };

        return popularCities
            .Where(c => c.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        c.Country.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        c.State.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    private class OpenMeteoGeocodingResponse
    {
        [JsonPropertyName("results")]
        public List<OpenMeteoGeocodingItem>? Results { get; set; }
    }

    private class OpenMeteoGeocodingItem
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }

        [JsonPropertyName("elevation")]
        public double Elevation { get; set; }

        [JsonPropertyName("country_code")]
        public string? CountryCode { get; set; }

        [JsonPropertyName("country")]
        public string? Country { get; set; }

        [JsonPropertyName("admin1")]
        public string? Admin1 { get; set; }

        [JsonPropertyName("timezone")]
        public string? Timezone { get; set; }
    }
}
