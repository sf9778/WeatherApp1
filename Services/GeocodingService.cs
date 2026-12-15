using System.Text.Json;
using WeatherApp.Models;

namespace WeatherApp.Services;

/// <summary>
/// Storitev za iskanje mest in lokacij prek Open-Meteo Geocoding API-ja.
/// </summary>
public class GeocodingService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<GeocodingService> _logger;

    public GeocodingService(HttpClient httpClient, ILogger<GeocodingService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<IReadOnlyList<LocationSearchResult>> SearchLocationsAsync(
        string query,
        int count = 6,
        CancellationToken cancellationToken = default)
    {
        string normalized = query.Trim();
        if (normalized.Length < 2)
        {
            return [];
        }

        string requestUri =
            $"search?name={Uri.EscapeDataString(normalized)}&count={count}&language=sl&format=json";

        try
        {
            using HttpResponseMessage response = await _httpClient.GetAsync(requestUri, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Geocoding API je vrnil status {StatusCode}.", (int)response.StatusCode);
                return [];
            }

            var data = await response.Content.ReadFromJsonAsync<GeocodingSearchResponse>(cancellationToken: cancellationToken);
            return data?.Results ?? [];
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogWarning(ex, "Napaka pri iskanju lokacije '{Query}'.", normalized);
            return [];
        }
    }
}
