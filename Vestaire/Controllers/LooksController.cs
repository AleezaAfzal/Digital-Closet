using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Vestaire.Models;
using Vestaire.Services;

namespace Vestaire.Controllers;

[Authorize]
public class LooksController(
    ILookRepository lookRepository,
    IWardrobeRepository wardrobeRepository,
    IPlanRepository planRepository,
    INotificationService notificationService) : Controller
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    private static bool IsValidObjectId(string id)
    {
        if (string.IsNullOrWhiteSpace(id) || id.Length != 24)
            return false;
        return id.All(c => "0123456789abcdefABCDEF".Contains(c));
    }

    public async Task<IActionResult> Index()
    {
        var looks = await lookRepository.GetByUserAsync(UserId);
        return View(looks);
    }

    [HttpGet]
    public async Task<IActionResult> CreateNew()
    {
        var items = await wardrobeRepository.GetByUserAsync(UserId);
        ViewBag.WardrobeItems = items;
        return View(new Look());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var items = await wardrobeRepository.GetByUserAsync(UserId);
        ViewBag.WardrobeItems = items;
        return View(new Look());
    }

    [HttpPost]
    public async Task<IActionResult> Create(string name, string? canvasImageData, [FromForm] List<string>? itemIds, bool isPublic = false)
    {
        // Filter out invalid item IDs (must be 24 hex characters for MongoDB ObjectId)
        var validItemIds = itemIds?
            .Where(id => !string.IsNullOrWhiteSpace(id) && IsValidObjectId(id))
            .ToList() ?? new List<string>();

        var look = new Look
        {
            UserId = UserId,
            Name = name ?? "Untitled Look",
            ItemIds = validItemIds,
            CanvasImageData = canvasImageData ?? string.Empty,
            IsPublic = isPublic
        };
        await lookRepository.CreateAsync(look);
        await notificationService.AddAsync(UserId, "Look Saved", $"✨ {look.Name} has been saved.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var look = await lookRepository.GetByIdAsync(id);
        if (look is null || look.UserId != UserId) return NotFound();
        var items = await wardrobeRepository.GetByUserAsync(UserId);
        ViewBag.WardrobeItems = items;
        return View(look);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(string id, string name, string? canvasImageData, [FromForm] List<string>? itemIds, bool isPublic = false)
    {
        var look = await lookRepository.GetByIdAsync(id);
        if (look is null || look.UserId != UserId) return NotFound();

        // Filter out invalid item IDs (must be 24 hex characters for MongoDB ObjectId)
        var validItemIds = itemIds?
            .Where(itemId => !string.IsNullOrWhiteSpace(itemId) && IsValidObjectId(itemId))
            .ToList() ?? new List<string>();

        look.Name = name ?? look.Name;
        look.ItemIds = validItemIds;
        look.CanvasImageData = canvasImageData ?? look.CanvasImageData;
        look.IsPublic = isPublic;
        look.UpdatedAt = DateTime.UtcNow;
        await lookRepository.UpdateAsync(look);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> WearToday(string id)
    {
        var look = await lookRepository.GetByIdAsync(id);
        if (look is null || look.UserId != UserId) return RedirectToAction(nameof(Index));
        foreach (var itemId in look.ItemIds)
        {
            var item = await wardrobeRepository.GetByIdAsync(itemId);
            if (item is null || item.UserId != UserId || item.IsAccessory) continue;
            item.WearCount += 1;
            item.LastWorn = DateTime.UtcNow;
            item.Status = "currentlyWorn";
            await wardrobeRepository.UpdateAsync(item);
        }
        look.WearCount += 1;
        look.LastWornAt = DateTime.UtcNow;
        look.IsCurrentlyWorn = true;
        await lookRepository.UpdateAsync(look);
        await notificationService.AddAsync(UserId, "Wear Today", $"👗 Logged a wear for look {look.Name}.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Unwear(string id)
    {
        var look = await lookRepository.GetByIdAsync(id);
        if (look is null || look.UserId != UserId) return RedirectToAction(nameof(Index));
        foreach (var itemId in look.ItemIds)
        {
            var item = await wardrobeRepository.GetByIdAsync(itemId);
            if (item is null || item.UserId != UserId || item.IsAccessory) continue;
            if (item.Status == "currentlyWorn")
            {
                item.Status = "available";
                await wardrobeRepository.UpdateAsync(item);
            }
        }
        look.IsCurrentlyWorn = false;
        await lookRepository.UpdateAsync(look);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> PlanForDate(string id, string dateKey)
    {
        var look = await lookRepository.GetByIdAsync(id);
        if (look is null || look.UserId != UserId) return RedirectToAction(nameof(Index));
        
        var plan = new Plan
        {
            UserId = UserId,
            DateKey = dateKey,
            LookId = id
        };
        await planRepository.CreateOrReplaceAsync(plan);
        await notificationService.AddAsync(UserId, "Look Planned", $"📅 {look.Name} planned for {dateKey}.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(string id)
    {
        var look = await lookRepository.GetByIdAsync(id);
        if (look is null || look.UserId != UserId) return RedirectToAction(nameof(Index));
        await planRepository.DeletePlansForLookAsync(id);
        await lookRepository.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
