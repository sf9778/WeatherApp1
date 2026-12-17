using System.Text.Json.Serialization;

namespace WeatherApp.Models;
/*Razred predstavlja JSON-objekt daily, posamezni indeksi seznamov pa predstavljajo isti dan napovedi. Posamezni indeksi vseh seznamov omogočajo dostop
do podatkov za isti dan vremenske napovedi.*/
public class DailyWeather
{
    [JsonPropertyName("precipitation_probability_max")]
    public List<int> PrecipitationProbabilityMax { get; set; } = [];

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
    public List<int>? WeatherCode { get; set; }//Nullable, ker je odvisen od podatkov, ki jih vrne API.

    [JsonPropertyName("wind_speed_10m_max")]
    public List<double>? MaxWindSpeed { get; set; }
    public List<string> WeatherDescription { get; set; } = new List<string>();//Ni nullable, ker seznam ustvari aplikacija sama in vanj dodaja besedilne opise
}