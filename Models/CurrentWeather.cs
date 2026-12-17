//omogoča uporabo atributa JsonPropertyName
using System.Text.Json.Serialization;

namespace WeatherApp.Models;

public class CurrentWeather//Vsebuje trenutne vremenske podatke & predstavlja objekt current znotraj odgovora API-ja
{
    [JsonPropertyName("temperature_2m")]//določa povezavo med imenom lastnosti v JSON-objektu in imenom lastnosti v C#
    public double Temperature { get; set; }

    [JsonPropertyName("apparent_temperature")]
    public double ApparentTemperature { get; set; }

    [JsonPropertyName("relative_humidity_2m")]
    public int RelativeHumidity { get; set; }

    [JsonPropertyName("weather_code")]
    public int WeatherCode { get; set; }

    [JsonPropertyName("wind_speed_10m")]
    public double WindSpeed { get; set; }
    public string WeatherDescription { get; set; } = string.Empty;
}