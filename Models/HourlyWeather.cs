using System.Text.Json.Serialization;

namespace WeatherApp.Models;

/// <summary>
/// Vsebuje urne vremenske podatke (objekt hourly znotraj odgovora Open-Meteo Forecast API-ja).
/// </summary>
public class HourlyWeather
{
    [JsonPropertyName("time")]
    public List<string> Time { get; set; } = [];

    [JsonPropertyName("temperature_2m")]
    public List<double> Temperature { get; set; } = [];

    [JsonPropertyName("relative_humidity_2m")]
    public List<int> RelativeHumidity { get; set; } = [];

    [JsonPropertyName("precipitation_probability")]
    public List<int> PrecipitationProbability { get; set; } = [];

    [JsonPropertyName("weather_code")]
    public List<int> WeatherCode { get; set; } = [];

    [JsonPropertyName("wind_speed_10m")]
    public List<double> WindSpeed { get; set; } = [];
}
