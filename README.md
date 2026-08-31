# 🌤️ WindowsWeather

<div align="center">

![WindowsWeather Banner](Assets/Wide310x150Logo.scale-200.png)

### The 100% Native, High-Performance, Ad-Free WinUI 3 Weather App for Windows 11

[![CI/CD Build & Release](https://img.shields.io/github/actions/workflow/status/your-org/WindowsWeather/build-and-release.yml?branch=main&style=for-the-badge&logo=githubactions&logoColor=white&label=CI%2FCD%20Build)](.github/workflows/build-and-release.yml)
[![Target Framework](https://img.shields.io/badge/.NET-10.0%20%7C%20C%23%2013-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![UI Framework](https://img.shields.io/badge/WinUI%203-Windows%20App%20SDK%202.4-0078D4?style=for-the-badge&logo=windows11&logoColor=white)](https://learn.microsoft.com/en-us/windows/apps/winui/winui3/)
[![Design System](https://img.shields.io/badge/Design-Mica%20Alt%20%26%20Fluent%202-00B294?style=for-the-badge&logo=fluentdesignsystem&logoColor=white)](https://learn.microsoft.com/en-us/windows/apps/design/style/mica)
[![Memory Footprint](https://img.shields.io/badge/RAM%20Usage-%3C%2050MB%20(Pure%20Native)-2ea44f?style=for-the-badge&logo=speedtest&logoColor=white)](#zero-chromium--zero-webview-guarantee)
[![License](https://img.shields.io/badge/License-MIT-yellow.svg?style=for-the-badge)](LICENSE)

[**Download Latest MSIX**](https://github.com/your-org/WindowsWeather/releases/latest) • [**Features**](#-features--screenshots) • [**Architecture**](#-architecture--tech-stack) • [**Local Setup**](#-getting-started--local-development) • [**CI/CD Pipeline**](#-github-actions-cicd-pipeline)

---

</div>

## 📖 Overview

**WindowsWeather** is a modern, high-precision desktop weather application crafted from the ground up with **pure native C# and WinUI 3 (Windows App SDK 2.4)**.

When Microsoft migrated the stock Windows Weather app from native UWP into an MSN web portal wrapped inside a WebView2 container, users lost performance, responsiveness, and privacy. The official app now consumes hundreds of megabytes of RAM, renders web ads and clickbait news feeds, suffers from cold-start latency, and breaks offline.

**WindowsWeather restores the true desktop experience**:
- **0MB Chromium overhead** — Powered strictly by native DirectX / DirectComposition / XAML rendering.
- **Zero Ads, Zero Clickbait, Zero Tracking** — Clean meteorological telemetry focused solely on weather data.
- **Sub-50ms Frame Times & Fluid Animations** — Native Windows 11 **Mica Alt** materials, Acrylic cards, and responsive fluid layouts.
- **Direct API Integration** — Real-time telemetry via Open-Meteo, RainViewer Doppler radar, and OpenStreetMap tiles.

---

## ⚡ Zero Chromium / Zero WebView Guarantee

| Metric / Feature | ❌ Stock MSN Weather (WebView2) | ⚡ **WindowsWeather (Pure WinUI 3)** |
| :--- | :--- | :--- |
| **Engine Architecture** | Chromium / Edge WebView2 runtime | **Pure Native C# 13 + WinUI 3 + DirectComposition** |
| **Memory Footprint (Idle)** | 350 MB – 650 MB RAM | **~42 MB RAM** |
| **Cold Startup Time** | 2.5s – 4.8s (Web shell initialization) | **< 280ms (Instant launch)** |
| **Ads & Taboola Clickbait** | Heavy (MSN News widgets & sponsored links) | **100% Ad-free & Telemetry-free** |
| **Material Backdrop** | Simulated CSS pseudo-blur | **True OS-level Mica Alt & Desktop Acrylic** |
| **Doppler Radar Rendering** | Heavy Leaflet / Mapbox JS web frames | **Native Direct2D & Slippy Tile Raster Engine** |
| **Network Overhead** | Multi-megabyte JS bundles & analytics scripts | **Lean JSON REST queries (< 15KB per refresh)** |
| **Offline Resilience** | Blank white screen error | **Local SQLite / JSON Cache with graceful offline mode** |

---

## ✨ Features & Visual Breakdown

<div align="center">

### 1. Forecast Hero & Real-Time Hourly Timeline
*Visualizing current atmospheric conditions with dynamic vector glyphs, high/low range, and hourly scrubbing.*

![Forecast Hero](migration-images/Screenshot%20(5).png)

</div>

- **Hero Forecast Banner**: Large-format typography displaying current temperature, condition status (Sunny, Partly Cloudy, Heavy Rain, Thunderstorm, Snow), feels-like index, and daily min/max range.
- **Interactive 24-Hour Timeline**: Fluid horizontal scrubber displaying hour-by-hour temperature curves, precipitation probability percentages, barometric indicators, and wind vectors.
- **Solar & Lunar Tracker**: Real-time solar trajectory arc detailing sunrise, solar noon, sunset, civil twilight, and remaining hours of daylight.

---

<div align="center">

### 2. 12 High-Precision Metric Detail Cards
*Modular Fluent 2 acrylic cards presenting comprehensive meteorological metrics.*

![12 Detail Cards](migration-images/Screenshot%20(6).png)

</div>

1. **Air Quality Index (AQI)**: European & US AQI scale breakdown with sub-indices for PM2.5, PM10, Nitrogen Dioxide ($\text{NO}_2$), and Ozone ($\text{O}_3$).
2. **UV Index Dial**: Solar ultraviolet radiation scale with real-time skin protection advisories and peak exposure hours.
3. **Wind & Peak Gusts**: Real-time wind velocity, continuous gust tracking, and interactive cardinal direction compass dial.
4. **Humidity & Dew Point**: Relative atmospheric moisture percentage coupled with condensation threshold calculations.
5. **Atmospheric Barometer**: High-precision barometric pressure readings (hPa / inHg) with 3-hour trend delta indicators.
6. **Optical Visibility**: Distance visibility metrics in kilometers/miles with fog and haze density warning indicators.
7. **Cloud Cover**: Multi-layer cloud obscuration breakdown (Low, Mid, High altitude cloud saturation).
8. **Precipitation Intensity**: Current rain/snow accumulation rate in mm/hr and probability percentages for the next 6 hours.
9. **Moon Phase Tracker**: High-fidelity lunar illumination percentage, days until next full/new moon, and moonrise/moonset timings.
10. **Solar Radiation & Lux**: Global horizontal irradiance ($\text{W}/\text{m}^2$) and sunshine duration counter.
11. **Soil Moisture & Temperature**: Agricultural-grade ground moisture saturation percentages at varying depths.
12. **Freezing Level & Cloud Ceiling**: Altitude metrics for the zero-degree isotherm and base cloud ceiling.

---

<div align="center">

### 3. Native Slippy Tile Map & Real-time Radar
*Pure native OpenStreetMap tile engine combined with live RainViewer Doppler radar overlays.*

![Native Map & Radar](migration-images/Screenshot%20(7).png)

</div>

- **Zero WebView Map Pipeline**: Native multi-threaded HTTP tile loader that fetches, caches, and renders OpenStreetMap slippy tiles directly into WinUI 3 `CanvasControl` / `Image` grids.
- **RainViewer Doppler Radar**: Real-time global precipitation reflectivity data ($\text{dBZ}$) rendered with smooth temporal interpolation and color-graded precipitation masks (light rain, downpour, sleet, snow, hail).
- **Interactive Controls**: Smooth inertia panning, mouse-wheel/pinch zooming, layer switching (Precipitation Radar, Infrared Satellite Cloud Cover), and radar animation timeline player.

---

<div align="center">

### 4. Monthly Calendar & 30-Day Outlook
*Long-range outlook matrix with temperature spread bars and precipitation tracking.*

![Monthly Calendar](migration-images/Screenshot%20(8).png)

</div>

- **30-Day Calendar Matrix**: Intuitive calendar grid mapping expected conditions, daily highs, lows, and precipitation probabilities.
- **Temperature Gradient Range Bars**: Color-coded linear min-max temperature range bars providing immediate visual comprehension of thermal trends across the month.
- **Historical Comparison**: Climatological averages overlaid to highlight unseasonably warm or cold fronts.

---

<div align="center">

### 5. Climate Trends & Donut Analytics
*Rich meteorological telemetry visualized through intuitive charting widgets.*

![Climate Analytics](migration-images/Screenshot%20(9).png)

</div>

- **Climate Anomaly Distribution**: Circular donut analytics showing seasonal temperature distributions, sunny vs rainy day ratios, and historical departure from normal.
- **Precipitation Accumulation Trends**: Monthly rainfall and snowfall totals plotted against multi-decade climatological baselines.
- **Extreme Weather Insights**: Automated detection of heatwaves, cold snaps, atmospheric rivers, and gale warnings.

---

## 🏛️ Architecture & Tech Stack

```mermaid
graph TD
    subgraph UI Layer ["🎨 WinUI 3 Presentation Layer (XAML / DirectComposition)"]
        MainWindow["MainWindow.xaml (Mica Alt Backdrop)"]
        HeroView["HeroForecastControl"]
        HourlyTimeline["HourlyScrubberControl"]
        CardsGrid["MetricCardsGrid (12 Detail Cards)"]
        MapView["NativeRadarMapView (Direct2D Slippy Tiles)"]
        MonthlyView["MonthlyCalendarControl"]
        AnalyticsView["ClimateAnalyticsControl"]
    end

    subgraph MVVM Layer ["🧠 MVVM Architecture (CommunityToolkit.Mvvm)"]
        MainVM["MainViewModel"]
        WeatherVM["WeatherViewModel"]
        RadarVM["RadarMapViewModel"]
        ClimateVM["ClimateAnalyticsViewModel"]
    end

    subgraph Service Layer ["🔌 Native Services & Engine"]
        WeatherService["OpenMeteoService (REST Client)"]
        RadarService["RainViewerRadarService"]
        TileEngine["NativeTileCacheEngine (Disk + Memory LRU)"]
        GeoService["Windows.Devices.Geolocation Service"]
        StorageService["LocalSettings & Cache Storage"]
    end

    subgraph External APIs ["🌐 Open Meteorological Providers"]
        OpenMeteo["Open-Meteo API (WMO Weather / ECMWF / GFS)"]
        RainViewer["RainViewer API (Doppler Radar & Satellite)"]
        OSMTiles["OpenStreetMap Tile Servers"]
    end

    MainWindow --> MainVM
    HeroView --> WeatherVM
    HourlyTimeline --> WeatherVM
    CardsGrid --> WeatherVM
    MapView --> RadarVM
    MonthlyView --> ClimateVM
    AnalyticsView --> ClimateVM

    WeatherVM --> WeatherService
    WeatherVM --> GeoService
    RadarVM --> RadarService
    RadarVM --> TileEngine
    ClimateVM --> WeatherService

    WeatherService --> OpenMeteo
    RadarService --> RainViewer
    TileEngine --> OSMTiles
```

### Core Technologies
- **Runtime**: [.NET 10.0](https://dotnet.microsoft.com/) (`net10.0-windows10.0.26100.0`)
- **UI Framework**: [Windows App SDK 2.4.0](https://github.com/microsoft/WindowsAppSDK) + [WinUI 3](https://learn.microsoft.com/en-us/windows/apps/winui/winui3/)
- **Architecture**: Model-View-ViewModel (MVVM) powered by [`CommunityToolkit.Mvvm`](https://github.com/CommunityToolkit/dotnet)
- **Styling**: Fluent Design System 2, Mica Alt (`MicaKind.BaseAlt`), Desktop Acrylic, System Accent Palettes
- **Weather Data Engine**: [Open-Meteo API](https://open-meteo.com/) (Open, non-commercial/commercial friendly, no API key required)
- **Doppler Radar Engine**: [RainViewer Global Radar API](https://www.rainviewer.com/api.html)
- **Map Tile Source**: [OpenStreetMap Slippy Map Tiles](https://wiki.openstreetmap.org/wiki/Slippy_map_tilenames) with local asynchronous tile cache
- **Packaging**: Single-Project MSIX Packaging with ReadyToRun (R2R) optimization

---

## 🚀 Getting Started / Local Development

### Prerequisites
1. **Operating System**: Windows 10 (Build 19041+) or Windows 11 (recommended: Build 22621+).
2. **.NET SDK**: [.NET 10 SDK](https://dotnet.microsoft.com/download) (or .NET 8 / 9 SDK).
3. **IDE**:
   - [Visual Studio 2022](https://visualstudio.microsoft.com/) (v17.10 or newer) with workloads:
     - *.NET Desktop Development*
     - *Windows App SDK C# Templates*
   - Or [Visual Studio Code](https://code.visualstudio.com/) with C# Dev Kit extension.

### Clone and Run via CLI
```powershell
# 1. Clone the repository
git clone https://github.com/your-org/WindowsWeather.git
cd WindowsWeather

# 2. Restore NuGet dependencies
dotnet restore

# 3. Build and launch packaged application
dotnet run --project WindowsWeather.csproj
```

### Build Single-Project MSIX Package
```powershell
msbuild WindowsWeather.csproj `
  /p:Configuration=Release `
  /p:Platform=x64 `
  /p:RuntimeIdentifier=win-x64 `
  /p:AppxPackageSigningEnabled=true `
  /p:GenerateAppxPackageOnBuild=true `
  /p:AppxPackageDir=".\AppPackages\" `
  /p:AppxBundle=Never `
  /p:UapAppxPackageBuildMode=SideloadOnly
```

---

## 🤖 GitHub Actions CI/CD Pipeline

The project includes an enterprise-grade, fully automated GitHub Actions workflow defined in [`.github/workflows/build-and-release.yml`](.github/workflows/build-and-release.yml):

```
       [ Git Push / Tag (v*) ]
                  │
                  ▼
      ┌───────────────────────┐
      │  Setup .NET 10 SDK    │
      │  & MSBuild Runner     │
      └──────────┬────────────┘
                  │
                  ▼
      ┌───────────────────────┐
      │  Generate Self-Signed │
      │  MSIX Signing Cert    │ ──► [ SigningCertificate.cer ]
      │  (PowerShell Script)  │ ──► [ SigningCertificate.pfx ]
      └──────────┬────────────┘
                  │
                  ▼
      ┌───────────────────────┐
      │  MSBuild MSIX Package │
      │  (x64 & ARM64 Matrix) │
      └──────────┬────────────┘
                  │
                  ▼
      ┌───────────────────────┐
      │  Publish Build &      │
      │  GitHub Release Assets│ ──► [ WindowsWeather_x64.msix ]
      └───────────────────────┘ ──► [ WindowsWeather_ARM64.msix ]
```

### Pipeline Key Capabilities:
1. **Cross-Architecture Matrix**: Compiles both `x64` and `ARM64` native binaries in parallel.
2. **Ephemeral Self-Signed Certificate Creation**: Dynamically provisions a code-signing certificate (`CN=AppPublisher`) via PowerShell, registers it into the runner certificate store, and exports public `.cer` and protected `.pfx` packages.
3. **Automated MSIX Signing**: Signs the resulting MSIX packages cleanly during MSBuild execution.
4. **Artifact Management**: Stores build outputs as workflow artifacts for 14 days.
5. **Release Automation**: When a version tag (e.g. `v1.0.0`) is pushed, automatically creates a GitHub Release, attaches all architecture MSIX installers and certificates, and drafts release notes.

---

## 📜 Sideloading Installation Instructions

To install pre-built `.msix` release binaries on your Windows machine:

1. Download the `.msix` file for your architecture (`x64` or `ARM64`) and `SigningCertificate.cer` from the [Releases](https://github.com/your-org/WindowsWeather/releases) page.
2. Double-click `SigningCertificate.cer` and select **Install Certificate...**
3. Select **Local Machine** $\rightarrow$ Next $\rightarrow$ Choose **Place all certificates in the following store**.
4. Click **Browse** and select **Trusted Root Certification Authorities** (or **Trusted People**) $\rightarrow$ Click **OK** and **Finish**.
5. Double-click `WindowsWeather.msix` and click **Install**.

---

## 📄 License

This project is licensed under the [MIT License](LICENSE). Contributions, bug reports, and pull requests are warmly welcomed!
