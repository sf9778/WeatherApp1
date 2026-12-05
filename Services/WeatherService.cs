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
    private readonly HttpClient _httpClient;

    public WeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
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

        var response = await _httpClient.GetFromJsonAsync<OpenMeteoWeatherResponse>(requestUri);

        return response?.Current;
    }
    /*async omogoča asinhrono izvajanje metode. Task<CurrentWeather?> označuje, da metoda
    asinhrono vrne objekt CurrentWeather ali null. GetFromJsonAsync pošlje zahtevo &
    JSON-odgovor pretvori v določen podatkovni tip. await počaka na zaključek asinhrone
    operacije, ne da bi medtem blokiral izvajanje niti. response?.Current vrne lastnost
    Current, če objekt response ni null; sicer vrne null.*/
}