using Hammerhead.Server.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hammerhead.Server.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<WeatherEntry> WeatherEntries => Set<WeatherEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<WeatherEntry>().HasData(
            new WeatherEntry { Id = 1, Date = DateOnly.FromDateTime(DateTime.UtcNow), Summary = "Sunny", TemperatureC = 24 },
            new WeatherEntry { Id = 2, Date = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)), Summary = "Cloudy", TemperatureC = 18 },
            new WeatherEntry { Id = 3, Date = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2)), Summary = "Rainy", TemperatureC = 14 }
        );
    }
}
