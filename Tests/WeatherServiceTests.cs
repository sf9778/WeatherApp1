using System.Globalization;
using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Primitives;
using WeatherApp.Services;
using Xunit;

namespace WeatherApp.Tests;

public class WeatherServiceTests
{
    [Fact]
    public async Task WeatherUsesInvariantCoordinatesAndMapsDescriptions()
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("sl-SI");
            var responses = new Responses("""
                {"current":{"temperature_2m":6.5,"weather_code":3},
                 "hourly":{"weather_code":[0,3]},"daily":{"temperature_2m_max":[8.5]}}
                """);
            var service = new WeatherService(responses, new());
            var current = await service.GetCurrentWeatherAsync(46.25, -14.5);
            const string fields = "temperature_2m,apparent_temperature,relative_humidity_2m,weather_code,wind_speed_10m";
            responses.CheckFields("current", fields);
            Assert.Equal(6.5, current?.Temperature);
            Assert.Equal("Oblačno", current?.WeatherDescription);
            var hourly = await service.GetHourlyWeatherAsync(46.25, -14.5);
            responses.CheckFields("hourly", fields + ",precipitation_probability");
            Assert.Equal(new[] { "Jasno", "Oblačno" }, hourly?.WeatherDescription);
            var daily = await service.GetDailyWeatherAsync(46.25, -14.5);
            responses.CheckFields("daily", "temperature_2m_max,temperature_2m_min,apparent_temperature_max,apparent_temperature_min,weather_code,wind_speed_10m_max,precipitation_probability_max");
            Assert.Equal(8.5, Assert.Single(daily!.MaxTemperature!));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public async Task CombinedForecastReturnsAllPeriodsAndSupportsCancellation()
    {
        var responses = new Responses("""
            {"current":{"weather_code":0},"hourly":{"precipitation_probability":[30]},
             "daily":{"precipitation_probability_max":[70],"weather_code":[3]}}
            """);
        IWeatherService service = new WeatherService(responses, new());
        var result = await service.GetWeatherForecastAsync(46.25, -14.5);
        responses.CheckFields("current", "temperature_2m,apparent_temperature,relative_humidity_2m,weather_code,wind_speed_10m");
        responses.CheckFields("hourly", "temperature_2m,apparent_temperature,relative_humidity_2m,weather_code,wind_speed_10m,precipitation_probability");
        responses.CheckFields("daily", "temperature_2m_max,temperature_2m_min,apparent_temperature_max,apparent_temperature_min,weather_code,wind_speed_10m_max,precipitation_probability_max");
        Assert.Equal("Jasno", result?.Current?.WeatherDescription);
        Assert.Equal(30, Assert.Single(result!.Hourly!.PrecipitationProbability));
        Assert.Equal(70, Assert.Single(result.Daily!.PrecipitationProbabilityMax));
        Assert.Equal("Oblačno", Assert.Single(result.Daily.WeatherDescription));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            service.GetWeatherForecastAsync(46.25, -14.5, new CancellationToken(true)));
    }

    [Fact]
    public async Task AirQualityUsesSeparateClient()
    {
        var responses = new Responses("""{"current":{"european_aqi":24}}""", air: true);
        var service = new WeatherService(responses, new());
        var result = await service.GetAirQualityAsync(46.25, -14.5);
        responses.CheckFields("current", "european_aqi,us_aqi,pm10,pm2_5,carbon_monoxide,nitrogen_dioxide,sulphur_dioxide,ozone");
        responses.CheckFields("hourly", "european_aqi,pm10,pm2_5,nitrogen_dioxide,ozone");
        Assert.Equal(24, result?.Current?.EuropeanAqi);
    }

    [Fact]
    public async Task MissingDataAndHttpFailuresStayDistinct()
    {
        var empty = new WeatherService(new Responses("{}"), new());
        Assert.Null(await empty.GetCurrentWeatherAsync(46.25, -14.5));
        Assert.Null(await empty.GetHourlyWeatherAsync(46.25, -14.5));
        Assert.Null(await empty.GetDailyWeatherAsync(46.25, -14.5));
        var failure = new WeatherService(new Responses("{}", HttpStatusCode.BadRequest), new());
        await Assert.ThrowsAsync<HttpRequestException>(() => failure.GetDailyWeatherAsync(46.25, -14.5));
    }

    [Fact]
    public async Task MalformedJsonRaisesJsonException()
    {
        var service = new WeatherService(new Responses("{"), new());
        await Assert.ThrowsAnyAsync<JsonException>(() => service.GetDailyWeatherAsync(46.25, -14.5));
    }

    private sealed class Responses(string json, HttpStatusCode status = HttpStatusCode.OK, bool air = false)
        : HttpMessageHandler, IHttpClientFactory
    {
        private Dictionary<string, StringValues> parameters = [];

        public void CheckFields(string group, string fields)
        {
            Assert.Equal(fields.Split(',').Order(), parameters[group].ToString().Split(',').Order());
            if (air || group != "current")
                Assert.Equal("auto", parameters["timezone"].ToString());
        }

        public HttpClient CreateClient(string name) =>
            new(this, false) { BaseAddress = new Uri($"https://{name}.example/") };

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            var uri = request.RequestUri!;
            Assert.Equal(air ? "/air-quality" : "/forecast", uri.AbsolutePath);
            Assert.Equal(air ? "airqualityapi.example" : "weatherapi.example", uri.Host);
            parameters = QueryHelpers.ParseQuery(uri.Query);
            Assert.Equal("46.25", parameters["latitude"].ToString());
            Assert.Equal("-14.5", parameters["longitude"].ToString());
            return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(json) });
        }
    }
}
