using Hammerhead.Server.Data;
using Hammerhead.Server.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Hammerhead.Server.Services;

public class WeatherService : IWeatherService
{
    private readonly AppDbContext _dbContext;

    public WeatherService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<WeatherForecastDto>> GetForecastAsync()
    {
        return await _dbContext.WeatherEntries
            .OrderBy(entry => entry.Date)
            .Select(entry => new WeatherForecastDto
            {
                Date = entry.Date,
                TemperatureC = entry.TemperatureC,
                Summary = entry.Summary
            })
            .ToListAsync();
    }
}
