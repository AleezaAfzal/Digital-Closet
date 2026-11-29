using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vestaire.Services;

namespace Vestaire.Controllers;

[Authorize]
public class ProfileController(
    IWardrobeRepository wardrobeRepository,
    ILookRepository lookRepository,
    UserRepository userRepository) : Controller
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var user = await userRepository.GetByIdAsync(UserId);
        if (user == null) return NotFound();

        var items = await wardrobeRepository.GetByUserAsync(UserId);
        var looks = await lookRepository.GetByUserAsync(UserId);

        ViewBag.User = user;
        ViewBag.TotalItems = items.Count;
        ViewBag.TotalLooks = looks.Count;
        ViewBag.Favorites = items.Count(i => i.IsFavorite);
        ViewBag.MostWorn = items.OrderByDescending(i => i.WearCount).FirstOrDefault();
        ViewBag.TotalWearsThisMonth = items
            .Where(i => i.LastWorn.HasValue && i.LastWorn.Value.Month == DateTime.UtcNow.Month)
            .Sum(i => i.WearCount);

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> UpdateProfile(string fullName, string city, string styleVibe)
    {
        var user = await userRepository.GetByIdAsync(UserId);
        if (user == null) return NotFound();

        user.FullName = fullName ?? user.FullName;
        user.City = city ?? user.City;
        user.StyleVibe = styleVibe ?? user.StyleVibe;

        await userRepository.UpdateAsync(user);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> UpdatePreferences(bool laundryReminders, bool inactiveItemReminders)
    {
        var user = await userRepository.GetByIdAsync(UserId);
        if (user == null) return NotFound();

        user.LaundryReminders = laundryReminders;
        user.InactiveItemReminders = inactiveItemReminders;

        await userRepository.UpdateAsync(user);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteAccount()
    {
        // Delete all user data
        var items = await wardrobeRepository.GetByUserAsync(UserId);
        foreach (var item in items)
        {
            await wardrobeRepository.DeleteAsync(item.Id);
        }

        var looks = await lookRepository.GetByUserAsync(UserId);
        foreach (var look in looks)
        {
            await lookRepository.DeleteAsync(look.Id);
        }

        // Delete user account
        await userRepository.DeleteAsync(UserId);

        // Sign out
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        
        return RedirectToAction("Index", "Home");
    }
}

