using WeatherApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace WeatherApp.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<DailyUsage> Usage => Set<DailyUsage>();
    public DbSet<AreaUsage> Areas => Set<AreaUsage>();

    public DbSet<DailyVisitor> Visitors => Set<DailyVisitor>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        var visitor = builder.Entity<DailyVisitor>();
        visitor.ToTable("daily_visitors");
        visitor.HasKey(x => new { x.Day, x.Token });
        visitor.Property(x => x.Day).HasColumnName("day");
        visitor.Property(x => x.Token).HasColumnName("token");
        var favorite = builder.Entity<Favorite>();
        favorite.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        favorite.HasIndex(x => new { x.UserId, x.Latitude, x.Longitude }).IsUnique();
        favorite.ToTable(t => t.HasCheckConstraint("ValidCoordinates",
            "\"Latitude\" BETWEEN -90 AND 90 AND \"Longitude\" BETWEEN -180 AND 180"));
        builder.Entity<DailyUsage>().HasKey(x => x.Day);
        builder.Entity<DailyUsage>().Property(x => x.AirQualityRequests).HasDefaultValue(0L);
        builder.Entity<DailyUsage>().Property(x => x.ActiveUsers).HasDefaultValue(0L);
        builder.Entity<DailyUsage>().Property(x => x.Registrations).HasDefaultValue(0L);
        builder.Entity<DailyUsage>().Property(x => x.FavoritesAdded).HasDefaultValue(0L);
        builder.Entity<AreaUsage>().HasKey(x => new { x.Day, x.Latitude, x.Longitude });
    }
}

public class Favorite
{
    public int Id { get; set; }
    public required string UserId { get; set; }
    public string? Name { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
}

public class DailyUsage
{
    public DateOnly Day { get; set; }
    public long Requests { get; set; }
    public long AirQualityRequests { get; set; }
    public long ActiveUsers { get; set; }
    public long Registrations { get; set; }
    public long FavoritesAdded { get; set; }
}

public class AreaUsage
{
    public DateOnly Day { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public long Requests { get; set; }
}

public class DailyVisitor
{
    public DateOnly Day { get; set; }
    public required byte[] Token { get; set; }
}
