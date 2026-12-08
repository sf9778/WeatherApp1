using System.Text.Json.Serialization;

namespace WeatherApp.Models;
/*Razred predstavlja JSON-objekt daily, posamezni indeksi seznamov pa predstavljajo isti dan napovedi. Posamezni indeksi vseh seznamov omogočajo dostop
do podatkov za isti dan vremenske napovedi.*/
public class DailyWeather
{
    [JsonPropertyName("time")]
    public List<DateTime>? Time { get; set; }

    [JsonPropertyName("temperature_2m_max")]
    public List<double>? MaxTemperature { get; set; }

    [JsonPropertyName("temperature_2m_min")]
    public List<double>? MinTemperature { get; set; }

    [JsonPropertyName("apparent_temperature_max")]
    public List<double>? MaxApparentTemperature { get; set; }

    [JsonPropertyName("apparent_temperature_min")]
    public List<double>? MinApparentTemperature { get; set; }

    [JsonPropertyName("weather_code")]
    public List<int>? WeatherCode { get; set; }

    [JsonPropertyName("wind_speed_10m_max")]
    public List<double>? MaxWindSpeed { get; set; }
}