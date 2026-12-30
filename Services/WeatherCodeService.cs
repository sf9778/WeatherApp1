
namespace WeatherApp.Services;

public class WeatherCodeService
{
    public static string Icon(List<int>? codes, int index) =>
        (codes != null && index >= 0 && index < codes.Count ? codes[index] : -1) switch
        {
            0 => "☀️",
            1 or 2 => "⛅",
            3 => "☁️",
            45 or 48 => "🌫️",
            >= 51 and <= 67 => "🌧️",
            >= 71 and <= 77 or 85 or 86 => "❄️",
            >= 80 and <= 82 => "🌦️",
            >= 95 and <= 99 => "⛈️",
            _ => "—"
        };

    public string GetDescription(int weatherCode)
    {
        return weatherCode switch
        {
            0 => "Jasno",
            1 => "Pretežno jasno",
            2 => "Delno oblačno",
            3 => "Oblačno",
            45 => "Megla",
            48 => "Megla z ivjem",
            51 => "Rahla rosulja",
            53 => "Zmerna rosulja",
            55 => "Gosta rosulja",
            56 => "Rahlo zmrzujoča rosulja",
            57 => "Gosta zmrzujoča rosulja",
            61 => "Rahel dež",
            63 => "Zmeren dež",
            65 => "Močan dež",
            66 => "Rahel zmrzujoči dež",
            67 => "Močan zmrzujoči dež",
            71 => "Rahel sneg",
            73 => "Zmeren sneg",
            75 => "Močan sneg",
            77 => "Snežna zrna",
            80 => "Rahle dežne plohe",
            81 => "Zmerne dežne plohe",
            82 => "Močne dežne plohe",
            85 => "Rahle snežne plohe",
            86 => "Močne snežne plohe",
            95 => "Nevihta",
            96 => "Nevihta s šibko točo",
            97 => "Močna nevihta",
            99 => "Nevihta z močno točo",
            _ => "Neznana vremenska koda"
        };
    }
}
