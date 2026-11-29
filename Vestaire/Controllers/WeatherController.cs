using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vestaire.Services;

namespace Vestaire.Controllers;

[Authorize]
public class WeatherController(
    IConfiguration config,
    IHttpClientFactory httpFactory,
    UserRepository userRepository) : Controller
{
    [HttpGet("/api/weather")]
    public async Task<IActionResult> Get([FromQuery] string? city)
    {
        var key = config["WeatherApi:ApiKey"] ?? config["WeatherApi:Key"] ?? config["OpenWeather:ApiKey"];
        if (string.IsNullOrWhiteSpace(key))
        {
            return StatusCode(502, new { error = "Weather API key not configured. Add WeatherApi:ApiKey to user secrets." });
        }

        string useCity;
        if (!string.IsNullOrWhiteSpace(city))
        {
            useCity = city;
        }
        else
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = userId != null ? await userRepository.GetByIdAsync(userId) : null;
            useCity = user?.City ?? config["WeatherApi:DefaultCity"] ?? "Lahore";
        }

        try
        {
            var http = httpFactory.CreateClient();
            var url = $"https://api.openweathermap.org/data/2.5/weather" +
                      $"?q={Uri.EscapeDataString(useCity)}" +
                      $"&appid={key}&units=metric";

            var json = await http.GetStringAsync(url);
            return Content(json, "application/json");
        }
        catch
        {
            return StatusCode(502, new { error = "Weather unavailable" });
        }
    }
}