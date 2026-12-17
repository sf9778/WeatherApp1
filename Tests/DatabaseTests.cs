using WeatherApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using WeatherApp.Data;
using Xunit;

namespace WeatherApp.Tests;

public class DatabaseTests
{
    private sealed class TestClock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new(2026, 1, 2, 23, 59, 59, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => Now;
    }

    [Fact]
    public async Task RegistrationAndFavoritesRespectAccountBoundaries()
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__WeatherTests")
            ?? throw new InvalidOperationException("Run the tests with Docker Compose or set ConnectionStrings__WeatherTests.");
        var builder = new NpgsqlConnectionStringBuilder(connection)
        {
            Database = "weather_test_" + Guid.NewGuid().ToString("N"),
            Pooling = false
        };
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddWeatherData(builder.ConnectionString);
        var clock = new TestClock();
        services.AddSingleton<TimeProvider>(clock);
        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var data = scope.ServiceProvider.GetRequiredService<WeatherData>();
        try
        {
            await db.Database.MigrateAsync();
            db.Usage.Add(new DailyUsage { Day = new DateOnly(2001, 1, 1), Requests = 17 });
            await db.SaveChangesAsync();
            await db.Database.MigrateAsync();
            Assert.Equal(17, await db.Usage.SumAsync(x => x.Requests));
            await db.Usage.ExecuteDeleteAsync();
            db.ChangeTracker.Clear();
            var alice = new ApplicationUser { UserName = "alice" };
            var bob = new ApplicationUser { UserName = "bob" };
            Assert.False((await users.CreateAsync(new ApplicationUser { UserName = "weak" }, "abc")).Succeeded);
            Assert.True(await data.TryRegisterAsync(alice, "Example1!abc"));
            Assert.True(await data.TryRegisterAsync(bob, "Example2!abc"));
            Assert.False((await users.CreateAsync(new ApplicationUser { UserName = "ALICE" }, "Example3!abc")).Succeeded);
            Assert.True(await users.CheckPasswordAsync(alice, "Example1!abc"));

            await scope.ServiceProvider.SeedAdministratorAsync();
            await scope.ServiceProvider.SeedAdministratorAsync();
            var admin = await users.FindByNameAsync("Admin");
            Assert.NotNull(admin);
            Assert.True(await users.CheckPasswordAsync(admin, "Admin123!"));
            Assert.False(await users.CheckPasswordAsync(admin, "Admin"));
            Assert.True(await users.IsInRoleAsync(admin, "Administrator"));
            Assert.False(await users.IsInRoleAsync(alice, "Administrator"));
            async Task<bool> RegisterAsync()
            {
                await using var request = provider.CreateAsyncScope();
                var manager = request.ServiceProvider.GetRequiredService<WeatherData>();
                var user = new ApplicationUser { UserName = "same" };
                return await manager.TryRegisterAsync(user, "Example4!abc");
            }
            Assert.Single(await Task.WhenAll(RegisterAsync(), RegisterAsync()), success => success);
            await ComponentTests.CheckCorrectedCoordinatesAsync(data, alice.Id);

            await Task.WhenAll(data.SaveAsync(alice.Id, 46, 14), data.SaveAsync(alice.Id, 46, 14));
            Assert.Empty(await data.ListAsync(bob.Id));
            var place = Assert.Single(await data.ListAsync(alice.Id));
            await data.RemoveAsync(bob.Id, place.Id);
            Assert.Single(await data.ListAsync(alice.Id));
            await data.SaveAsync(bob.Id, 46, 14, "Home");
            await data.RemoveAsync(alice.Id, place.Id);
            Assert.Empty(await data.ListAsync(alice.Id));
            await using (var restarted = services.BuildServiceProvider())
            await using (var session = restarted.CreateAsyncScope())
            {
                var account = await session.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>()
                    .FindByNameAsync("bob");
                Assert.NotNull(account);
                var favorites = session.ServiceProvider.GetRequiredService<WeatherData>();
                var saved = Assert.Single(await favorites.ListAsync(account.Id));
                Assert.Equal("Home", saved.Name);
                Assert.Equal(46m, saved.Latitude);
                Assert.Equal(14m, saved.Longitude);
            }
            await users.DeleteAsync((await users.FindByIdAsync(bob.Id))!);
            Assert.Empty(await data.ListAsync(bob.Id));

            var yesterday = new DateOnly(2026, 1, 1);
            db.Visitors.Add(new DailyVisitor { Day = yesterday, Token = new byte[32] });
            await db.SaveChangesAsync();
            await Task.WhenAll(data.CountAsync(alice.Id, 46.051m, 14.51m, false),
                data.CountAsync(alice.Id, 46.052m, 14.52m, false));
            Assert.False(await db.Visitors.AnyAsync(v => v.Day == yesterday));
            Assert.Equal(1, await db.Visitors.CountAsync());
            await data.CountAsync(alice.Id, 46.051m, 14.51m, true);
            var totals = await db.Usage.SingleAsync();
            Assert.Equal(new DateOnly(2026, 1, 2), totals.Day);
            Assert.Equal(2, totals.Requests);
            Assert.Equal(1, totals.AirQualityRequests);
            Assert.Equal(1, totals.ActiveUsers);
            Assert.Equal(3, totals.Registrations);
            Assert.Equal(3, totals.FavoritesAdded);
            var area = await db.Areas.SingleAsync();
            Assert.Equal(46.1m, area.Latitude);
            Assert.Equal(14.5m, area.Longitude);
            Assert.Equal(3, area.Requests);
            var other = await users.FindByNameAsync("same");
            await data.CountAsync(other!.Id, -33.9m, 18.4m, true);
            Assert.Equal(2, await db.Usage.SumAsync(x => x.ActiveUsers));
            Assert.Equal(2, await db.Areas.CountAsync());
            clock.Now = clock.Now.AddSeconds(1);
            await data.CountAsync(alice.Id, 46.051m, 14.51m, false);
            var days = await db.Usage.AsNoTracking().OrderBy(x => x.Day).ToListAsync();
            Assert.Equal(2, days.Count);
            Assert.Equal(2, days[0].ActiveUsers);
            Assert.Equal(2, days[0].Requests);
            Assert.Equal(new DateOnly(2026, 1, 3), days[1].Day);
            Assert.Equal(1, days[1].ActiveUsers);
            Assert.Equal(1, days[1].Requests);
            Assert.Equal(days[1].Day, (await db.Visitors.SingleAsync()).Day);
            await db.Usage.ExecuteDeleteAsync();
            await db.Areas.ExecuteDeleteAsync();
            await db.Visitors.ExecuteDeleteAsync();
            await ComponentTests.CheckStatisticsAsync(data, alice.Id, db);
        }
        finally
        {
            await db.Database.EnsureDeletedAsync();
        }
    }
}
