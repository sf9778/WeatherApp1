# Weather app project - APVN

Created for FRI TPO.

Chapters:
1. [General overview](#general-overview)
2. [Contributors](#contributors)
3. [References](#references)

## General overview

A web application that shows weather forecasts as text and on an interactive map.

### Features

- Weather forecast for any location that the user selects
- Hourly forecast data
- Air quality data
- Interactive map display with [Leaflet](https://leafletjs.com/)
- User accounts with login
- Favorite places

### Data sources

The app gets its data from [Open-Meteo](https://open-meteo.com/):

- **Forecast API** supplies the weather data.
- **Air Quality API** supplies the air quality data.

### Storage

A database stores user accounts, favorite places, and usage statistics.

## Contributors

- rc8901 - README upkeep, database and database accessories

## References

- [Project proposal](docs/proposal.md)
- [Architecture](docs/architecture.md)
