# Arhitektura aplikacije WeatherApp

Ta dokument opisuje sistemsko arhitekturo, glavne komponente, podatkovne tokove in razdelitev odgovornosti v aplikaciji **WeatherApp** (Blazor Web App na ogrodju `.NET 10`).

---

## 1. Pregled sistema

WeatherApp je spletna aplikacija v načinu **Blazor Interactive Server**, ki uporabnikom omogoča:
- pregled trenutnega vremena, urne in dnevne napovedi ter kakovosti zraka prek zunanjih storitev **Open-Meteo API**,
- interaktiven **Leaflet zemljevid** s prekrivnimi sloji (kakovost zraka, temperatura, nevihte, toča),
- iskanje lokacij, shranjevanje priljubljenih lokacij za prijavljene uporabnike (**ASP.NET Core Identity** + podatkovna baza).

---

## 2. Komponentni diagram arhitekture

```mermaid
flowchart TD
    User["Uporabnik (Brskalnik)"] --> BlazorUI["Blazor Server UI (Components/)"]
    BlazorUI -->|"SignalR (InteractiveServer)"| AppServices["Aplikacijske storitve (Services/)"]
    BlazorUI -->|"IJSRuntime / JS Interop"| LeafletJS["Leaflet + map.js (wwwroot/js/)"]

    AppServices -->|"WeatherService"| OpenMeteoForecast["Open-Meteo Forecast API"]
    AppServices -->|"WeatherService"| OpenMeteoAir["Open-Meteo Air Quality API"]
    LeafletJS -->|"Tile in radarski sloji"| MapTiles["Zunanji ponudniki slojev (OSM, radar, vreme)"]

    AppServices -->|"EF Core + Identity"| Database["Podatkovna baza (Uporabniki, Favoriti, Statistika)"]
```

---

## 3. Slojna struktura projekta

| Sloj / Mapa | Odgovornost | Ključne datoteke in gradniki |
| :--- | :--- | :--- |
| **Predstavitveni sloj** (`Components/`) | Razor strani, postavitev, interaktivne UI komponente in zemljevid | `App.razor`, `Routes.razor`, `Layout/`, `Pages/` |
| **JS Interop in statična sredstva** (`wwwroot/`) | Inicializacija Leaflet zemljevida, markerji in prekrivni sloji | `app.css`, `lib/bootstrap/`, `js/map.js` |
| **Poslovni in storitveni sloj** (`Services/`) | Komunikacija z zunanjimi API-ji, predpomnjenje, obravnava napak, avtentikacija in statistika | `WeatherService.cs`, `GeocodingService.cs`, `Data/WeatherData.cs` |
| **Podatkovni modeli** (`Models/`) | DTO razredi za deserializacijo JSON odgovorov in domenski modeli | `CurrentWeather.cs`, `HourlyWeather.cs`, `DailyWeather.cs`, `OpenMeteoWeatherResponse.cs`, `AirQualityModels.cs` |
| **Vstopna točka in DI** (`Program.cs`) | Registracija storitev (`AddHttpClient`, `AddRazorComponents`, baza, Identity) in HTTP cevovod | `Program.cs` |
| **Testiranje** | Testi storitev, baze in komponent | `Tests/`, xUnit, bUnit |

## 4. Prikaz vremena na zemljevidu

```mermaid
sequenceDiagram
    participant C as WeatherMap
    participant JS as Leaflet (map.js)
    participant WS as WeatherService
    participant API as Open-Meteo
    JS->>C: Uporabnik izbere lokacijo
    C->>WS: GetCurrentWeatherAsync(lat, lon)
    C->>WS: GetHourlyWeatherAsync(lat, lon)
    C->>WS: GetAirQualityAsync(lat, lon)
    WS->>API: Zahteve za vreme in kakovost zraka
    API-->>WS: Odgovori JSON
    WS-->>C: Podatki za izbrano lokacijo
    C->>JS: Posodobi zemljevid
```

## 5. Vmesnik IWeatherService in podatkovni modeli

Komponenti `Weather` in `WeatherMap` prek vbrizgavanja odvisnosti uporabljata vmesnik `IWeatherService`.
Vse metode sprejmejo zemljepisno širino in dolžino (`double latitude, double longitude`) ter izbirni `CancellationToken` za preklic zahteve.

| Metoda | Rezultat po `await` |
| --- | --- |
| `GetCurrentWeatherAsync` | `CurrentWeather?` |
| `GetHourlyWeatherAsync` | `HourlyWeather?` |
| `GetDailyWeatherAsync` | `DailyWeather?` |
| `GetWeatherForecastAsync` | `OpenMeteoWeatherResponse?` |
| `GetAirQualityAsync` | `OpenMeteoAirQualityResponse?` |

`GetWeatherForecastAsync` z eno zahtevo pridobi trenutno vreme ter urno in dnevno napoved.
Stran `Weather` uporabi ta odgovor za dnevne kartice in prikaz po urah. Izbira dneva ne sproži nove zahteve.
Razred `WeatherService` implementira vmesnik in pridobi podatke prek Open-Meteo Forecast API in Air Quality API.
`WeatherCodeService` pretvori vremenske kode v besedilne opise.

## 6. Dostop in testi

ASP.NET Core Identity upravlja uporabniške račune. Vsak uporabnik vidi samo svoje priljubljene lokacije.
Stran `/admin` je dostopna samo uporabnikom z vlogo `Administrator`.
Navodila za zagon testov so v [README](../README.md).
