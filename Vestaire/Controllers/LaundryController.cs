using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vestaire.Models;
using Vestaire.Services;

namespace Vestaire.Controllers;

[Authorize]
public class LaundryController(IWardrobeRepository wardrobeRepository, INotificationService notificationService) : Controller
{
    private readonly IWardrobeRepository _wardrobeRepository = wardrobeRepository;
    private readonly INotificationService _notificationService = notificationService;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var items = await _wardrobeRepository.GetByUserAsync(UserId);
        var clothing = items.Where(i => !i.IsAccessory).ToList();
        var model = new LaundryViewModel
        {
            InLaundry = clothing.Where(i => i.Status == "inLaundry").ToList(),
            Available = clothing.Where(i => i.Status != "inLaundry").ToList()
        };
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> MarkClean(string id)
    {
        var item = await _wardrobeRepository.GetByIdAsync(id);
        if (item is null || item.UserId != UserId || item.IsAccessory)
            return RedirectToAction(nameof(Index));
        item.Status = "available";
        item.LaundryTimestamp = null;
        await _wardrobeRepository.UpdateAsync(item);
        await _notificationService.AddAsync(UserId, "Cleaned!", $"✨ {item.Name} is fresh and ready to wear!");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> AddToLaundry(string id)
    {
        var item = await _wardrobeRepository.GetByIdAsync(id);
        if (item is null || item.UserId != UserId || item.IsAccessory)
            return RedirectToAction(nameof(Index));
        item.Status = "inLaundry";
        item.LaundryTimestamp = DateTime.UtcNow;
        await _wardrobeRepository.UpdateAsync(item);
        await _notificationService.AddAsync(UserId, "Added to Laundry", "🧺 Item added to laundry.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(string id)
    {
        var item = await _wardrobeRepository.GetByIdAsync(id);
        if (item is null || item.UserId != UserId) return RedirectToAction(nameof(Index));
        await _wardrobeRepository.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}

