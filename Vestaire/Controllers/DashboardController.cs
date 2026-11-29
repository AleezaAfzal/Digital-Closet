using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Vestaire.Models;
using Vestaire.Services;

namespace Vestaire.Controllers;

[Authorize]
public class DashboardController(
    IWardrobeRepository wardrobeRepository,
    UserRepository userRepository,
    IPlanRepository planRepository,
    ILookRepository lookRepository,
    INotificationService notificationService) : Controller
{
    private readonly IWardrobeRepository _wardrobeRepository = wardrobeRepository;
    private readonly UserRepository _userRepository = userRepository;
    private readonly IPlanRepository _planRepository = planRepository;
    private readonly ILookRepository _lookRepository = lookRepository;
    private readonly INotificationService _notificationService = notificationService;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var items = await _wardrobeRepository.GetByUserAsync(UserId);
        var user = await _userRepository.GetByIdAsync(UserId);

        ViewBag.TotalItems = items.Count;
        ViewBag.Favorites = items.Count(i => i.IsFavorite);
        ViewBag.CurrentlyWorn = items.Count(i => i.Status == "currentlyWorn");
        ViewBag.InLaundry = items.Count(i => i.Status == "inLaundry");
        ViewBag.RecentUploads = items
            .OrderByDescending(i => i.DateAdded)
            .Take(5)
            .ToList();

        // Most worn from ALL items (not just recent)
        ViewBag.MostWornItem = items
            .Where(i => !i.IsAccessory)
            .OrderByDescending(i => i.WearCount)
            .FirstOrDefault();

        // Categories + subcategories + materials for AI outfit suggestions
        var wardrobeCats = items
            .Where(i => i.Status == "available")
            .SelectMany(i => new[] { i.Category, i.Subcategory, i.Material }
                .Where(s => !string.IsNullOrWhiteSpace(s)))
            .Distinct()
            .ToList();
        ViewBag.WardrobeCategories = wardrobeCats;

        // Category counts for the Categories section
        ViewBag.CategoryCounts = items
            .GroupBy(i => string.IsNullOrWhiteSpace(i.Category) ? "Other" : i.Category)
            .Select(g => new CategoryCount(g.Key, g.Count()))
            .OrderByDescending(x => x.Count)
            .Take(8)
            .ToList();

        ViewBag.UserCity = user?.City ?? "Lahore";

        var todayKey = DateTime.Now.ToString("yyyy-MM-dd");
        var todayPlan = await _planRepository.GetByUserAndDateAsync(UserId, todayKey);
        Look? todayLook = null;
        if (todayPlan != null)
            todayLook = await _lookRepository.GetByIdAsync(todayPlan.LookId);
        ViewBag.TodayPlan = todayPlan;
        ViewBag.TodayLook = todayLook;

        // Get notifications for home page
        var notifications = await _notificationService.GetByUserAsync(UserId, unreadOnly: false);
        ViewBag.Notifications = notifications.Take(5).ToList();

        // Get all looks and plans
        var looks = await _lookRepository.GetByUserAsync(UserId);
        var plans = await _planRepository.GetByUserAsync(UserId);
        ViewBag.Looks = looks;
        ViewBag.Plans = plans;

        return View();
    }
}