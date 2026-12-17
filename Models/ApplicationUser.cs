using Microsoft.AspNetCore.Identity;

namespace WeatherApp.Models;

/*Osnovni uporabniški model IdentityUser (razred, ki ga zagotavlja ASP.NET Core Identity). Ta razred se uporablja za upravljanje uporabniških računov,
vključno z lastnostmi, kot so uporabniško ime, e-poštni naslov, geslo in druge informacije o uporabniku. Uporabniški model ApplicationUser deduje od
IdentityUser, kar omogoča razširitev osnovnega uporabniškega modela z dodatnimi lastnostmi ali funkcionalnostmi, če je potrebno.
Predstavlja uporabniški model aplikacije*/
public class ApplicationUser : IdentityUser
{
}