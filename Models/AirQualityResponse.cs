using System.Text.Json.Serialization;

namespace WeatherApp.Models;

/*Predstavlja strukturo celotnega JSON odgovora s podatki o trenutni kvaliteti zraka iz Open-Meteo Air Quality API-ja.*/
public class AirQualityResponse
{
    /*JSON-objekt "current" se preslika v lastnost "Current", katere podatkovni tip je AirQuality.*/
    [JsonPropertyName("current")]
    public AirQuality? Current { get; set; }
}