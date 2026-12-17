//omogoča zapis decimalnih števil v obliki, ki jo pričakuje API (decimalna pika).
using System.Globalization;
//omogoča uporabo podatkovnih modelov ustvarjenih v WeatherApp.Models
using WeatherApp.Models;

namespace WeatherApp.Services;

public class WeatherService : IWeatherService
{
    /*Zasebni polji, v katerih sta shranjeni referenci na objekta HttpClient. Ključna beseda readonly pomeni, da lahko poljema vrednosti priredimo ob
    deklaraciji ali v konstruktorju, kasneje pa ne več.*/
    private readonly HttpClient _weatherHttpClient;
    private readonly HttpClient _airQualityHttpClient;
    private readonly WeatherCodeService _weatherCodeService;

    public WeatherService(IHttpClientFactory httpClientFactory, WeatherCodeService weatherCodeService)
    {
        _weatherHttpClient = httpClientFactory.CreateClient("WeatherApi");
        _airQualityHttpClient = httpClientFactory.CreateClient("AirQualityApi");
        _weatherCodeService = weatherCodeService;
    }

    private const string Current = "&current=temperature_2m,apparent_temperature,relative_humidity_2m,weather_code,wind_speed_10m";
    private const string Hourly = "&hourly=temperature_2m,apparent_temperature,relative_humidity_2m,weather_code,wind_speed_10m,precipitation_probability";
    private const string Daily = "&daily=temperature_2m_max,temperature_2m_min,apparent_temperature_max,apparent_temperature_min,weather_code,wind_speed_10m_max,precipitation_probability_max";

    /*Sprejme geografsko širino & dolžino lokacije, sestavi URL-zahtevo za Open-Meteo API,
    pošlje HTTP-zahtevo, prejeti JSON-odgovor pretvori v objekt OpenMeteoWeatherResponse,
    vrne objekt CurrentWeather.*/
    // Pridobi trenutne vremenske podatke za določeno lokacijo (geografsko širino in dolžino) iz Open-Meteo Weather API-ja.
    public async Task<CurrentWeather?> GetCurrentWeatherAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        //Pridobimo odgovor API-ja in ga deserializiramo v OpenMeteoWeatherResponse
        var response = await RequestAsync(latitude, longitude, Current, cancellationToken);
        return DescribeCurrent(response);
    }

    private CurrentWeather? DescribeCurrent(OpenMeteoWeatherResponse? response)
    {
        /*Če je response enak null: operator ?. prepreči dostop do lastnosti Current. Celoten izraz response?.Current v tem primeru vrne null.
        Če response ni null: dostopa se do njegove lastnosti Current.
        - Če je Current enak null, izraz vrne null.
        - Če Current ni null, izraz vrne referenco na objekt CurrentWeather.
        Nato operator is null preveri, ali je rezultat izraza enak null.*/
        if (response?.Current is null)//Če trenutni vremenski podatki niso na voljo, potem vrnemo null
        {
            return null;
        }

        response.Current.WeatherDescription =
            _weatherCodeService.GetDescription(response.Current.WeatherCode);

        //Vrnemo objekt CurrentWeather, ki poleg prvotnih vremenskih podatkov vsebuje tudi besedilni opis.
        return response.Current;
    }
    /*async omogoča asinhrono izvajanje metode. Task<CurrentWeather?> označuje, da metoda
    asinhrono vrne objekt CurrentWeather ali null. GetFromJsonAsync pošlje zahtevo &
    JSON-odgovor pretvori v določen podatkovni tip. await počaka na zaključek asinhrone
    operacije, ne da bi medtem blokiral izvajanje niti. response?.Current vrne lastnost
    Current, če objekt response ni null; sicer vrne null.*/

    //Pridobi urne vremenske podatke za določeno lokacijo (geografsko širino in dolžino) iz Open-Meteo API-ja.
    public async Task<HourlyWeather?> GetHourlyWeatherAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        var response = await RequestAsync(latitude, longitude, Hourly, cancellationToken);
        return DescribeHourly(response);
    }

    private HourlyWeather? DescribeHourly(OpenMeteoWeatherResponse? response)
    {
        var responseHourly = response?.Hourly;
        //Preveri, ali je odgovor API-ja oziroma njegova lastnost Hourly enaka null
        if (responseHourly is null)
        {
            return null;
        }

        //Ker je WeatherCode definiran kot List<int>?, preverimo, ali seznam obstaja, preden začnemo dostopati do njegovih elementov.
        if (responseHourly.WeatherCode is not null)
        {
            //Za vsak element seznama WeatherCode ustvari ustrezen besedilni opis in rezultat shrani v seznam WeatherDescription
            foreach (var weatherCode in responseHourly.WeatherCode)
            {
                responseHourly.WeatherDescription.Add(_weatherCodeService.GetDescription(weatherCode));
            }
        }

        return responseHourly;
    }

    //Pridobi dnevne vremenske podatke za določeno lokacijo (geografsko širino in dolžino) iz Open-Meteo API-ja.
    public async Task<DailyWeather?> GetDailyWeatherAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        var response = await RequestAsync(latitude, longitude, Daily, cancellationToken);
        return DescribeDaily(response);
    }

    private DailyWeather? DescribeDaily(OpenMeteoWeatherResponse? response)
    {
        //Pridobi objekt Daily iz odgovora API-ja
        var responseDaily = response?.Daily;

        //Preveri, ali objekt Daily obstaja
        if (responseDaily is null)
        {
            return null;
        }

        //Pridobi seznam vremenskih kod
        var weatherCodes = responseDaily.WeatherCode;

        //Preveri, ali seznam vremenskih kod obstaja
        if (weatherCodes is not null)
        {
            //Za vsak element seznama WeatherCode ustvari ustrezen besedilni opis & ga shrani v seznam WeatherDescription
            foreach (var weatherCode in weatherCodes)
            {
                responseDaily.WeatherDescription.Add(_weatherCodeService.GetDescription(weatherCode));
            }
        }

        return responseDaily;
    }

    public async Task<OpenMeteoWeatherResponse?> GetWeatherForecastAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default)
    {
        var response = await RequestAsync(latitude, longitude, Current + Hourly + Daily, cancellationToken);
        DescribeCurrent(response);
        DescribeHourly(response);
        DescribeDaily(response);
        return response;
    }

    private Task<OpenMeteoWeatherResponse?> RequestAsync(double latitude, double longitude, string fields, CancellationToken cancellationToken)
    {
        var url = FormattableString.Invariant($"forecast?latitude={latitude}&longitude={longitude}{fields}&timezone=auto");
        return _weatherHttpClient.GetFromJsonAsync<OpenMeteoWeatherResponse>(url, cancellationToken);
    }

    public async Task<OpenMeteoAirQualityResponse?> GetAirQualityAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default)
    {
        string requestUri =
            $"air-quality?latitude={latitude.ToString(CultureInfo.InvariantCulture)}" +
            $"&longitude={longitude.ToString(CultureInfo.InvariantCulture)}" +
            "&current=european_aqi,us_aqi,pm10,pm2_5,carbon_monoxide,nitrogen_dioxide,sulphur_dioxide,ozone" +
            "&hourly=european_aqi,pm10,pm2_5,nitrogen_dioxide,ozone" +
            "&timezone=auto";

        return await _airQualityHttpClient.GetFromJsonAsync<OpenMeteoAirQualityResponse>(requestUri, cancellationToken);
    }
}
