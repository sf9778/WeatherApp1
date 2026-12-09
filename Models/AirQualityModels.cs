using System.Text.Json.Serialization;

namespace WeatherApp.Models;

/// <summary>
/// Predstavlja celoten odgovor Open-Meteo Air Quality API-ja.
/// </summary>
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

/// <summary>
/// Trenutni podatki o kakovosti zraka (objekt current znotraj Air Quality API odgovora).
/// </summary>
public class CurrentAirQuality
{
    [JsonPropertyName("european_aqi")]
    public int? EuropeanAqi { get; set; }

    [JsonPropertyName("us_aqi")]
    public int? UsAqi { get; set; }

    [JsonPropertyName("pm10")]
    public double? Pm10 { get; set; }

    [JsonPropertyName("pm2_5")]
    public double? Pm2_5 { get; set; }

    [JsonPropertyName("carbon_monoxide")]
    public double? CarbonMonoxide { get; set; }

    [JsonPropertyName("nitrogen_dioxide")]
    public double? NitrogenDioxide { get; set; }

    [JsonPropertyName("sulphur_dioxide")]
    public double? SulphurDioxide { get; set; }

    [JsonPropertyName("ozone")]
    public double? Ozone { get; set; }
}

/// <summary>
/// Urni podatki o kakovosti zraka (objekt hourly znotraj Air Quality API odgovora).
/// </summary>
public class HourlyAirQuality
{
    [JsonPropertyName("time")]
    public List<string> Time { get; set; } = [];

    [JsonPropertyName("european_aqi")]
    public List<int?> EuropeanAqi { get; set; } = [];

    [JsonPropertyName("pm10")]
    public List<double?> Pm10 { get; set; } = [];

    [JsonPropertyName("pm2_5")]
    public List<double?> Pm2_5 { get; set; } = [];

    [JsonPropertyName("nitrogen_dioxide")]
    public List<double?> NitrogenDioxide { get; set; } = [];

    [JsonPropertyName("ozone")]
    public List<double?> Ozone { get; set; } = [];
}
