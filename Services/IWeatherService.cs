using WeatherApp.Models;

namespace WeatherApp.Services;

/// <summary>
/// Vmesnik za pridobivanje vremenskih podatkov, napovedi in kakovosti zraka.
/// </summary>
public interface IWeatherService
{
    Task<HourlyWeather?> GetHourlyWeatherAsync(double latitude, double longitude, CancellationToken cancellationToken = default);

    Task<DailyWeather?> GetDailyWeatherAsync(double latitude, double longitude, CancellationToken cancellationToken = default);

    /// <summary>
    /// Pridobi trenutne vremenske podatke za podano geografsko širino in dolžino.
    /// </summary>
    Task<CurrentWeather?> GetCurrentWeatherAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Pridobi celotno vremensko napoved (trenutno, urno in dnevno) za podano lokacijo.
    /// </summary>
    Task<OpenMeteoWeatherResponse?> GetWeatherForecastAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Pridobi podatke o kakovosti zraka za podano lokacijo.
    /// </summary>
    Task<OpenMeteoAirQualityResponse?> GetAirQualityAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default);
}
