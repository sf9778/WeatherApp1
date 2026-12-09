using System.Text.Json.Serialization;

namespace WeatherApp.Models;

/*Predstavlja strukturo celotnega JSON odgovora s podatki o trenutni kvaliteti zraka iz Open-Meteo Air Quality API-ja.*/
public class AirQualityResponse
{
    /*JSON lastnost "current" (ki je lastnost zunanjega JSON objekta) se preslika v lastnost "Current", katere podatkovni tip je AirQuality. Vrednost
    JSON-lastnosti current je notranji JSON-objekt. Ta notranji JSON-objekt se deserializira v instanco razreda AirQuality. Referenca na ustvarjeno
    instanco se nato shrani v lastnost Current.*/
    [JsonPropertyName("current")]
    public AirQuality? Current { get; set; }
}