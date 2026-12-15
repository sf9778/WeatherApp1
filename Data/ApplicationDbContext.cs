
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WeatherApp.Models;

namespace WeatherApp.Data;

//ApplicationDbContext deduje od IdentityDbContext<ApplicationUser>, ki zagotavlja osnovno strukturo za shranjevanje uporabnikov in podatkov Identity
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    /*DbContextOptions<ApplicationDbContext> omogoča konfiguracijo povezave s podatkovno bazo
    Konstruktor posreduje konfiguracijo osnovnemu razredu*/
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
}
