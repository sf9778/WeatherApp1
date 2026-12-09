using System.Text.Json.Serialization;

namespace WeatherApp.Models;

public class OpenMeteoWeatherResponse //Predstavlja celoten odgovor API-ja
{
    /*CurrentWeather - razred, ki določa strukturo podatkov znotraj objekta current.
    Current - predstavlja objekt current znotraj odgovora & se sklicuje na prvi model CurrentWeather,
    ki določa strukturo podatkov znotraj objekta current.
    ? - pomeni, da je vrednost lastnosti Current lah tudi null*/

    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }

    [JsonPropertyName("timezone")]
    public string? Timezone { get; set; }

    /*Pove, da se JSON-objekt current preslika v lastnost Current, katere podatkovni tip je
    CurrentWeather*/
    [JsonPropertyName("current")]
    public CurrentWeather? Current { get; set; }

    [JsonPropertyName("hourly")]
    public HourlyWeather? Hourly { get; set; }

    [JsonPropertyName("daily")]
    public DailyWeather? Daily { get; set; }
}