using Hammerhead.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace Hammerhead.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private readonly IWeatherService _weatherService;

    public WeatherForecastController(IWeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    [HttpGet(Name = "GetWeatherForecast")]
    public async Task<IActionResult> Get()
    {
        var forecast = await _weatherService.GetForecastAsync();
        return Ok(forecast);
    }
}
