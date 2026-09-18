using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using WindowsWeather.Helpers;
using WindowsWeather.Models;

namespace WindowsWeather.Services;

public class OpenMeteoWeatherService : IWeatherService
{
    private readonly HttpClient _httpClient;
    private readonly Dictionary<string, (WeatherData Data, DateTime CachedAt)> _cache = new();
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    public OpenMeteoWeatherService(HttpClient? httpClient = null)
    {
        _httpClient = httpClient ?? new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        if (!_httpClient.DefaultRequestHeaders.Contains("User-Agent"))
        {
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "WindowsWeatherApp/1.0 (WinUI 3 Windows 11 Native)");
        }
    }

    public async Task<WeatherData> GetWeatherDataAsync(LocationItem location, bool forceRefresh = false, CancellationToken cancellationToken = default)
    {
        string cacheKey = $"{Math.Round(location.Latitude, 3)}_{Math.Round(location.Longitude, 3)}";
        if (!forceRefresh && _cache.TryGetValue(cacheKey, out var entry) && (DateTime.UtcNow - entry.CachedAt) < CacheDuration)
        {
            return entry.Data;
        }

        try
        {
            string latStr = location.Latitude.ToString(CultureInfo.InvariantCulture);
            string lonStr = location.Longitude.ToString(CultureInfo.InvariantCulture);

            string forecastUrl = $"https://api.open-meteo.com/v1/forecast?latitude={latStr}&longitude={lonStr}&current=temperature_2m,relative_humidity_2m,apparent_temperature,is_day,precipitation,rain,showers,snowfall,weather_code,cloud_cover,pressure_msl,surface_pressure,wind_speed_10m,wind_direction_10m,wind_gusts_10m&hourly=temperature_2m,relative_humidity_2m,dew_point_2m,apparent_temperature,precipitation_probability,precipitation,rain,showers,snowfall,weather_code,pressure_msl,cloud_cover,visibility,wind_speed_10m,wind_direction_10m,wind_gusts_10m,uv_index,is_day&daily=weather_code,temperature_2m_max,temperature_2m_min,apparent_temperature_max,apparent_temperature_min,sunrise,sunset,daylight_duration,sunshine_duration,uv_index_max,precipitation_sum,rain_sum,showers_sum,snowfall_sum,precipitation_hours,precipitation_probability_max,wind_speed_10m_max,wind_gusts_10m_max,wind_direction_10m_dominant&timezone=auto";

            var forecastTask = _httpClient.GetFromJsonAsync<OpenMeteoForecastResponse>(forecastUrl, cancellationToken);
            var airQualityTask = GetAirQualityAsync(location.Latitude, location.Longitude, cancellationToken);

            await Task.WhenAll(forecastTask, airQualityTask);

            var forecast = await forecastTask;
            var airQuality = await airQualityTask;

            if (forecast != null && forecast.Current != null)
            {
                var weatherData = ParseForecastResponse(forecast, location);
                weatherData.AirQuality = airQuality;
                _cache[cacheKey] = (weatherData, DateTime.UtcNow);
                return weatherData;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[OpenMeteoWeatherService] GetWeatherDataAsync failed: {ex.Message}");
        }

        // Offline fallback guarantee
        var fallback = GenerateOfflineMockData(location);
        _cache[cacheKey] = (fallback, DateTime.UtcNow);
        return fallback;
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
            System.Diagnostics.Debug.WriteLine($"[OpenMeteoWeatherService] SearchLocationsAsync failed: {ex.Message}");
        }

        return GetPredefinedCities()
            .Where(c => c.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        c.Country.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        c.State.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public async Task<AirQualityData> GetAirQualityAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        try
        {
            string latStr = latitude.ToString(CultureInfo.InvariantCulture);
            string lonStr = longitude.ToString(CultureInfo.InvariantCulture);
            string url = $"https://air-quality-api.open-meteo.com/v1/air-quality?latitude={latStr}&longitude={lonStr}&current=us_aqi,european_aqi,pm10,pm2_5,carbon_monoxide,nitrogen_dioxide,sulphur_dioxide,ozone,dust,ammonia&timezone=auto";

            var response = await _httpClient.GetFromJsonAsync<OpenMeteoAirQualityResponse>(url, cancellationToken);
            if (response?.Current != null)
            {
                int usAqi = (int)Math.Round(response.Current.UsAqi ?? 25.0);
                var data = AirQualityData.FromUsAqi(
                    usAqi,
                    response.Current.Pm2_5 ?? 8.5,
                    response.Current.Pm10 ?? 14.2,
                    response.Current.NitrogenDioxide ?? 12.0,
                    response.Current.Ozone ?? 45.0,
                    response.Current.SulphurDioxide ?? 4.0,
                    response.Current.CarbonMonoxide ?? 250.0
                );
                data.AqiEuropean = (int)Math.Round(response.Current.EuropeanAqi ?? 20.0);
                data.Dust = response.Current.Dust ?? 2.0;
                data.Ammonia = response.Current.Ammonia ?? 0.5;
                return data;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[OpenMeteoWeatherService] GetAirQualityAsync failed: {ex.Message}");
        }

        return AirQualityData.FromUsAqi(32, 7.8, 12.5, 10.2, 42.0, 3.5, 210.0);
    }

    public Task<HistoricalTrendData> GetHistoricalTrendsAsync(LocationItem location, int year = 2025, CancellationToken cancellationToken = default)
    {
        return GetHistoricalTrendsAsync(location.Latitude, location.Longitude, cancellationToken);
    }

    public async Task<HistoricalTrendData> GetHistoricalTrendsAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        try
        {
            string latStr = latitude.ToString(CultureInfo.InvariantCulture);
            string lonStr = longitude.ToString(CultureInfo.InvariantCulture);
            var endDate = DateTime.UtcNow.AddDays(-5);
            var startDate = endDate.AddDays(-365);

            string url = $"https://archive-api.open-meteo.com/v1/archive?latitude={latStr}&longitude={lonStr}&start_date={startDate:yyyy-MM-dd}&end_date={endDate:yyyy-MM-dd}&daily=weather_code,temperature_2m_max,temperature_2m_min,temperature_2m_mean,precipitation_sum&timezone=auto";

            var response = await _httpClient.GetFromJsonAsync<OpenMeteoArchiveResponse>(url, cancellationToken);
            if (response?.Daily != null && response.Daily.Time != null && response.Daily.Time.Count > 0)
            {
                return ParseHistoricalTrends(response);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[OpenMeteoWeatherService] GetHistoricalTrendsAsync failed: {ex.Message}");
        }

        return GenerateMockHistoricalTrends();
    }

    public async Task<List<HourlyWeatherItem>> GetHourlyForecastAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        var weather = await GetWeatherDataAsync(new LocationItem { Latitude = latitude, Longitude = longitude }, false, cancellationToken);
        return weather.HourlyForecast;
    }

    public async Task<List<DailyWeatherItem>> GetDailyForecastAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        var weather = await GetWeatherDataAsync(new LocationItem { Latitude = latitude, Longitude = longitude }, false, cancellationToken);
        return weather.DailyForecast;
    }

    private WeatherData ParseForecastResponse(OpenMeteoForecastResponse response, LocationItem location)
    {
        var cur = response.Current!;
        var weatherData = new WeatherData
        {
            Location = location,
            LastUpdated = DateTime.Now,
            CurrentTemp = cur.Temperature2m ?? 20,
            CurrentFeelsLike = cur.ApparentTemperature ?? cur.Temperature2m ?? 20,
            CurrentHumidity = cur.RelativeHumidity2m ?? 50,
            CurrentWindSpeed = cur.WindSpeed10m ?? 10,
            CurrentWindDirection = (int)(cur.WindDirection10m ?? 0),
            CurrentWindDirectionCompass = WeatherCodeHelper.DegreesToCompass((int)(cur.WindDirection10m ?? 0)),
            CurrentWindGusts = cur.WindGusts10m ?? cur.WindSpeed10m ?? 12,
            CurrentPressure = cur.PressureMsl ?? cur.SurfacePressure ?? 1013.25,
            CurrentCloudCover = (int)(cur.CloudCover ?? 20),
            CurrentWeatherCode = (int)(cur.WeatherCode ?? 0),
            IsDay = (cur.IsDay ?? 1) == 1,
            IsOfflineFallback = false,
            DataSource = "Open-Meteo API"
        };

        weatherData.CurrentWeatherDescription = WeatherCodeHelper.GetWeatherDescription(weatherData.CurrentWeatherCode);
        weatherData.CurrentWeatherIconGlyph = WeatherCodeHelper.GetFluentIconGlyph(weatherData.CurrentWeatherCode, weatherData.IsDay);

        location.CurrentTemp = weatherData.CurrentTemp;
        location.WeatherIconGlyph = weatherData.CurrentWeatherIconGlyph;
        location.ConditionText = weatherData.CurrentWeatherDescription;

        // Parse Hourly Items (next 48 hours)
        if (response.Hourly?.Time != null)
        {
            var now = DateTime.Now;
            for (int i = 0; i < response.Hourly.Time.Count; i++)
            {
                if (!DateTime.TryParse(response.Hourly.Time[i], CultureInfo.InvariantCulture, DateTimeStyles.None, out var time))
                {
                    continue;
                }

                if (time < now.AddHours(-1) || time > now.AddHours(48))
                {
                    continue;
                }

                int code = (int)(response.Hourly.WeatherCode?.ElementAtOrDefault(i) ?? 0);
                bool isDay = (response.Hourly.IsDay?.ElementAtOrDefault(i) ?? 1) == 1;
                double temp = response.Hourly.Temperature2m?.ElementAtOrDefault(i) ?? 20;
                double feelsLike = response.Hourly.ApparentTemperature?.ElementAtOrDefault(i) ?? temp;
                int precipProb = (int)(response.Hourly.PrecipitationProbability?.ElementAtOrDefault(i) ?? 0);
                double rain = response.Hourly.Rain?.ElementAtOrDefault(i) ?? 0;
                double snow = response.Hourly.Snowfall?.ElementAtOrDefault(i) ?? 0;
                double windSpeed = response.Hourly.WindSpeed10m?.ElementAtOrDefault(i) ?? 10;
                double windGusts = response.Hourly.WindGusts10m?.ElementAtOrDefault(i) ?? windSpeed;
                int windDir = (int)(response.Hourly.WindDirection10m?.ElementAtOrDefault(i) ?? 0);
                int humidity = (int)(response.Hourly.RelativeHumidity2m?.ElementAtOrDefault(i) ?? 50);
                int clouds = (int)(response.Hourly.CloudCover?.ElementAtOrDefault(i) ?? 0);
                double pressure = response.Hourly.PressureMsl?.ElementAtOrDefault(i) ?? 1013.25;
                double uv = response.Hourly.UvIndex?.ElementAtOrDefault(i) ?? 0;
                double vis = (response.Hourly.Visibility?.ElementAtOrDefault(i) ?? 10000) / 1000.0;
                double dew = response.Hourly.DewPoint2m?.ElementAtOrDefault(i) ?? 10;

                weatherData.HourlyForecast.Add(new HourlyWeatherItem
                {
                    Time = time,
                    Temp = temp,
                    FeelsLike = feelsLike,
                    PrecipitationProbability = precipProb,
                    Rain = rain,
                    Snow = snow,
                    WindSpeed = windSpeed,
                    WindGusts = windGusts,
                    WindDirection = windDir,
                    WindDirectionCompass = WeatherCodeHelper.DegreesToCompass(windDir),
                    Humidity = humidity,
                    CloudCover = clouds,
                    Pressure = pressure,
                    UvIndex = uv,
                    Visibility = vis,
                    DewPoint = dew,
                    WeatherCode = code,
                    WeatherDescription = WeatherCodeHelper.GetWeatherDescription(code),
                    WeatherIconGlyph = WeatherCodeHelper.GetFluentIconGlyph(code, isDay),
                    IsDay = isDay
                });
            }
        }

        if (weatherData.HourlyForecast.Count > 0)
        {
            var currentHour = weatherData.HourlyForecast.First();
            weatherData.CurrentUvIndex = currentHour.UvIndex;
            weatherData.CurrentVisibility = currentHour.Visibility;
            weatherData.CurrentDewPoint = currentHour.DewPoint;
        }

        // Parse Daily Items (7 to 10 days)
        if (response.Daily?.Time != null)
        {
            for (int i = 0; i < response.Daily.Time.Count; i++)
            {
                if (!DateTime.TryParse(response.Daily.Time[i], CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                {
                    continue;
                }

                int code = (int)(response.Daily.WeatherCode?.ElementAtOrDefault(i) ?? 0);
                double maxTemp = response.Daily.Temperature2mMax?.ElementAtOrDefault(i) ?? 22;
                double minTemp = response.Daily.Temperature2mMin?.ElementAtOrDefault(i) ?? 14;
                double precipSum = response.Daily.PrecipitationSum?.ElementAtOrDefault(i) ?? 0;
                int rainProb = (int)(response.Daily.PrecipitationProbabilityMax?.ElementAtOrDefault(i) ?? 0);
                double windMax = response.Daily.WindSpeed10mMax?.ElementAtOrDefault(i) ?? 15;
                int windDir = (int)(response.Daily.WindDirection10mDominant?.ElementAtOrDefault(i) ?? 0);
                double uvMax = response.Daily.UvIndexMax?.ElementAtOrDefault(i) ?? 5.0;

                DateTime sunrise = date.Date.AddHours(6);
                if (response.Daily.Sunrise?.ElementAtOrDefault(i) != null &&
                    DateTime.TryParse(response.Daily.Sunrise[i], CultureInfo.InvariantCulture, DateTimeStyles.None, out var sr))
                {
                    sunrise = sr;
                }

                DateTime sunset = date.Date.AddHours(18);
                if (response.Daily.Sunset?.ElementAtOrDefault(i) != null &&
                    DateTime.TryParse(response.Daily.Sunset[i], CultureInfo.InvariantCulture, DateTimeStyles.None, out var ss))
                {
                    sunset = ss;
                }

                string dayName = date.Date == DateTime.Today ? "Today" :
                                 date.Date == DateTime.Today.AddDays(1) ? "Tomorrow" :
                                 date.ToString("ddd", CultureInfo.InvariantCulture);

                weatherData.DailyForecast.Add(new DailyWeatherItem
                {
                    Date = date,
                    DayOfWeek = dayName,
                    MaxTemp = maxTemp,
                    MinTemp = minTemp,
                    WeatherCode = code,
                    WeatherDescription = WeatherCodeHelper.GetWeatherDescription(code),
                    WeatherIconGlyph = WeatherCodeHelper.GetFluentIconGlyph(code, true),
                    PrecipitationSum = precipSum,
                    RainProbabilityMax = rainProb,
                    WindSpeedMax = windMax,
                    WindDirectionDominant = windDir,
                    UvIndexMax = uvMax,
                    Sunrise = sunrise,
                    Sunset = sunset
                });
            }
        }

        weatherData.SunMoon = CalculateSunMoon(weatherData.DailyForecast.FirstOrDefault()?.Sunrise ?? DateTime.Today.AddHours(6).AddMinutes(30),
                                              weatherData.DailyForecast.FirstOrDefault()?.Sunset ?? DateTime.Today.AddHours(19).AddMinutes(45));

        weatherData.Alerts = DetectWeatherAlerts(weatherData);

        return weatherData;
    }

    private static SunMoonData CalculateSunMoon(DateTime sunrise, DateTime sunset)
    {
        var now = DateTime.Now;
        var daylightDuration = sunset > sunrise ? (sunset - sunrise) : TimeSpan.FromHours(12);
        
        double sunAltitude = 0;
        bool isSunUp = now >= sunrise && now <= sunset;

        if (isSunUp && daylightDuration.TotalMinutes > 0)
        {
            double elapsed = (now - sunrise).TotalMinutes;
            sunAltitude = Math.Clamp((elapsed / daylightDuration.TotalMinutes) * 100.0, 0, 100);
        }
        else if (now > sunset)
        {
            sunAltitude = 100;
        }

        var referenceNewMoon = new DateTime(2000, 1, 6, 18, 14, 0, DateTimeKind.Utc);
        double daysSinceReference = (DateTime.UtcNow - referenceNewMoon).TotalDays;
        double lunarCycle = 29.53058867;
        double phaseNumber = (daysSinceReference % lunarCycle) / lunarCycle;
        if (phaseNumber < 0) phaseNumber += 1.0;

        string phaseName = SunMoonData.GetMoonPhaseName(phaseNumber);
        string glyph = SunMoonData.GetMoonGlyph(phaseName);

        double daysToFull = ((0.5 - phaseNumber + 1.0) % 1.0) * lunarCycle;
        double daysToNew = ((1.0 - phaseNumber) % 1.0) * lunarCycle;

        double moonriseHour = (6.0 + phaseNumber * 24.0) % 24.0;
        DateTime moonrise = DateTime.Today.AddHours(moonriseHour);
        DateTime moonset = moonrise.AddHours(12.4);

        return new SunMoonData
        {
            Sunrise = sunrise,
            Sunset = sunset,
            DaylightDuration = daylightDuration,
            SunAltitudePercent = sunAltitude,
            IsSunUp = isSunUp,
            Moonrise = moonrise,
            Moonset = moonset,
            MoonPhasePercent = phaseNumber,
            MoonPhaseName = phaseName,
            MoonIconGlyph = glyph,
            NextFullMoonDate = DateTime.Today.AddDays(daysToFull),
            NextNewMoonDate = DateTime.Today.AddDays(daysToNew)
        };
    }

    private static List<WeatherAlertItem> DetectWeatherAlerts(WeatherData data)
    {
        var alerts = new List<WeatherAlertItem>();

        if (data.CurrentTemp >= 38)
        {
            alerts.Add(new WeatherAlertItem
            {
                Headline = "Extreme Heat Advisory",
                Event = "Excessive Heat",
                Description = $"Dangerously high temperatures of {Math.Round(data.CurrentTemp)}°C with feels-like up to {Math.Round(data.CurrentFeelsLike)}°C. Stay hydrated and avoid outdoor exertion.",
                Severity = AlertSeverity.Severe,
                Effective = DateTime.UtcNow,
                Expires = DateTime.UtcNow.AddHours(8)
            });
        }
        else if (data.CurrentTemp <= -15)
        {
            alerts.Add(new WeatherAlertItem
            {
                Headline = "Extreme Cold Warning",
                Event = "Freezing Frost",
                Description = $"Freezing temperatures of {Math.Round(data.CurrentTemp)}°C with wind chills. Risk of frostbite and hypothermia.",
                Severity = AlertSeverity.Severe,
                Effective = DateTime.UtcNow,
                Expires = DateTime.UtcNow.AddHours(12)
            });
        }

        if (data.CurrentWindSpeed >= 60 || data.CurrentWindGusts >= 75)
        {
            alerts.Add(new WeatherAlertItem
            {
                Headline = "High Wind Warning",
                Event = "Gale Force Winds",
                Description = $"Sustained winds of {Math.Round(data.CurrentWindSpeed)} km/h with gusts exceeding {Math.Round(data.CurrentWindGusts)} km/h. Secure loose outdoor items.",
                Severity = AlertSeverity.Moderate,
                Effective = DateTime.UtcNow,
                Expires = DateTime.UtcNow.AddHours(6)
            });
        }

        if (data.CurrentWeatherCode is 95 or 96 or 99)
        {
            alerts.Add(new WeatherAlertItem
            {
                Headline = "Severe Thunderstorm Warning",
                Event = "Thunderstorm with Hail",
                Description = "Active thunderstorm activity detected in the area. Expect heavy downpours, frequent lightning, and gusty winds.",
                Severity = AlertSeverity.Extreme,
                Effective = DateTime.UtcNow,
                Expires = DateTime.UtcNow.AddHours(4)
            });
        }

        if (data.AirQuality.AqiUS > 150)
        {
            alerts.Add(new WeatherAlertItem
            {
                Headline = "Air Quality Action Alert",
                Event = "High Pollution / Smoke",
                Description = $"US AQI has reached {data.AirQuality.AqiUS} ({data.AirQuality.CategoryDescription}). Sensitive groups and general public should limit prolonged outdoor exertion.",
                Severity = data.AirQuality.AqiUS > 200 ? AlertSeverity.Severe : AlertSeverity.Moderate,
                Effective = DateTime.UtcNow,
                Expires = DateTime.UtcNow.AddHours(24)
            });
        }

        return alerts;
    }

    private static HistoricalTrendData ParseHistoricalTrends(OpenMeteoArchiveResponse response)
    {
        var result = new HistoricalTrendData
        {
            Year = DateTime.Today.Year - 1
        };

        var daily = response.Daily!;
        var monthlyGroups = new Dictionary<int, List<DailyHistoricalRecord>>();

        for (int i = 0; i < daily.Time!.Count; i++)
        {
            if (!DateTime.TryParse(daily.Time[i], CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                continue;
            }

            double maxT = daily.Temperature2mMax?.ElementAtOrDefault(i) ?? 15;
            double minT = daily.Temperature2mMin?.ElementAtOrDefault(i) ?? 7;
            double meanT = daily.Temperature2mMean?.ElementAtOrDefault(i) ?? ((maxT + minT) / 2.0);
            double precip = daily.PrecipitationSum?.ElementAtOrDefault(i) ?? 0;
            int code = (int)(daily.WeatherCode?.ElementAtOrDefault(i) ?? 0);

            var record = new DailyHistoricalRecord
            {
                Date = date,
                MaxTemp = maxT,
                MinTemp = minT,
                MeanTemp = meanT,
                Precipitation = precip,
                WeatherCode = code
            };

            result.DailyRecords.Add(record);

            int month = date.Month;
            if (!monthlyGroups.ContainsKey(month))
            {
                monthlyGroups[month] = new List<DailyHistoricalRecord>();
            }
            monthlyGroups[month].Add(record);
        }

        foreach (var kvp in monthlyGroups.OrderBy(k => k.Key))
        {
            int month = kvp.Key;
            var list = kvp.Value;

            int sunny = list.Count(d => d.WeatherCode is 0 or 1);
            int rainy = list.Count(d => d.WeatherCode is >= 50 and <= 67 or >= 80 and <= 82);
            int snowy = list.Count(d => d.WeatherCode is >= 70 and <= 77 or >= 85 and <= 86);

            string monthName = CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(month);

            result.MonthlyRecords.Add(new MonthlyHistoricalRecord
            {
                MonthNumber = month,
                MonthName = monthName,
                AvgTemp = list.Average(d => d.MeanTemp),
                MaxTemp = list.Max(d => d.MaxTemp),
                MinTemp = list.Min(d => d.MinTemp),
                PrecipitationTotal = list.Sum(d => d.Precipitation),
                SunnyDays = sunny,
                RainDays = rainy,
                SnowDays = snowy
            });
        }

        if (result.DailyRecords.Count > 0)
        {
            result.AnnualAvgTemp = result.DailyRecords.Average(d => d.MeanTemp);
            result.AnnualMaxTemp = result.DailyRecords.Max(d => d.MaxTemp);
            result.AnnualMinTemp = result.DailyRecords.Min(d => d.MinTemp);
            result.AnnualPrecipitationSum = result.DailyRecords.Sum(d => d.Precipitation);
            result.SunnyDaysCount = result.MonthlyRecords.Sum(m => m.SunnyDays);
            result.RainDaysCount = result.MonthlyRecords.Sum(m => m.RainDays);
            result.SnowDaysCount = result.MonthlyRecords.Sum(m => m.SnowDays);
            result.CloudyDaysCount = result.DailyRecords.Count - result.SunnyDaysCount - result.RainDaysCount - result.SnowDaysCount;
            if (result.CloudyDaysCount < 0) result.CloudyDaysCount = 0;
        }

        return result;
    }

    public WeatherData GenerateOfflineMockData(LocationItem location)
    {
        var now = DateTime.Now;
        var weather = new WeatherData
        {
            Location = location,
            LastUpdated = now,
            CurrentTemp = location.CurrentTemp ?? 19.5,
            CurrentFeelsLike = 18.8,
            CurrentHumidity = 62,
            CurrentWindSpeed = 14.5,
            CurrentWindDirection = 225,
            CurrentWindDirectionCompass = "SW",
            CurrentWindGusts = 22.0,
            CurrentPressure = 1014.8,
            CurrentUvIndex = 4.2,
            CurrentVisibility = 12.0,
            CurrentDewPoint = 11.2,
            CurrentCloudCover = 35,
            CurrentWeatherCode = 2,
            CurrentWeatherDescription = "Partly Cloudy",
            CurrentWeatherIconGlyph = "\uE9BE",
            IsDay = now.Hour is >= 6 and < 20,
            IsOfflineFallback = true,
            DataSource = "Offline Fallback Simulation",
            AirQuality = AirQualityData.FromUsAqi(28, 6.8, 11.4, 8.5, 38.0, 2.8, 180.0),
            SunMoon = CalculateSunMoon(now.Date.AddHours(6).AddMinutes(24), now.Date.AddHours(19).AddMinutes(52)),
            HistoricalTrends = GenerateMockHistoricalTrends()
        };

        for (int i = 0; i < 48; i++)
        {
            var itemTime = now.AddHours(i);
            bool isDay = itemTime.Hour is >= 6 and < 20;
            double hourTemp = weather.CurrentTemp + (Math.Sin((itemTime.Hour - 8) * Math.PI / 12) * 5.0);
            int code = i % 7 == 0 ? 61 : (i % 4 == 0 ? 2 : 1);

            weather.HourlyForecast.Add(new HourlyWeatherItem
            {
                Time = itemTime,
                Temp = hourTemp,
                FeelsLike = hourTemp - 0.8,
                PrecipitationProbability = (i * 7) % 40,
                Rain = i == 6 ? 1.2 : 0,
                Snow = 0,
                WindSpeed = 10 + (i % 6),
                WindGusts = 15 + (i % 8),
                WindDirection = 210 + (i * 5),
                WindDirectionCompass = WeatherCodeHelper.DegreesToCompass(210 + (i * 5)),
                Humidity = 55 + (i % 25),
                CloudCover = 20 + (i * 3) % 60,
                Pressure = 1015 - (i * 0.2),
                UvIndex = isDay ? Math.Max(0, 6.5 * Math.Sin((itemTime.Hour - 6) * Math.PI / 14)) : 0,
                Visibility = 12.0,
                DewPoint = hourTemp - 7,
                WeatherCode = code,
                WeatherDescription = WeatherCodeHelper.GetWeatherDescription(code),
                WeatherIconGlyph = WeatherCodeHelper.GetFluentIconGlyph(code, isDay),
                IsDay = isDay
            });
        }

        string[] days = { "Today", "Tomorrow", "Wed", "Thu", "Fri", "Sat", "Sun", "Mon", "Tue", "Wed" };
        int[] codes = { 2, 1, 0, 61, 80, 2, 1, 0, 2, 3 };
        double[] highs = { 22, 24, 25, 18, 19, 21, 23, 26, 23, 20 };
        double[] lows = { 13, 14, 15, 12, 11, 13, 14, 16, 14, 12 };
        int[] rainProbs = { 15, 10, 5, 80, 65, 20, 10, 5, 25, 40 };
        double[] precips = { 0, 0, 0, 6.5, 3.2, 0, 0, 0, 0.4, 1.8 };

        for (int i = 0; i < 10; i++)
        {
            var dayDate = now.Date.AddDays(i);
            int code = codes[i % codes.Length];
            weather.DailyForecast.Add(new DailyWeatherItem
            {
                Date = dayDate,
                DayOfWeek = i < days.Length ? days[i] : dayDate.ToString("ddd"),
                MaxTemp = highs[i % highs.Length],
                MinTemp = lows[i % lows.Length],
                WeatherCode = code,
                WeatherDescription = WeatherCodeHelper.GetWeatherDescription(code),
                WeatherIconGlyph = WeatherCodeHelper.GetFluentIconGlyph(code, true),
                PrecipitationSum = precips[i % precips.Length],
                RainProbabilityMax = rainProbs[i % rainProbs.Length],
                WindSpeedMax = 16.0 + (i % 8),
                WindDirectionDominant = 220,
                UvIndexMax = 5.5,
                Sunrise = dayDate.AddHours(6).AddMinutes(20 + i),
                Sunset = dayDate.AddHours(19).AddMinutes(55 - i)
            });
        }

        return weather;
    }

    private static HistoricalTrendData GenerateMockHistoricalTrends()
    {
        var trends = new HistoricalTrendData
        {
            Year = DateTime.Today.Year - 1,
            AnnualAvgTemp = 15.8,
            AnnualMaxTemp = 34.2,
            AnnualMinTemp = -2.4,
            AnnualPrecipitationSum = 785.4,
            SunnyDaysCount = 178,
            CloudyDaysCount = 102,
            RainDaysCount = 78,
            SnowDaysCount = 7
        };

        string[] months = { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };
        double[] avgTemps = { 5.2, 6.8, 10.4, 14.1, 18.5, 22.8, 26.2, 25.6, 21.0, 15.2, 9.8, 6.0 };
        double[] maxTemps = { 12.0, 14.5, 19.2, 24.0, 29.5, 33.0, 35.5, 34.8, 29.0, 23.5, 16.0, 12.5 };
        double[] minTemps = { -2.0, -1.0, 2.5, 6.0, 10.5, 14.8, 18.2, 17.5, 13.0, 8.0, 3.5, -1.0 };
        double[] precips = { 85.0, 68.2, 62.4, 52.0, 48.5, 35.2, 22.0, 26.8, 55.4, 76.2, 95.0, 92.5 };
        int[] sunny = { 8, 10, 14, 16, 20, 23, 26, 25, 20, 15, 9, 8 };
        int[] rainy = { 12, 10, 9, 8, 7, 5, 3, 4, 7, 10, 13, 14 };
        int[] snowy = { 3, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2 };

        for (int i = 0; i < 12; i++)
        {
            trends.MonthlyRecords.Add(new MonthlyHistoricalRecord
            {
                MonthNumber = i + 1,
                MonthName = months[i],
                AvgTemp = avgTemps[i],
                MaxTemp = maxTemps[i],
                MinTemp = minTemps[i],
                PrecipitationTotal = precips[i],
                SunnyDays = sunny[i],
                RainDays = rainy[i],
                SnowDays = snowy[i]
            });
        }

        return trends;
    }

    public static List<LocationItem> GetPredefinedCities()
    {
        return new List<LocationItem>
        {
            new() { Name = "Seattle", State = "Washington", Country = "United States", CountryCode = "US", Latitude = 47.6062, Longitude = -122.3321, Timezone = "America/Los_Angeles", Elevation = 54, CurrentTemp = 18, ConditionText = "Partly Cloudy", WeatherIconGlyph = "\uE9BE" },
            new() { Name = "San Francisco", State = "California", Country = "United States", CountryCode = "US", Latitude = 37.7749, Longitude = -122.4194, Timezone = "America/Los_Angeles", CurrentTemp = 19, ConditionText = "Partly Cloudy", WeatherIconGlyph = "\uE9BE" },
            new() { Name = "New York", State = "New York", Country = "United States", CountryCode = "US", Latitude = 40.7128, Longitude = -74.0060, Timezone = "America/New_York", Elevation = 10, CurrentTemp = 23, ConditionText = "Sunny", WeatherIconGlyph = "\uE706" },
            new() { Name = "London", State = "England", Country = "United Kingdom", CountryCode = "GB", Latitude = 51.5074, Longitude = -0.1278, Timezone = "Europe/London", Elevation = 25, CurrentTemp = 17, ConditionText = "Rain Showers", WeatherIconGlyph = "\uE774" },
            new() { Name = "Tokyo", State = "Tokyo", Country = "Japan", CountryCode = "JP", Latitude = 35.6762, Longitude = 139.6503, Timezone = "Asia/Tokyo", Elevation = 40, CurrentTemp = 27, ConditionText = "Clear", WeatherIconGlyph = "\uE706" },
            new() { Name = "Paris", State = "Île-de-France", Country = "France", CountryCode = "FR", Latitude = 48.8566, Longitude = 2.3522, Timezone = "Europe/Paris", Elevation = 35, CurrentTemp = 21, ConditionText = "Partly Cloudy", WeatherIconGlyph = "\uE9BE" },
            new() { Name = "Sydney", State = "New South Wales", Country = "Australia", CountryCode = "AU", Latitude = -33.8688, Longitude = 151.2093, Timezone = "Australia/Sydney", Elevation = 19, CurrentTemp = 18, ConditionText = "Sunny", WeatherIconGlyph = "\uE706" }
        };
    }

    #region Open-Meteo DTO Models
    private class OpenMeteoForecastResponse
    {
        [JsonPropertyName("current")]
        public OpenMeteoCurrentForecast? Current { get; set; }

        [JsonPropertyName("hourly")]
        public OpenMeteoHourlyForecast? Hourly { get; set; }

        [JsonPropertyName("daily")]
        public OpenMeteoDailyForecast? Daily { get; set; }
    }

    private class OpenMeteoCurrentForecast
    {
        [JsonPropertyName("temperature_2m")]
        public double? Temperature2m { get; set; }

        [JsonPropertyName("relative_humidity_2m")]
        public double? RelativeHumidity2m { get; set; }

        [JsonPropertyName("apparent_temperature")]
        public double? ApparentTemperature { get; set; }

        [JsonPropertyName("is_day")]
        public int? IsDay { get; set; }

        [JsonPropertyName("precipitation")]
        public double? Precipitation { get; set; }

        [JsonPropertyName("weather_code")]
        public int? WeatherCode { get; set; }

        [JsonPropertyName("cloud_cover")]
        public double? CloudCover { get; set; }

        [JsonPropertyName("pressure_msl")]
        public double? PressureMsl { get; set; }

        [JsonPropertyName("surface_pressure")]
        public double? SurfacePressure { get; set; }

        [JsonPropertyName("wind_speed_10m")]
        public double? WindSpeed10m { get; set; }

        [JsonPropertyName("wind_direction_10m")]
        public double? WindDirection10m { get; set; }

        [JsonPropertyName("wind_gusts_10m")]
        public double? WindGusts10m { get; set; }
    }

    private class OpenMeteoHourlyForecast
    {
        [JsonPropertyName("time")]
        public List<string>? Time { get; set; }

        [JsonPropertyName("temperature_2m")]
        public List<double>? Temperature2m { get; set; }

        [JsonPropertyName("relative_humidity_2m")]
        public List<double>? RelativeHumidity2m { get; set; }

        [JsonPropertyName("dew_point_2m")]
        public List<double>? DewPoint2m { get; set; }

        [JsonPropertyName("apparent_temperature")]
        public List<double>? ApparentTemperature { get; set; }

        [JsonPropertyName("precipitation_probability")]
        public List<double>? PrecipitationProbability { get; set; }

        [JsonPropertyName("precipitation")]
        public List<double>? Precipitation { get; set; }

        [JsonPropertyName("rain")]
        public List<double>? Rain { get; set; }

        [JsonPropertyName("snowfall")]
        public List<double>? Snowfall { get; set; }

        [JsonPropertyName("weather_code")]
        public List<int>? WeatherCode { get; set; }

        [JsonPropertyName("pressure_msl")]
        public List<double>? PressureMsl { get; set; }

        [JsonPropertyName("cloud_cover")]
        public List<double>? CloudCover { get; set; }

        [JsonPropertyName("visibility")]
        public List<double>? Visibility { get; set; }

        [JsonPropertyName("wind_speed_10m")]
        public List<double>? WindSpeed10m { get; set; }

        [JsonPropertyName("wind_direction_10m")]
        public List<double>? WindDirection10m { get; set; }

        [JsonPropertyName("wind_gusts_10m")]
        public List<double>? WindGusts10m { get; set; }

        [JsonPropertyName("uv_index")]
        public List<double>? UvIndex { get; set; }

        [JsonPropertyName("is_day")]
        public List<int>? IsDay { get; set; }
    }

    private class OpenMeteoDailyForecast
    {
        [JsonPropertyName("time")]
        public List<string>? Time { get; set; }

        [JsonPropertyName("weather_code")]
        public List<int>? WeatherCode { get; set; }

        [JsonPropertyName("temperature_2m_max")]
        public List<double>? Temperature2mMax { get; set; }

        [JsonPropertyName("temperature_2m_min")]
        public List<double>? Temperature2mMin { get; set; }

        [JsonPropertyName("apparent_temperature_max")]
        public List<double>? ApparentTemperatureMax { get; set; }

        [JsonPropertyName("apparent_temperature_min")]
        public List<double>? ApparentTemperatureMin { get; set; }

        [JsonPropertyName("sunrise")]
        public List<string>? Sunrise { get; set; }

        [JsonPropertyName("sunset")]
        public List<string>? Sunset { get; set; }

        [JsonPropertyName("uv_index_max")]
        public List<double>? UvIndexMax { get; set; }

        [JsonPropertyName("precipitation_sum")]
        public List<double>? PrecipitationSum { get; set; }

        [JsonPropertyName("precipitation_probability_max")]
        public List<double>? PrecipitationProbabilityMax { get; set; }

        [JsonPropertyName("wind_speed_10m_max")]
        public List<double>? WindSpeed10mMax { get; set; }

        [JsonPropertyName("wind_gusts_10m_max")]
        public List<double>? WindGusts10mMax { get; set; }

        [JsonPropertyName("wind_direction_10m_dominant")]
        public List<double>? WindDirection10mDominant { get; set; }
    }

    private class OpenMeteoAirQualityResponse
    {
        [JsonPropertyName("current")]
        public OpenMeteoCurrentAirQuality? Current { get; set; }
    }

    private class OpenMeteoCurrentAirQuality
    {
        [JsonPropertyName("us_aqi")]
        public double? UsAqi { get; set; }

        [JsonPropertyName("european_aqi")]
        public double? EuropeanAqi { get; set; }

        [JsonPropertyName("pm10")]
        public double? Pm10 { get; set; }

        [JsonPropertyName("pm2_5")]
        public double? Pm2_5 { get; set; }

        [JsonPropertyName("carbon_monoxide")]
        public double? CarbonMonoxide { get; set; }

        [JsonPropertyName("nitrogen_dioxide")]
        public double? NitrogenDioxide { get; set; }

        [JsonPropertyName("sulphur_dioxide")]
        public double? SulphurDioxide { get; set; }

        [JsonPropertyName("ozone")]
        public double? Ozone { get; set; }

        [JsonPropertyName("dust")]
        public double? Dust { get; set; }

        [JsonPropertyName("ammonia")]
        public double? Ammonia { get; set; }
    }

    private class OpenMeteoArchiveResponse
    {
        [JsonPropertyName("daily")]
        public OpenMeteoArchiveDaily? Daily { get; set; }
    }

    private class OpenMeteoArchiveDaily
    {
        [JsonPropertyName("time")]
        public List<string>? Time { get; set; }

        [JsonPropertyName("weather_code")]
        public List<int>? WeatherCode { get; set; }

        [JsonPropertyName("temperature_2m_max")]
        public List<double>? Temperature2mMax { get; set; }

        [JsonPropertyName("temperature_2m_min")]
        public List<double>? Temperature2mMin { get; set; }

        [JsonPropertyName("temperature_2m_mean")]
        public List<double>? Temperature2mMean { get; set; }

        [JsonPropertyName("precipitation_sum")]
        public List<double>? PrecipitationSum { get; set; }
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
    #endregion
}
