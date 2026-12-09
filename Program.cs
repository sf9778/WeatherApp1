//Datoteka predstavlja vstopno točko aplikacije in konfiguracijo storitev, ki jih bo aplikacija uporabljala.

//uvozi imenski prostor, v katerem je definirana komponenta App.
using WeatherApp.Components;
//uvozi imenski prostor, v katerem je definirana komponenta WeatherApp.
using WeatherApp.Services;

//ustvari objekt, ki omogoča konfiguriranje aplikacije in njenih storitev.
var builder = WebApplication.CreateBuilder(args);

//Registracija razreda WeatherService prek vmesnika IWeatherService kot tipiziranega odjemalca z uporabo HttpClientFactory.
builder.Services.AddHttpClient<IWeatherService, WeatherService>(client =>
{
    /*določitev osnovnega naslova, ki ga bo uporabljal objekt HttpClient, ki bo posredovan
    konstruktorju storitve WeatherService*/
    client.BaseAddress = new Uri("https://api.open-meteo.com/v1/");
});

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

//omogoči uporabo zaščite pred napadi CSRF.
app.UseAntiforgery();

app.MapStaticAssets();//registrira preslikavo statičnih datotek.
app.MapRazorComponents<App>()//določi korensko Razor komponento aplikacije.
    .AddInteractiveServerRenderMode();//omogoči uporabo načina upodabljanja Interactive Server.

app.MapGet("/test-weather", async (IWeatherService weatherService) =>
{
    var currentWeather = await weatherService.GetCurrentWeatherAsync(83.53, 13.419);

    return currentWeather is null
        ? Results.NotFound()
        : Results.Ok(currentWeather);
});

app.Run();//zažene spletno aplikacijo.
