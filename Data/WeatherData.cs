using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using WeatherApp.Models;

namespace WeatherApp.Data;

public static class DataRegistration
{
    public const string Administrator = "Administrator";

    public static void AddWeatherData(this IServiceCollection services, string connection)
    {
        services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connection));
        services.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddSignInManager();
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<WeatherData>();
    }

    public static async Task SeedAdministratorAsync(this IServiceProvider services)
    {
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var db = services.GetRequiredService<ApplicationDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync();
        if (!await roles.RoleExistsAsync(Administrator))
            Check(await roles.CreateAsync(new IdentityRole(Administrator)));

        var admin = await users.FindByNameAsync("Admin");
        if (admin == null)
        {
            admin = new ApplicationUser { UserName = "Admin" };
            admin.PasswordHash = users.PasswordHasher.HashPassword(admin, "Admin");
            Check(await users.CreateAsync(admin));
            Check(await users.AddToRoleAsync(admin, Administrator));
        }
        else if (!await users.IsInRoleAsync(admin, Administrator))
        {
            throw new InvalidOperationException("An existing account already uses the reserved name Admin.");
        }
        await transaction.CommitAsync();

        static void Check(IdentityResult result)
        {
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Code)));
        }
    }
}

public class WeatherData(IServiceScopeFactory scopes, TimeProvider clock)
{
    public Task<bool> TryRegisterAsync(ApplicationUser user, string password) =>
        UpdateAsync(async (services, db) =>
        {
            var users = services.GetRequiredService<UserManager<ApplicationUser>>();
            if (!(await users.CreateAsync(user, password)).Succeeded)
                return false;
            var usage = await GetTodayAsync(db);
            usage.Registrations++;
            return true;
        });

    public async Task<List<Favorite>> ListAsync(string userId)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return await db.Favorites.Where(f => f.UserId == userId).OrderBy(f => f.Id).ToListAsync();
    }

    public Task SaveAsync(string userId, decimal latitude, decimal longitude, string? name = null) =>
        UpdateAsync(async (_, db) =>
        {
            var place = await db.Favorites.SingleOrDefaultAsync(f =>
                f.UserId == userId && f.Latitude == latitude && f.Longitude == longitude);
            if (place == null)
            {
                place = new Favorite { UserId = userId, Latitude = latitude, Longitude = longitude };
                db.Favorites.Add(place);
                var usage = await GetTodayAsync(db);
                usage.FavoritesAdded++;
            }
            place.Name = string.IsNullOrWhiteSpace(name) ? null : name.Trim();
            return true;
        });

    public async Task RemoveAsync(string userId, int id)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Favorites.Where(f => f.Id == id && f.UserId == userId).ExecuteDeleteAsync();
    }

    public Task CountAsync(string userId, decimal latitude, decimal longitude, bool airQuality) =>
        UpdateAsync(async (_, db) =>
        {
            var usage = await GetTodayAsync(db);
            var day = usage.Day;

            if (usage.ActiveUsers == 0)
                await db.Visitors.Where(v => v.Day < day).ExecuteDeleteAsync();

            var visitor = FormattableString.Invariant($"{day:yyyy-MM-dd}:{userId}");
            var token = SHA256.HashData(Encoding.UTF8.GetBytes(visitor));
            if (!await db.Visitors.AnyAsync(v => v.Day == day && v.Token == token))
            {
                db.Visitors.Add(new DailyVisitor { Day = day, Token = token });
                usage.ActiveUsers++;
            }

            var lat = Math.Round(latitude, 1, MidpointRounding.AwayFromZero);
            var lon = Math.Round(longitude, 1, MidpointRounding.AwayFromZero);
            var area = await db.Areas.FindAsync(day, lat, lon);
            if (area == null)
            {
                area = new AreaUsage { Day = day, Latitude = lat, Longitude = lon };
                db.Areas.Add(area);
            }
            area.Requests++;

            if (airQuality)
                usage.AirQualityRequests++;
            else
                usage.Requests++;

            return true;
        });

    private async Task<DailyUsage> GetTodayAsync(ApplicationDbContext db)
    {
        var day = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var usage = await db.Usage.FindAsync(day);
        if (usage == null)
        {
            usage = new DailyUsage { Day = day };
            db.Usage.Add(usage);
        }
        return usage;
    }

    private async Task<bool> UpdateAsync(Func<IServiceProvider, ApplicationDbContext, Task<bool>> update)
    {
        for (var attempt = 0; ; attempt++)
        {
            await using var scope = scopes.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            try
            {
                if (!await update(scope.ServiceProvider, db)) return false;
                await db.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex) when (attempt < 4 && ex.GetBaseException() is PostgresException
                { SqlState: PostgresErrorCodes.SerializationFailure or PostgresErrorCodes.UniqueViolation or PostgresErrorCodes.DeadlockDetected })
            {
                // Retry the complete transaction with fresh data.
            }
        }
    }
}
