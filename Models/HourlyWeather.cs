using System.Text.Json.Serialization;

namespace WeatherApp.Models;

/*Razred predstavlja celoten JSON-objekt hourly, posamezni indeksi seznamov pa predstavljajo isto uro napovedi. Vsak indeks omogoča dostop do vremenske
napovedi za določen časovni trenutek*/
public class HourlyWeather
{
    [JsonPropertyName("precipitation_probability")]
    public List<int> PrecipitationProbability { get; set; } = [];

    [JsonPropertyName("time")]
    public List<DateTime>? Time { get; set; }

    [JsonPropertyName("temperature_2m")]
    public List<double>? Temperature { get; set; }

    [JsonPropertyName("apparent_temperature")]
    public List<double>? ApparentTemperature { get; set; }

    [JsonPropertyName("relative_humidity_2m")]
    public List<int>? RelativeHumidity { get; set; }

    [JsonPropertyName("weather_code")]
    public List<int>? WeatherCode { get; set; }

    [JsonPropertyName("wind_speed_10m")]
    public List<double>? WindSpeed { get; set; }
    public List<string> WeatherDescription { get; set; } = new List<string>();
}