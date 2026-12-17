using System.Text.Json.Serialization;

namespace WeatherApp.Models;

/// <summary>
/// Odgovor Open-Meteo Geocoding API-ja za iskanje mest in krajev.
/// </summary>
public class GeocodingSearchResponse
{
    [JsonPropertyName("results")]
    public List<LocationSearchResult>? Results { get; set; }
}

/// <summary>
/// Posamezen zadetek iskanja lokacije.
/// </summary>
public class LocationSearchResult
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }

    [JsonPropertyName("country")]
    public string? Country { get; set; }

    [JsonPropertyName("country_code")]
    public string? CountryCode { get; set; }

    [JsonPropertyName("admin1")]
    public string? Admin1 { get; set; }

    public string DisplayName => string.IsNullOrWhiteSpace(Admin1)
        ? (string.IsNullOrWhiteSpace(Country) ? Name : $"{Name}, {Country}")
        : $"{Name}, {Admin1}";
}
