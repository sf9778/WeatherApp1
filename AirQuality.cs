using System.Text.Json.Serialization;

namespace WeatherApp.Models;

/*Razred predstavlja strukturo notranjega JSON-objekta 'current', ki vsebuje podatke o kakovosti zraka, ki jih vrne Open-Meteo API. Vključuje meritve
PM10, ogljikovega monoksida, dušikovega dioksida, žveplovega dioksida, ozona & evropski indeks kakovosti zraka (European AQI). Njegove lastnosti
predstavljajo posamezne meritve & njihove vrednosti.*/
public class AirQuality
{
    [JsonPropertyName("pm10")]
    public double? PM10 { get; set; }

    [JsonPropertyName("nitrogen_dioxide")]
    public double? NitrogenDioxide { get; set; }

    [JsonPropertyName("ozone")]
    public double? Ozone { get; set; }

    [JsonPropertyName("european_aqi")]
    public int? EuropeanAQI { get; set; }

    [JsonPropertyName("carbon_monoxide")]
    public double? CarbonMonoxide { get; set; }

    [JsonPropertyName("sulphur_dioxide")]
    public double? SulphurDioxide { get; set; }
}