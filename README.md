# WeatherApp (APVN)

**WeatherApp** (*Aplikacija za prikaz vremenske napovedi*) is a web application built with **ASP.NET Core Blazor (.NET 10, Interactive Server)** for viewing real-time weather forecasts, hourly/daily data, air quality metrics, weather alerts, and an interactive **Leaflet** weather map powered by **Open-Meteo** APIs.

Developed as a team project for the **TPO** course at **UL FRI (2026/2027)**.

---

## Features

### Currently Working
- **Interactive Weather Map (`/map`)**:
  - Full-canvas Leaflet map with OpenStreetMap base tiles and Blazor JS Interop (`wwwroot/js/map.js`).
  - Automatic geolocation detection on load (with fallback to Ljubljana) and a dedicated GPS locate button.
  - City search with live autocomplete powered by the Open-Meteo Geocoding API (`GeocodingService`).
  - Click anywhere on the map or on regional station pills to inspect weather and air quality.
  - **4 Toggleable Overlay Layers**:
    - Temperature (`°C`) with regional station pills and thermal circles,
    - Air Quality (`EAQI`, `PM10`, `O₃`),
    - Storms (RainViewer live radar tiles + WMO 80–99 storm markers),
    - Hail risk (WMO convective codes `96` and `99`).
  - **1-Hour Clickable Forecast Strip** (`Zdaj` + next 11 hours) updating both the inspector panel and active overlays.
  - Contextual storm/hail warning banner (WMO `95–99`) and dynamic color scale legend.
- **Weather & Alert Backend Services**:
  - `WeatherService`: fetches current, hourly, and daily weather (Open-Meteo Forecast API) and current air quality (Open-Meteo Air Quality API) using named `IHttpClientFactory` clients (`"WeatherApi"`, `"AirQualityApi"`).
  - `WeatherCodeService`: translates WMO weather codes into human-readable descriptions.
  - `WeatherAlertService`: evaluates forecast and air quality data for severe weather alerts.
  - `GeocodingService`: searches cities/locations via Open-Meteo Geocoding API with 10-second timeout and error handling.

### In Progress
- **Dedicated Text Forecast & Air Quality Pages** *(In Progress — `Weather.razor` currently still contains the default Blazor template)*
- **Database & Migrations** *(In Progress — `ApplicationDbContext` and `ApplicationUser` exist, EF Core provider and migrations are not yet configured)*
- **User Registration, Login & Authorization UI** *(In Progress — ASP.NET Core Identity cookies and auth middleware are registered in `Program.cs`, login/registration pages and `[Authorize]` / `AuthorizeView` guards are pending)*
- **Persistent Favorite Locations (`AddToFavorites()`)** *(In Progress — star button on `/map` currently toggles local UI state only)*
- **Usage Statistics & Browser Notifications API** *(In Progress)*
- **Automated Test Suites** *(In Progress — Playwright E2E, bUnit component tests, and service unit tests)*

---

## Technologies Used

