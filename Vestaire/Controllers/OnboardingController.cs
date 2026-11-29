using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Vestaire.Models;

namespace Vestaire.Controllers;

[Authorize]
public class OnboardingController(IMongoDatabase database) : Controller
{
    private readonly IMongoCollection<AppUser> _users =
        database.GetCollection<AppUser>("Users");

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public IActionResult Step1() => View();

    [HttpPost]
    public async Task<IActionResult> Step1(string styleVibe)
    {
        var update = Builders<AppUser>.Update.Set(u => u.StyleVibe, styleVibe);
        await _users.UpdateOneAsync(u => u.Id == UserId, update);
        return RedirectToAction("Step2");
    }

    [HttpGet]
    public IActionResult Step2() => View();

    [HttpPost]
    public async Task<IActionResult> Step2(string city)
    {
        var update = Builders<AppUser>.Update.Set(u => u.City, string.IsNullOrWhiteSpace(city) ? "Lahore" : city);
        await _users.UpdateOneAsync(u => u.Id == UserId, update);
        return RedirectToAction("Step3");
    }

    [HttpGet]
    public IActionResult Step3() => View();

    [HttpPost]
    public IActionResult Step3(string? skip)
    {
        return RedirectToAction("Index", "Dashboard");
    }
}

