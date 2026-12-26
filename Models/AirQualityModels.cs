using System.Text.Json.Serialization;

namespace WeatherApp.Models;

/// Predstavlja celoten odgovor Open-Meteo Air Quality API-ja.
public class OpenMeteoAirQualityResponse
{
    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }

    [JsonPropertyName("timezone")]
    public string? Timezone { get; set; }

    [JsonPropertyName("current")]
    public CurrentAirQuality? Current { get; set; }

    [JsonPropertyName("hourly")]
    public HourlyAirQuality? Hourly { get; set; }
}

/// Trenutni podatki o kakovosti zraka (objekt current znotraj Air Quality API odgovora).
public class CurrentAirQuality
{
    [JsonPropertyName("european_aqi")]
    public int? EuropeanAqi { get; set; }

    [JsonPropertyName("pm10")]
    public double? Pm10 { get; set; }

    [JsonPropertyName("ozone")]
    public double? Ozone { get; set; }
}

/// Urni podatki o kakovosti zraka (objekt hourly znotraj Air Quality API odgovora).
public class HourlyAirQuality
{
    [JsonPropertyName("time")]
    public List<string> Time { get; set; } = [];

    [JsonPropertyName("european_aqi")]
    public List<int?> EuropeanAqi { get; set; } = [];

    [JsonPropertyName("pm10")]
    public List<double?> Pm10 { get; set; } = [];

    [JsonPropertyName("ozone")]
    public List<double?> Ozone { get; set; } = [];
}