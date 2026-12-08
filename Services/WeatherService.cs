//omogoča zapis decimalnih števil v obliki, ki jo pričakuje API (decimalna pika).
using System.Globalization;
//omogoča uporabo podatkovnih modelov ustvarjenih v WeatherApp.Models
using WeatherApp.Models;

namespace WeatherApp.Services;

public class WeatherService
{
    /*zasebno polje, v katerem bo shranjena referenca na objekt HttpClient. Ključna beseda
     readonly pomeni, da lah temu polju vrednost priredimo ob deklaraciji ali v konstruktorju,
     kasneje pa ne več.*/
    private readonly HttpClient _weatherHttpClient;
    private readonly HttpClient _airQualityHttpClient;

    public WeatherService(IHttpClientFactory httpClientFactory)
    {
        _weatherHttpClient = httpClientFactory.CreateClient("WeatherApi");
        _airQualityHttpClient = httpClientFactory.CreateClient("AirQualityApi");
    }

    /*Sprejme geografsko širino & dolžino lokacije, sestavi URL-zahtevo za Open-Meteo API,
    pošlje HTTP-zahtevo, prejeti JSON-odgovor pretvori v objekt OpenMeteoWeatherResponse,
    vrne objekt CurrentWeather.*/
    public async Task<CurrentWeather?> GetCurrentWeatherAsync(double latitude, double longitude)
    {
        string requestUri =
            $"forecast?latitude={latitude.ToString(CultureInfo.InvariantCulture)}" +
            $"&longitude={longitude.ToString(CultureInfo.InvariantCulture)}" +
            "&current=temperature_2m,apparent_temperature,relative_humidity_2m,weather_code,wind_speed_10m";

        var response = await _weatherHttpClient.GetFromJsonAsync<OpenMeteoWeatherResponse>(requestUri);

        return response?.Current;
    }
    /*async omogoča asinhrono izvajanje metode. Task<CurrentWeather?> označuje, da metoda
    asinhrono vrne objekt CurrentWeather ali null. GetFromJsonAsync pošlje zahtevo &
    JSON-odgovor pretvori v določen podatkovni tip. await počaka na zaključek asinhrone
    operacije, ne da bi medtem blokiral izvajanje niti. response?.Current vrne lastnost
    Current, če objekt response ni null; sicer vrne null.*/

    //Pridobi urne vremenske podatke za določeno lokacijo (geografsko širino in dolžino) iz Open-Meteo API-ja.
    public async Task<HourlyWeather?> GetHourlyWeatherAsync(double latitude, double longitude)
    {
        string requestUri =
            $"forecast?latitude={latitude.ToString(CultureInfo.InvariantCulture)}" +
            $"&longitude={longitude.ToString(CultureInfo.InvariantCulture)}" +
            "&hourly=temperature_2m,apparent_temperature,relative_humidity_2m,weather_code,wind_speed_10m" +
            "&timezone=auto";

        var response = await _weatherHttpClient.GetFromJsonAsync<OpenMeteoWeatherResponse>(requestUri);

        return response?.Hourly;
    }

    //Pridobi dnevne vremenske podatke za določeno lokacijo (geografsko širino in dolžino) iz Open-Meteo API-ja.
    public async Task<DailyWeather?> GetDailyWeatherAsync(double latitude, double longitude)
    {
        string requestUri =
            $"forecast?latitude={latitude.ToString(CultureInfo.InvariantCulture)}" +
            $"&longitude={longitude.ToString(CultureInfo.InvariantCulture)}" +
            "&daily=temperature_2m_max,temperature_2m_min,apparent_temperature_max,apparent_temperature_min,weather_code,wind_speed_10m_max" +
            "&timezone=auto";

        var response = await _weatherHttpClient.GetFromJsonAsync<OpenMeteoWeatherResponse>(requestUri);

        return response?.Daily;
    }

    //Pridobi podatke o kakovosti zraka za določeno lokacijo (geografsko širino in dolžino) iz Open-Meteo API-ja.
    public async Task<AirQualityResponse?> GetAirQualityAsync(double latitude, double longitude)
    {
        string requestUri =
            $"air-quality?latitude={latitude.ToString(CultureInfo.InvariantCulture)}" +
            $"&longitude={longitude.ToString(CultureInfo.InvariantCulture)}" +
            "&current=pm10,carbon_monoxide,nitrogen_dioxide,sulphur_dioxide,ozone,european_aqi" +
            "&timezone=auto";

        var response = await _airQualityHttpClient.GetFromJsonAsync<AirQualityResponse>(requestUri);

        return response;
    }
}