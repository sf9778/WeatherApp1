using Bunit;
using System.Security.Claims;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using WeatherApp.Components.Pages;
using WeatherApp.Data;
using WeatherApp.Services;
using WeatherApp.Components;
using WeatherApp.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace WeatherApp.Tests;

public class ComponentTests : BunitContext
{
    private sealed class WeatherResults : HttpMessageHandler
    {
        private readonly Queue<string> results = new([
            """{"daily":{}}""", """{"current":{}}""",
            """
            {"daily":{"time":["2026-01-01"],"temperature_2m_min":[2],"temperature_2m_max":[6]},
             "hourly":{"time":["2026-01-01T23:00","2026-01-02T00:00"],"temperature_2m":[4,8],"precipitation_probability":[35,90]}}
            """,
            """{"current":{"european_aqi":25}}"""
        ]);

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) =>
            Task.FromResult(new HttpResponseMessage { Content = new StringContent(results.Dequeue()) });
    }

    internal static async Task CheckStatisticsAsync(WeatherData data, string id, ApplicationDbContext db)
    {
        await using var context = new BunitContext();
        context.Services.AddSingleton(data);
        var responses = new WeatherResults();
        foreach (var name in new[] { "WeatherApi", "AirQualityApi" })
            context.Services.AddHttpClient(name, c => c.BaseAddress = new Uri("https://test.invalid/"))
                .ConfigurePrimaryHttpMessageHandler(() => responses);
        context.Services.AddScoped<WeatherCodeService>();
        context.Services.AddScoped<IWeatherService, WeatherService>();
        var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, id)], "test"));
        var state = Task.FromResult(new AuthenticationState(user));
        var view = context.Render<CascadingValue<Task<AuthenticationState>>>(p =>
            p.Add(x => x.Value, state).AddChildContent<Weather>());
        void Request(string button, string result)
        {
            view.WaitForState(() => view.FindAll("fieldset:not([disabled])").Count == 1, TimeSpan.FromSeconds(10));
            view.FindAll("button").Single(b => b.TextContent == button).Click();
            view.WaitForState(() => view.Markup.Contains(result) &&
                view.FindAll("fieldset:not([disabled])").Count == 1, TimeSpan.FromSeconds(10));
        }
        Request("Show forecast", "No forecast");
        Request("Show air quality", "No air quality");
        Assert.Equal(0, await db.Usage.SumAsync(x => x.Requests + x.AirQualityRequests));
        Request("Show forecast", "Forecast for");
        view.Find(".forecast-card").Click();
        var hour = Assert.Single(view.FindAll(".hourly-row"));
        Assert.Contains("23:00", hour.TextContent);
        Assert.Contains("35%", hour.TextContent);
        view.Find(".back-link").Click();
        Assert.Single(view.FindAll(".forecast-card"));
        Request("Show air quality", "European Air Quality Index");
        var totals = await db.Usage.AsNoTracking().SingleAsync();
        Assert.Equal(1, totals.Requests);
        Assert.Equal(1, totals.AirQualityRequests);
        Assert.Equal(1, totals.ActiveUsers);
    }

    internal static async Task CheckCorrectedCoordinatesAsync(WeatherData data, string id)
    {
        await using var context = new BunitContext();
        context.Services.AddSingleton(data);
        context.Services.AddHttpClient();
        context.Services.AddScoped<WeatherCodeService>();
        context.Services.AddScoped<IWeatherService, WeatherService>();
        var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, id)], "test"));
        var state = Task.FromResult(new AuthenticationState(user));
        var view = context.Render<CascadingValue<Task<AuthenticationState>>>(p =>
            p.Add(x => x.Value, state).AddChildContent<Weather>());
        view.WaitForState(() => view.FindAll("fieldset:not([disabled])").Count == 1, TimeSpan.FromSeconds(10));
        view.Find("input").Change("95");
        view.FindAll("button")[1].Click();
        Assert.Contains("Enter a latitude", view.Markup);
        view.Find("input").Change("46");
        view.Find("#favorite-name").Change("  Home  ");
        view.FindAll("button")[1].Click();
        view.WaitForState(() => view.FindAll("fieldset:not([disabled]) .btn-link").Count == 1, TimeSpan.FromSeconds(10));
        Assert.DoesNotContain("Enter a latitude", view.Markup);
        Assert.Equal(46m, Assert.Single(await data.ListAsync(id)).Latitude);
        Assert.Equal($"Home (46, {14.5058m})", view.Find(".btn-link").TextContent.Trim());
        view.Find("#favorite-name").Change("Office");
        view.FindAll("button")[1].Click();
        view.WaitForAssertion(() => Assert.Contains("Office", view.Find(".btn-link").TextContent), TimeSpan.FromSeconds(10));
        Assert.Equal("Office", Assert.Single(await data.ListAsync(id)).Name);
        view.FindAll("button").Single(b => b.TextContent == "Remove").Click();
        view.WaitForAssertion(() => Assert.DoesNotContain("Remove", view.Markup), TimeSpan.FromSeconds(10));
        Assert.DoesNotContain("Favorite saved", view.Markup);
    }

    [Fact]
    public void ForecastShowsOnlyCompleteDays()
    {
        var daily = new DailyWeather
        {
            Time = [new(2026, 1, 1), new(2026, 1, 2)],
            MinTemperature = [-2, 1],
            MaxTemperature = [5]
        };
        var view = Render<Forecast>(p => p.Add(x => x.Daily, daily));
        var card = Assert.Single(view.FindAll(".forecast-card"));
        Assert.Equal("2026-01-01", card.QuerySelector("time")!.GetAttribute("datetime"));
        Assert.Contains("-2°", card.TextContent);
        Assert.Contains("5°", card.TextContent);
    }

    [Fact]
    public void MissingForecastShowsMessage()
    {
        var view = Render<Forecast>();
        Assert.Contains("No daily forecast", view.Markup);
    }
}
