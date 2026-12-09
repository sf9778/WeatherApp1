//omogoča zapis decimalnih števil v obliki, ki jo pričakuje API (decimalna pika).
using System.Globalization;
//omogoča uporabo podatkovnih modelov ustvarjenih v WeatherApp.Models
using WeatherApp.Models;

namespace WeatherApp.Services;

public class WeatherService : IWeatherService
{
    private const string AirQualityBaseUrl = "https://air-quality-api.open-meteo.com/v1/air-quality";

    /*zasebno polje, v katerem bo shranjena referenca na objekt HttpClient. Ključna beseda
     readonly pomeni, da lah temu polju vrednost priredimo ob deklaraciji ali v konstruktorju,
     kasneje pa ne več.*/
    private readonly HttpClient _httpClient;

    public WeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /*Sprejme geografsko širino & dolžino lokacije, sestavi URL-zahtevo za Open-Meteo API,
    pošlje HTTP-zahtevo, prejeti JSON-odgovor pretvori v objekt OpenMeteoWeatherResponse,
    vrne objekt CurrentWeather.*/
    public async Task<CurrentWeather?> GetCurrentWeatherAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default)
    {
        string requestUri =
            $"forecast?latitude={latitude.ToString(CultureInfo.InvariantCulture)}" +
            $"&longitude={longitude.ToString(CultureInfo.InvariantCulture)}" +
            "&current=temperature_2m,apparent_temperature,relative_humidity_2m,weather_code,wind_speed_10m";

        var response = await _httpClient.GetFromJsonAsync<OpenMeteoWeatherResponse>(requestUri, cancellationToken);

        return response?.Current;
    }

    public async Task<OpenMeteoWeatherResponse?> GetWeatherForecastAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default)
    {
        string requestUri =
            $"forecast?latitude={latitude.ToString(CultureInfo.InvariantCulture)}" +
            $"&longitude={longitude.ToString(CultureInfo.InvariantCulture)}" +
            "&current=temperature_2m,apparent_temperature,relative_humidity_2m,weather_code,wind_speed_10m" +
            "&hourly=temperature_2m,relative_humidity_2m,precipitation_probability,weather_code,wind_speed_10m" +
            "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max,wind_speed_10m_max" +
            "&timezone=auto";

        return await _httpClient.GetFromJsonAsync<OpenMeteoWeatherResponse>(requestUri, cancellationToken);
    }

    public async Task<OpenMeteoAirQualityResponse?> GetAirQualityAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default)
    {
        string requestUri =
            $"{AirQualityBaseUrl}?latitude={latitude.ToString(CultureInfo.InvariantCulture)}" +
            $"&longitude={longitude.ToString(CultureInfo.InvariantCulture)}" +
            "&current=european_aqi,us_aqi,pm10,pm2_5,carbon_monoxide,nitrogen_dioxide,sulphur_dioxide,ozone" +
            "&hourly=european_aqi,pm10,pm2_5,nitrogen_dioxide,ozone" +
            "&timezone=auto";

        return await _httpClient.GetFromJsonAsync<OpenMeteoAirQualityResponse>(requestUri, cancellationToken);
    }
    /*async omogoča asinhrono izvajanje metode. Task<CurrentWeather?> označuje, da metoda
    asinhrono vrne objekt CurrentWeather ali null. GetFromJsonAsync pošlje zahtevo &
    JSON-odgovor pretvori v določen podatkovni tip. await počaka na zaključek asinhrone
    operacije, ne da bi medtem blokiral izvajanje niti. response?.Current vrne lastnost
    Current, če objekt response ni null; sicer vrne null.*/
}