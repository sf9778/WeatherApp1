using WeatherApp.Models;

namespace WeatherApp.Services;

//Omogoča zaznavanje izbranih vremenskih pojavov na podlagi urnih vremenskih podatkov.
public class WeatherAlertService
{
    //Pregleda urne vremenske podatke & zazna izbrane vremenske pojave
    public List<WeatherAlert> GetAlerts(HourlyWeather hourlyWeather)
    {
        var alerts = new List<WeatherAlert>();

        // Preveri, ali seznama Time in WeatherCode obstajata.
        if (hourlyWeather.Time is null || hourlyWeather.WeatherCode is null)
        {
            return alerts;
        }

        // Pregleda vremenske kode in pripadajoče časovne podatke.
        for (int i = 0; i < hourlyWeather.WeatherCode.Count; i++)
        {
            int weatherCode = hourlyWeather.WeatherCode[i];

            string? alertType = weatherCode switch
            {
                86 or 75 => "Močne snežne padavine",
                95 or 96 or 97 or 99 => "Nevihta",
                66 or 67 => "Zmrzujoči dež",
                82 => "Močne dežne plohe",
                _ => null
            };

            // Če vremenska koda ne predstavlja izbranega pojava, nadaljuj z naslednjo.
            if (alertType is null)
            {
                continue;
            }

            // Preveri, ali za trenutni indeks obstaja tudi časovni podatek.
            if (i >= hourlyWeather.Time.Count)
            {
                continue;
            }

            alerts.Add(new WeatherAlert
            {
                Type = alertType,
                Description = $"Napovedan pojav: {alertType}",
                Time = hourlyWeather.Time[i],//uporaba istega indeksa i pri seznamih WeatherCode in Time zagotavlja, da opozorilo dobi časovni podatek, ki pripada isti uri napovedi
                WeatherCode = weatherCode
            });
        }

        return alerts;
    }
    
}