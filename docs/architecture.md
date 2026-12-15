# Arhitektura aplikacije WeatherApp

Ta dokument opisuje sistemsko arhitekturo, glavne komponente, podatkovne tokove in razdelitev odgovornosti v aplikaciji **WeatherApp** (Blazor Web App na ogrodju `.NET 10`).

---

## 1. Pregled sistema

WeatherApp je spletna aplikacija v načinu **Blazor Interactive Server**, ki uporabnikom omogoča:
- pregled trenutnega vremena, urne in dnevne napovedi ter kakovosti zraka prek zunanjih storitev **Open-Meteo API**,
- interaktiven **Leaflet zemljevid** s prekrivnimi sloji (kakovost zraka, temperatura, nevihte, toča),
- iskanje lokacij, shranjevanje priljubljenih lokacij in obvestila za prijavljene uporabnike (**ASP.NET Core Identity** + podatkovna baza).

---

## 2. Komponentni diagram arhitekture

```mermaid
flowchart TD
    User["Uporabnik (Brskalnik)"] --> BlazorUI["Blazor Server UI (Components/)"]
    BlazorUI -->|"SignalR (InteractiveServer)"| AppServices["Aplikacijske storitve (Services/)"]
    BlazorUI -->|"IJSRuntime / JS Interop"| LeafletJS["Leaflet + map.js (wwwroot/js/)"]

    AppServices -->|"IWeatherService + IMemoryCache"| OpenMeteoForecast["Open-Meteo Forecast API"]
    AppServices -->|"IWeatherService + IMemoryCache"| OpenMeteoAir["Open-Meteo Air Quality API"]
    LeafletJS -->|"Tile in radarski sloji"| MapTiles["Zunanji ponudniki slojev (OSM, radar, vreme)"]

    AppServices -->|"EF Core + Identity"| Database["Podatkovna baza (Uporabniki, Favoriti, Statistika)"]
```

---

## 3. Slojna struktura projekta

| Sloj / Mapa | Odgovornost | Ključne datoteke in gradniki |
| :--- | :--- | :--- |
| **Predstavitveni sloj** (`Components/`) | Razor strani, postavitev, interaktivne UI komponente in zemljevid | `App.razor`, `Routes.razor`, `Layout/`, `Pages/` |
| **JS Interop in statična sredstva** (`wwwroot/`) | Inicializacija Leaflet zemljevida, markerji in prekrivni sloji | `app.css`, `lib/bootstrap/`, `js/map.js` *(načrtovano)* |
| **Poslovni in storitveni sloj** (`Services/`) | Komunikacija z zunanjimi API-ji, predpomnjenje, obravnava napak, avtentikacija in statistika | `IWeatherService.cs`, `WeatherService.cs` |
| **Podatkovni modeli** (`Models/`) | DTO razredi za deserializacijo JSON odgovorov in domenski modeli | `CurrentWeather.cs`, `HourlyWeather.cs`, `DailyWeather.cs`, `OpenMeteoWeatherResponse.cs`, `AirQualityModels.cs` |
| **Vstopna točka in DI** (`Program.cs`) | Registracija storitev (`AddHttpClient`, `AddRazorComponents`, predpomnilnik, baza, Identity) in HTTP cevovod | `Program.cs` |
| **Testiranje** *(načrtovano)* | E2E testi zemljevida (Playwright), testi komponent (bUnit), testi storitev in baze | `WeatherApp.E2E.Tests` *(načrtovano)* |

---

## 4. Tok podatkov: pridobivanje vremena in prikaz na zemljevidu

```mermaid
sequenceDiagram
    participant U as Uporabnik
    participant C as Blazor komponenta
    participant JS as Leaflet (map.js)
    participant WS as IWeatherService (WeatherService)
    participant Cache as IMemoryCache (načrtovano)
    participant API as Open-Meteo API

    U->>C: Izbere lokacijo ali klikne na zemljevid
    JS-->>C: JSInterop callback (latitude, longitude)
    C->>WS: GetWeatherForecastAsync(lat, lon)
    WS->>Cache: Preveri predpomnilnik
    alt Podatki so v predpomnilniku
        Cache-->>WS: Vrne shranjen odgovor
    else Podatkov ni v predpomnilniku
        WS->>API: HTTP GET /v1/forecast (z nastavljenim Timeout)
        API-->>WS: JSON odgovor
        WS->>Cache: Shrani odgovor (TTL)
    end
    WS-->>C: OpenMeteoWeatherResponse
    C->>JS: Posodobi marker in prekrivne sloje
    JS-->>U: Osvežen zemljevid in vremenski podatki
```

---

## 5. Vmesnik `IWeatherService` in podatkovni modeli

Za ločitev UI komponent od konkretne implementacije API klicev skrbi vmesnik `IWeatherService` (`Services/IWeatherService.cs`):

- `GetCurrentWeatherAsync(double latitude, double longitude, CancellationToken cancellationToken = default)` — vrne `CurrentWeather?`
- `GetWeatherForecastAsync(double latitude, double longitude, CancellationToken cancellationToken = default)` — vrne `OpenMeteoWeatherResponse?` (trenutno, urno in dnevno napoved)
- `GetAirQualityAsync(double latitude, double longitude, CancellationToken cancellationToken = default)` — vrne `OpenMeteoAirQualityResponse?` (indeks kakovosti zraka in koncentracije delcev/plinov)

---

## 6. Varnost, odpornost in testiranje (načrtovano)

- **Odpornost storitev (A2.1)**: `HttpClient` timeout, `IMemoryCache` za razbremenitev API-ja ter zajem `HttpRequestException`, `TaskCanceledException` in `JsonException` z beleženjem prek `ILogger`.
- **Avtentikacija in avtorizacija (A2.2 / A2.4)**: ASP.NET Core Identity, `[Authorize]` in `AuthorizeView` za shranjevanje priljubljenih lokacij in obvestil.
- **Kakovost in brskalniki (A3.1 / A3.2)**: avtomatizirani Playwright E2E testi zemljevida v brskalnikih Chromium, Firefox in WebKit, testi komponent z bUnit ter testi storitev in baze.
