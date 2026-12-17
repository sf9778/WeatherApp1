namespace WeatherApp.Models;

//Predstavlja podatkovni model posameznega zaznanega vremenskega pojava oziroma opozorila.
public class WeatherAlert
{
    public string Type { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime Time { get; set; }

    public int WeatherCode { get; set; }
}