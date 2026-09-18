# WindowsWeather - Antigravity Agent Guidelines

Welcome to the **WindowsWeather** codebase. This file establishes the core architectural rules, coding standards, packaging procedures, and critical pitfalls for developing and maintaining this native Windows 11 WinUI 3 application with Google Antigravity CLI (`agy`).

---

## 1. Project Overview & Environment

- **Application Name**: WindowsWeather (Package ID: `472E39A5-0B47-46DB-8A1B-D949E2B4CA7C`, AppID: `App`)
- **AUMID**: `472E39A5-0B47-46DB-8A1B-D949E2B4CA7C_1z32rh13vfry6!App`
- **Target Framework**: `net10.0-windows10.0.26100.0`
- **SDK**: `Microsoft.NET.Sdk` with WinUI 3 & Windows App SDK `1.8.x`
- **Target Platform**: Windows 10 Version 1809 (Build 17763) or higher, optimized for Windows 11 Fluent Design
- **Architecture**: MVVM with `CommunityToolkit.Mvvm` (Source Generators)
- **Primary Data Provider**: Open-Meteo Weather, Air Quality, Geocoding, and Historical APIs (No API key required)

---

## 2. Architecture & Code Structure

Follow Clean Architecture and strict separation of concerns across the project directories:

```
F:\Weather\
├── Controls/           # Custom Canvas/Win2D-style rendering controls (Compass, Gaps, Gauges, Map, Trend Charts)
├── Converters/         # XAML IValueConverter implementations (WeatherConverters.cs)
├── Helpers/            # Cross-cutting utility helpers (WeatherCodeHelper.cs, ThemeHelper.cs)
├── Models/             # Domain data contracts, DTOs, and observable entities
├── Services/           # API clients, local persistence, network, and location services
├── ViewModels/         # MVVM ViewModel classes (inheriting ObservableObject)
├── Views/              # WinUI 3 XAML pages and views
├── Assets/             # App icons, splash screens, store assets
├── MainWindow.xaml     # Shell navigation host with NavigationView and Mica Alt backdrop
├── WindowsWeather.csproj # Project build configuration
└── build-and-run-msix.ps1 # Sideloading, build, packaging, and launch automation
```

### MVVM Standards
- **ViewModels**: Always inherit from `CommunityToolkit.Mvvm.ComponentModel.ObservableObject`.
- **Observable Properties**: Prefer `[ObservableProperty]` attributes to generate boilerplate `INotifyPropertyChanged` backing properties.
- **Commands**: Use `[RelayCommand]` on asynchronous or synchronous methods (`async Task RefreshAsync()` -> generates `RefreshCommand`).
- **Data Binding in XAML**: Use compile-time `{x:Bind ...}` with explicit `Mode=OneWay` or `Mode=TwoWay` where applicable. Ensure `x:DataType` is specified in `DataTemplate` definitions.

---

## 3. Critical WinUI 3 & CsWinRT Pitfalls

### ⚠️ Never Enable IL Trimming (`PublishTrimmed`)
- **Rule**: Keep `<PublishTrimmed>False</PublishTrimmed>` in `WindowsWeather.csproj` and `/p:PublishTrimmed=false` in build scripts.
- **Why**: WinUI 3 and CsWinRT generate COM Callable Wrappers (CCWs) for data binding against managed types (such as `ObservableCollection<T>` and custom model classes). When IL trimming is active, the trimmer strips reflection and type metadata needed by `WinRT.TypeExtensions.GetAbiToProjectionVftblPtr`, causing fatal runtime `NullReferenceException` crashes inside `IItemsControlMethods.set_ItemsSource`.

### ⚠️ AutoSuggestBox & Dropdown Rendering
- When binding items to `AutoSuggestBox` (e.g. location search results):
  1. Always define an `AutoSuggestBox.ItemTemplate` containing a `DataTemplate` bound to `DisplayName`.
  2. Always specify `TextMemberPath="DisplayName"`.
  3. Ensure the underlying model (`LocationItem`) overrides `ToString() => DisplayName;` so that fallback text formatting never renders the raw namespace type string (`"WindowsWeather.Models.Location"`).

### ⚠️ Navigation & Layout Margins
- `MainWindow.xaml` uses `PaneDisplayMode="Left"` with `IsPaneOpen="True"` (default expanded state).
- To prevent unsightly double margins or excessive horizontal whitespace on child pages:
  - Override `NavigationViewContentMargin` and `NavigationViewMinimalContentMargin` to `0,0,0,0` in `MainWindow.Resources`.
  - Child pages (`ForecastPage.xaml`, `CalendarPage.xaml`, etc.) must maintain tight root padding (e.g., `16,12,16,24`) rather than nested wide margins.

### ⚠️ Canvas & Custom Controls Hierarchy
- Custom visual controls (e.g., `NativeTileMapControl`, `RadialGaugeControl`) using Microsoft XAML Canvas/Shapes must properly clear and redraw on layout updates.
- Do not embed controls inside themselves (avoid recursive child additions to canvas).

---

## 4. Packaging, Build, & Sideloading Procedures

### Development / Unpackaged Debug Run
To quickly test code changes without packaging:
```powershell
dotnet run -c Debug
```

### MSIX Packaging & Sideloading Run
For full packaged execution and release verification, always use the automated script:
```powershell
.\build-and-run-msix.ps1 -Configuration Release -Platform x64
```
**Key Steps executed by the script**:
1. Verifies/generates the self-signed certificate `CN=AppPublisher` (`SigningCertificate.pfx`).
2. Registers the certificate in both `Cert:\LocalMachine\TrustedPeople` and `Cert:\CurrentUser\TrustedPeople`.
3. Uninstalls any previously installed package version matching `472E39A5*`.
4. Executes `dotnet publish WindowsWeather.csproj /p:WindowsPackageType=MSIX /p:PublishTrimmed=false`.
5. Installs the generated MSIX bundle using `Add-AppxPackage`.
6. Launches the application via its App User Model ID (AUMID):
   ```powershell
   Start-Process "shell:AppsFolder\472E39A5-0B47-46DB-8A1B-D949E2B4CA7C_1z32rh13vfry6!App"
   ```

*Note*: Packaged MSIX apps cannot be launched by calling `WindowsWeather.exe` directly inside `C:\Program Files\WindowsApps\...` without activation context; they must be invoked through `shell:AppsFolder\<AUMID>`.

---

## 5. Diagnostic Logging & Crash Triage

- **Startup Logging**: `App.xaml.cs` writes lifecycle checkpoints to `startup.log` (in project directory).
- **Unhandled Exceptions**: Unhandled XAML exceptions are captured by `App.UnhandledException` and written to `app_error.log`.
- **Windows Event Viewer**: For native or low-level aborts, check the Application Event Log:
  ```powershell
  Get-WinEvent -FilterHashtable @{LogName='Application'; Level=1,2; StartTime=(Get-Date).AddMinutes(-30)}
  ```

---

## 6. Antigravity Agent Guidelines

- **Code Formatting & Links**: Whenever reporting file paths or code symbols to the user, always format as clickable markdown file links (`[FileName.cs](file:///F:/Weather/FileName.cs)`).
- **Maintain Documentation Integrity**: Preserve existing comments, docstrings, and licensing headers.
- **Progressive Delivery**: When completing a task, verify the build with `dotnet build` or `build-and-run-msix.ps1` before committing or finalizing.
