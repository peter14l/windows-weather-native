---
name: windows-weather
description: >-
  Build, test, debug, package, and maintain the WindowsWeather native WinUI 3 desktop application.
  Use when the user asks to build, run, package as MSIX, diagnose crashes, modify weather data,
  or update the Fluent UI / Mica interface for WindowsWeather.
---

# WindowsWeather Development & Operations Skill

This skill provides step-by-step runbooks and procedures for developing, debugging, packaging, and operating the native Windows 11 **WindowsWeather** WinUI 3 desktop application.

---

## 1. Quick Reference & Commands

Task | Command / Script | Context
:--- | :--- | :---
**Fast Unpackaged Debug** | `dotnet run -c Debug` | Instant dev iteration without MSIX overhead
**Clean & Build Project** | `dotnet build WindowsWeather.csproj -c Debug` | Standard compilation check
**Full MSIX Package & Run** | `.\build-and-run-msix.ps1` | Creates cert, compiles MSIX, installs, and launches via AUMID
**Launch Installed MSIX** | `Start-Process "shell:AppsFolder\472E39A5-0B47-46DB-8A1B-D949E2B4CA7C_1z32rh13vfry6!App"` | Starts sideloaded application
**View Startup Log** | `Get-Content F:\Weather\startup.log -Tail 20` | Check `OnLaunched` and `MainWindow.ctor` progress
**View Crash Log** | `Get-Content F:\Weather\app_error.log -Tail 30` | Check unhandled XAML exceptions
**Check Process Status** | `Get-Process WindowsWeather -ErrorAction SilentlyContinue` | Verify if application is currently alive

---

## 2. Standard Workflow Procedures

### Procedure A: Fast Local Debugging (Unpackaged)
Use this procedure when iterating on XAML design, ViewModels, or Services:
1. Ensure no previous instance is running:
   ```powershell
   Stop-Process -Name WindowsWeather -Force -ErrorAction SilentlyContinue
   ```
2. Run from the project root:
   ```powershell
   dotnet run -c Debug
   ```
3. Inspect standard console output and `startup.log`.

---

### Procedure B: Full MSIX Packaging, Sideloading, and Launch
Use this procedure for release validation, packaging checks, or when the user requests an MSIX build:
1. Run the packaging automation script:
   ```powershell
   powershell -ExecutionPolicy Bypass -File .\build-and-run-msix.ps1 -Configuration Release -Platform x64
   ```
2. The script executes the following automated pipeline:
   - **Certificate**: Verifies `SigningCertificate.pfx` and trusts `SigningCertificate.cer` in `Cert:\LocalMachine\TrustedPeople`.
   - **Cleanup**: Removes old sideloaded packages matching `472E39A5*`.
   - **Compilation**: Runs `dotnet publish` with `/p:WindowsPackageType=MSIX /p:PublishTrimmed=false`.
   - **Installation**: Runs `Add-AppxPackage` on the generated `.msix`.
   - **Activation**: Invokes the application user model ID `472E39A5-0B47-46DB-8A1B-D949E2B4CA7C_1z32rh13vfry6!App`.

---

### Procedure C: Diagnosing and Fixing Runtime Crashes
If the application fails to start or exits abruptly:

1. **Check Application Logs**:
   ```powershell
   Get-Content F:\Weather\startup.log -Tail 30
   Get-Content F:\Weather\app_error.log -Tail 30
   ```
2. **Inspect Windows Event Logs for Native/Xaml Aborts**:
   ```powershell
   Get-WinEvent -FilterHashtable @{LogName='Application'; Level=1,2; StartTime=(Get-Date).AddMinutes(-15)} -ErrorAction SilentlyContinue | Format-List TimeCreated, ProviderName, Message
   ```
3. **Common Diagnoses**:
   - **`NullReferenceException` in `WinRT.TypeExtensions.GetAbiToProjectionVftblPtr`**:
     *Root cause*: IL Trimming is enabled.
     *Resolution*: Ensure `<PublishTrimmed>False</PublishTrimmed>` in `WindowsWeather.csproj` and `/p:PublishTrimmed=false` in build scripts.
   - **`XamlParseException: Cannot find a Resource with the Name/Key ...`**:
     *Root cause*: StaticResource reference in XAML missing or defined out of order in `App.xaml` or page resources.
     *Resolution*: Change to a defined ThemeResource or move resource definition before the consumer.
   - **AutoSuggestBox showing class type name string**:
     *Root cause*: Missing `DisplayName` template and `ToString()` fallback.
     *Resolution*: Define `AutoSuggestBox.ItemTemplate` and ensure `LocationItem.cs` has `public override string ToString() => DisplayName;`.

---

## 3. UI/UX Design System Rules

- **Window Backdrop**: Keep `Mica Alt` or `Mica` enabled on `MainWindow.xaml` with custom TitleBar.
- **Navigation Pane**:
  - `PaneDisplayMode="Left"` with `IsPaneOpen="True"` (open by default).
  - Open width: `220px`, compact collapsed width: `48px`.
  - Override `NavigationViewContentMargin` and `NavigationViewMinimalContentMargin` to `0,0,0,0`.
- **Theme Support**: Use `ThemeHelper.ApplyTheme(preference)` in `Helpers/ThemeHelper.cs` to handle Dark, Light, or System themes dynamically without restarting the application.
- **Hourly Weather Cards**: When adding metrics or tabs to the hourly forecast section, update `UpdateCategoryDisplay(...)` in `HourlyWeatherItem.cs` to ensure real-time visual updates.

---

## 4. Open-Meteo Integration Guidelines

- Base URLs:
  - Forecast: `https://api.open-meteo.com/v1/forecast`
  - Geocoding: `https://geocoding-api.open-meteo.com/v1/search`
  - Air Quality: `https://air-quality-api.open-meteo.com/v1/air-quality`
  - Historical: `https://archive-api.open-meteo.com/v1/archive`
- Coordinate Format: Round to 4 decimal places.
- Live Geolocation: Use IP-based fallback via `ipapi.co` / `ip-api.com` when hardware GPS is unavailable or disabled.
- Startup Location Priority:
  1. User-configured Startup Favorite (if saved in `SettingsService`).
  2. Live Geolocation (IP / GPS).
  3. Default fallback coordinates (e.g., London / New York).