- **Backend & UI Framework**: .NET 10 (`net10.0`), ASP.NET Core Blazor Web App (`InteractiveServer` render mode)
- **Authentication & Data**: `Microsoft.AspNetCore.Identity.EntityFrameworkCore` (`10.0.16`)
- **HTTP & Serialization**: `IHttpClientFactory`, `System.Text.Json`
- **Mapping & Frontend**: Leaflet `1.9.4`, OpenStreetMap tiles, RainViewer public radar API, Bootstrap 5, Scoped CSS
- **External Weather APIs**:
  - [Open-Meteo Weather Forecast API](https://open-meteo.com/en/docs)
  - [Open-Meteo Air Quality API](https://open-meteo.com/en/docs/air-quality-api)
  - [Open-Meteo Geocoding API](https://open-meteo.com/en/docs/geocoding-api)

---

## Project Structure

```text
WeatherApp1-main/
├── Components/
│   ├── Layout/           # MainLayout, NavMenu, ReconnectModal
│   ├── Pages/            # Routable pages (Map.razor, Home.razor, Weather.razor, Error.razor, ...)
│   ├── Shared/           # Reusable components (WeatherMap.razor & scoped CSS)
│   ├── App.razor         # Root HTML document, Leaflet & map.js script includes
│   └── Routes.razor      # Blazor router configuration
├── Data/                 # ApplicationDbContext (EF Core + Identity foundation)
├── Models/               # DTOs (CurrentWeather, HourlyWeather, DailyWeather, AirQualityResponse, GeocodingModels, WeatherAlert, ApplicationUser)
├── Services/             # WeatherService, GeocodingService, WeatherCodeService, WeatherAlertService
├── wwwroot/
│   ├── js/map.js         # Leaflet map initialization, geolocation, overlays & JS Interop
│   ├── lib/bootstrap/    # Bootstrap static assets
│   └── app.css           # Global styles
├── docs/                 # Architecture documentation & UML Use Case diagram (PDF/HTML)
├── Properties/           # launchSettings.json (Development HTTP/HTTPS profiles)
├── Program.cs            # DI container setup, HttpClientFactory, Identity auth middleware, HTTP pipeline
└── WeatherApp.csproj     # .NET 10 Web SDK project file
```

---

## Getting Started

### Prerequisites
- **.NET 10 SDK** (or newer — verified with `.NET 10.0.100-rc.2` and `.NET 11.0.100` SDKs installed).
  Verify your installed SDKs with:
  ```bash
  dotnet --list-sdks
  ```

### 1. Clone the Repository
```bash
git clone https://github.com/sf9778/WeatherApp1.git
cd WeatherApp1
git checkout feature/leaflet-new
```

### 2. Configuration, User Secrets & Environment Variables
- **API Keys**: None required. Open-Meteo Forecast, Air Quality, and Geocoding APIs are free for non-commercial use without an API key.
- **User Secrets / Connection Strings**: No database connection string is required yet. Once the database provider and migrations are wired up (A2.2), store sensitive values locally using:
  ```bash
  dotnet user-secrets init
  dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your-connection-string>"
  ```
- **Environment Variable**: Make sure `ASPNETCORE_ENVIRONMENT=Development` is active when running locally (automatically set by `Properties/launchSettings.json`).
  > **Note**: Running `dotnet run --no-launch-profile` without setting `ASPNETCORE_ENVIRONMENT=Development` starts the app in `Production` mode, where un-published `MapStaticAssets()` files (such as `blazor.web.js` and `WeatherApp.styles.css`) will fail to load.

### 3. Database Migrations
*(Not yet configured — `ApplicationDbContext` exists, but no EF Core database provider or migrations have been generated yet. Once added in A2.2, run `dotnet ef database update`.)*

### 4. Build & Run
Build the project:
```bash
dotnet build
```

Run using the Development HTTP profile:
```bash
dotnet run --launch-profile http
```
Or explicitly in PowerShell without auto-launching a browser window:
```powershell
$env:ASPNETCORE_ENVIRONMENT='Development'; dotnet run --no-launch-profile --urls http://localhost:3261
```

Then open in your browser:
- **Interactive Weather Map**: `http://localhost:3261/map`
- **Home**: `http://localhost:3261/`

---

## Running Tests

Automated test projects (**Playwright** E2E map tests, **bUnit** component tests, and **WeatherService**/database unit tests) are planned under Phase 3 (`A3.1` / `A3.2`) and are **not yet present** in the repository.

Once the test projects are added, tests will be executed with:
```bash
dotnet test
```

---

## Architecture Overview

WeatherApp follows a three-tier architecture (see [docs/architecture.md](docs/architecture.md) for full Mermaid diagrams):

1. **Browser (Client)**: Renders the interactive Blazor UI over SignalR and runs **Leaflet** (`wwwroot/js/map.js`) for map tiles, geolocation, and overlay rendering via `IJSRuntime` / `DotNetObjectReference`.
2. **Blazor Server Application (.NET 10)**: Hosts Razor components, `WeatherService`, `GeocodingService`, `WeatherCodeService`, `WeatherAlertService`, `IHttpClientFactory`, and ASP.NET Core Identity auth middleware.
3. **External Services**: Open-Meteo Forecast API, Open-Meteo Air Quality API, Open-Meteo Geocoding API, OpenStreetMap tile servers, and RainViewer public radar API.

---

## Team Members & Roles

| Member | Primary Responsibilities |
| :--- | :--- |
| **Sebastjan** | Project lead, requirements & user stories, DB schema & migrations, ASP.NET Core Identity & auth middleware, `WeatherService` parsing, favorites (`AddToFavorites`, `[Authorize]`), hosting/HTTPS |
| **Nik** | Architecture diagram & documentation, Leaflet map & JS Interop + overlay layers (`A2.3`), city search (`GeocodingService`), Playwright map tests & cross-browser testing (`A3.1`/`A3.2`) |
| **Rok** | Work plan & task distribution, wiring components to services, usage statistics logging, service/DB/favorites/bUnit tests, user story verification |
| **Bor** | Mock `map.js` & mock components, Razor UI components (location search, hourly/daily forecast, air quality), weather/air-quality alerts, UI bug fixes |

---

## Known Limitations

- **Open-Meteo API Rate Limits & Forecast Horizon**: Open-Meteo's free tier is intended for non-commercial use with request rate limits and a finite forecast horizon (e.g., up to 7–16 days for weather and ~5 days for air quality).
- **Single Active Location View**: The weather inspector displays detailed forecast and air quality metrics for one selected location at a time.
- **External Tile/Radar Availability**: Base map tiles (OpenStreetMap) and live storm radar frames (RainViewer) depend on external third-party availability.
