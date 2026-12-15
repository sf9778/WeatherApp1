//Datoteka predstavlja vstopno točko aplikacije in konfiguracijo storitev, ki jih bo aplikacija uporabljala.

using WeatherApp.Models;
using Microsoft.AspNetCore.Identity;

//uvozi imenski prostor, v katerem je definirana komponenta App.
using WeatherApp.Components;
//uvozi imenski prostor, v katerem je definirana komponenta WeatherApp.
using WeatherApp.Services;

//ustvari objekt, ki omogoča konfiguriranje aplikacije in njenih storitev.
var builder = WebApplication.CreateBuilder(args);

/*Registracija storitve (osnovne komponente ASP.NET Core Identity za upravljanje uporabnikov tipa ApplicationUser), ki je potrebna za upravljanje
uporabniških računov & preverjanje pristnosti uporabnikov.*/
/*builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.User.RequireUniqueEmail = true;//Zahteva unikatnih e-poštnih naslovov uporabnikov
});*/

// Registracija storitev za preverjanje pristnosti s piškotki Identity.
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();

// Registracija storitev za avtorizacijo.
builder.Services.AddAuthorization();

// Omogočanje posredovanja stanja preverjanja pristnosti komponentam Blazor.
builder.Services.AddCascadingAuthenticationState();

//Registracija razreda WeatherService kot tipiziranega odjemalca z uporabo HttpClientFactory.
/*builder.Services.AddHttpClient<WeatherService>(client =>
{
    določitev osnovnega naslova, ki ga bo uporabljal objekt HttpClient, ki bo posredovan
    konstruktorju storitve WeatherService
    client.BaseAddress = new Uri("https://api.open-meteo.com/v1/");
});*/

/*Registracija & konfiguracija poimenovanih odjemalcev z uporabo HttpClientFactory. Z njima identificiramo posamezni konfiguraciji, ki ju registriramo
prek IHttpClientFactory.*/
builder.Services.AddHttpClient("WeatherApi", client =>
    {
        client.BaseAddress = new Uri("https://api.open-meteo.com/v1/");
    });

    builder.Services.AddHttpClient("AirQualityApi", client =>
    {
        client.BaseAddress = new Uri("https://air-quality-api.open-meteo.com/v1/");
    });

builder.Services.AddHttpClient<GeocodingService>(client =>
{
    client.BaseAddress = new Uri("https://geocoding-api.open-meteo.com/v1/");
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddScoped<WeatherService>();
builder.Services.AddScoped<WeatherCodeService>();
builder.Services.AddScoped<WeatherAlertService>();

// Add services to the container.
builder.Services.AddRazorComponents()//registrira storitve, potrebne za uporabo Razor komponent.
    .AddInteractiveServerComponents();//doda podporo za interaktivno izvajanje komponent na strežniku.

//iz konfiguracije ustvari objekt spletne aplikacije.
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())//konfigurira obravnavo napak in HSTS (HTTP Strict Transport Security) za okolja, ki niso razvojna.
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);//konfiguriranje obravnavo nepričakovanih izjem (exceptions) oziroma napak, ki nastanejo med izvajanjem aplikacije
    // The default HSTS value - 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
//konfigurira obravnavo odgovorov s statusnimi kodami HTTP.
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
//preusmerja zahteve HTTP na HTTPS.
app.UseHttpsRedirection();
// Preverjanje pristnosti uporabnika.
app.UseAuthentication();

// Preverjanje dovoljenj za dostop do aplikacijskih virov.
app.UseAuthorization();

//omogoči uporabo zaščite pred napadi CSRF.
app.UseAntiforgery();

app.MapStaticAssets();//registrira preslikavo statičnih datotek.
app.MapRazorComponents<App>()//določi korensko Razor komponento aplikacije.
    .AddInteractiveServerRenderMode();//omogoči uporabo načina upodabljanja Interactive Server.

app.MapGet("/test-weather", async (WeatherService weatherService) =>
{
    var currentWeather = await weatherService.GetCurrentWeatherAsync(83.53, 13.419);

    return currentWeather is null
        ? Results.NotFound()
        : Results.Ok(currentWeather);
});

app.MapGet("/test-hourly-weather", async (WeatherService weatherService) =>
{
    var hourlyWeather = await weatherService.GetHourlyWeatherAsync(83.53, 13.419);

    return hourlyWeather is null
        ? Results.NotFound()
        : Results.Ok(hourlyWeather);
});

app.MapGet("/test-daily-weather", async (WeatherService weatherService) =>
{
    var dailyWeather = await weatherService.GetDailyWeatherAsync(83.53, 13.419);

    return dailyWeather is null
        ? Results.NotFound()
        : Results.Ok(dailyWeather);
});

app.MapGet("/test-air-quality", async (WeatherService weatherService) =>
{
    var airQuality = await weatherService.GetAirQualityAsync(83.53, 13.419);

    return airQuality is null
        ? Results.NotFound()
        : Results.Ok(airQuality);
});

app.MapGet("/test-weather-alerts", async (WeatherService weatherService, WeatherAlertService weatherAlertService) =>
{
    var hourlyWeather = await weatherService.GetHourlyWeatherAsync(83.53, 13.419);

    if (hourlyWeather is null)
    {
        return Results.NotFound();
    }

    var alerts = weatherAlertService.GetAlerts(hourlyWeather);

    return Results.Ok(alerts);
});

app.Run();//zažene spletno aplikacijo.
