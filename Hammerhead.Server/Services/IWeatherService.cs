using Hammerhead.Server.DTOs;

namespace Hammerhead.Server.Services;

public interface IWeatherService
{
    Task<IEnumerable<WeatherForecastDto>> GetForecastAsync();
}
