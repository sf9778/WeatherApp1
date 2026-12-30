namespace WeatherApp.Services;

public class AirQualityDescriptionService
{
    public string GetDescription(int europeanAqi)
    {
        return europeanAqi switch
        {
            >= 0 and < 20 => "Dobra",
            >= 20 and < 40 => "Zadovoljiva",
            >= 40 and < 60 => "Zmerna",
            >= 60 and < 80 => "Slaba",
            >= 80 and <= 100 => "Zelo slaba",
            > 100 => "Izjemno slaba",
            _ => "Neznana"
        };
    }
}