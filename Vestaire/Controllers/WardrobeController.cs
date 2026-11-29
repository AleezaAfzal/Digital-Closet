using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vestaire.Models;
using Vestaire.Services;

namespace Vestaire.Controllers;

[Authorize]
public class WardrobeController(
    IWardrobeRepository wardrobeRepository,
    INotificationService notificationService,
    ImageService imageService) : Controller
{
    private readonly IWardrobeRepository _wardrobeRepository = wardrobeRepository;
    private readonly INotificationService _notificationService = notificationService;
    private readonly ImageService _imageService = imageService;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(string? category = null, string? search = null)
    {
        var items = (await _wardrobeRepository.GetByUserAsync(UserId)).ToList();

        if (!string.IsNullOrWhiteSpace(category) && category != "All")
            items = items.Where(i =>
                string.Equals(i.Category, category, StringComparison.OrdinalIgnoreCase)).ToList();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.Trim().ToLowerInvariant();
            items = items.Where(i =>
                (i.Name?.ToLowerInvariant().Contains(q) ?? false) ||
                (i.Brand?.ToLowerInvariant().Contains(q) ?? false) ||
                (i.Color?.Any(c => c?.ToLowerInvariant().Contains(q) ?? false) ?? false)).ToList();
        }

        ViewBag.SelectedCategory = category ?? "All";
        ViewBag.SearchQuery = search ?? "";
        return View(items);
    }

    [HttpGet]
    public IActionResult Create() => View(new WardrobeItem());

    [HttpPost]
    public async Task<IActionResult> Create(
        WardrobeItem item,
        IFormFile? imageFile = null,
        string? colorText = null,
        string? OccasionText = null)
    {
        if (string.IsNullOrWhiteSpace(item.Name))
        {
            ModelState.AddModelError("Name", "Name is required.");
            return View(item);
        }

        // Image upload
        if (imageFile != null && imageFile.Length > 0)
        {
            var saved = await _imageService.SaveAsync(imageFile);
            Console.WriteLine("Saved file: " + saved);
            if (saved != null) item.Image = saved;
        }

        // Color
        item.Color = !string.IsNullOrWhiteSpace(colorText)
            ? new List<string> { colorText.Trim() }
            : new List<string>();

        // Occasion
        if (!string.IsNullOrWhiteSpace(OccasionText))
            item.Occasion = OccasionText.Split(',')
                .Select(o => o.Trim())
                .Where(o => o.Length > 0)
                .ToList();

        item.UserId = UserId;
        item.DateAdded = DateTime.UtcNow;
        item.Status = "available";

        await _wardrobeRepository.CreateAsync(item);
        await _notificationService.AddAsync(UserId, "Item Added",
            item.Name + " has been added to your closet!");

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(string id)
    {
        var item = await _wardrobeRepository.GetByIdAsync(id);
        if (item is null || item.UserId != UserId) return NotFound();
        return View(item);
    }

    [HttpPost]
    public async Task<IActionResult> WearToday(string id)
    {
        var item = await _wardrobeRepository.GetByIdAsync(id);
        if (item is null || item.UserId != UserId ||
            item.IsAccessory || item.Status != "available")
            return RedirectToAction("Details", new { id });

        item.Status = "currentlyWorn";
        item.WearCount += 1;
        item.LastWorn = DateTime.UtcNow;
        await _wardrobeRepository.UpdateAsync(item);
        return RedirectToAction("Details", new { id });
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
        await _notificationService.AddAsync(UserId, "Added to Laundry",
            $"🧺 {item.Name} added to laundry.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var item = await _wardrobeRepository.GetByIdAsync(id);
        if (item is null || item.UserId != UserId) return NotFound();
        return View(item);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(
        WardrobeItem item,
        IFormFile? imageFile = null,
        string? colorText = null,
        string? OccasionText = null)
    {
        var existing = await _wardrobeRepository.GetByIdAsync(item.Id);
        if (existing is null || existing.UserId != UserId) return NotFound();

        // Image — upload new or keep existing
        if (imageFile != null && imageFile.Length > 0)
        {
            _imageService.Delete(existing.Image);
            var saved = await _imageService.SaveAsync(imageFile);
            if (saved != null) item.Image = saved;
        }
        else
        {
            item.Image = existing.Image;
        }

        // Color
        item.Color = !string.IsNullOrWhiteSpace(colorText)
            ? new List<string> { colorText.Trim() }
            : existing.Color;

        // Occasion
        if (!string.IsNullOrWhiteSpace(OccasionText))
            item.Occasion = OccasionText.Split(',')
                .Select(o => o.Trim())
                .Where(o => o.Length > 0)
                .ToList();
        else
            item.Occasion = existing.Occasion;

        // Preserve tracked fields
        item.UserId = UserId;
        item.DateAdded = existing.DateAdded;
        item.WearCount = existing.WearCount;
        item.LastWorn = existing.LastWorn;
        item.TimesUsed = existing.TimesUsed;
        item.LastUsed = existing.LastUsed;
        item.LaundryTimestamp = existing.LaundryTimestamp;
        item.Status = existing.Status;

        await _wardrobeRepository.UpdateAsync(item);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(string id)
    {
        var item = await _wardrobeRepository.GetByIdAsync(id);
        if (item is null || item.UserId != UserId)
            return RedirectToAction(nameof(Index));

        _imageService.Delete(item.Image);
        await _wardrobeRepository.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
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
        await _notificationService.AddAsync(UserId, "Cleaned!",
            $"✨ {item.Name} is fresh and ready to wear!");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> UseToday(string id)
    {
        var item = await _wardrobeRepository.GetByIdAsync(id);
        if (item is null || item.UserId != UserId || !item.IsAccessory)
            return RedirectToAction("Details", new { id });

        item.TimesUsed += 1;
        item.LastUsed = DateTime.UtcNow;
        await _wardrobeRepository.UpdateAsync(item);
        return RedirectToAction("Details", new { id });
    }

    [HttpPost]
    public async Task<IActionResult> ToggleFavorite(string id)
    {
        var item = await _wardrobeRepository.GetByIdAsync(id);
        if (item is null || item.UserId != UserId)
            return RedirectToAction("Details", new { id });

        item.IsFavorite = !item.IsFavorite;
        await _wardrobeRepository.UpdateAsync(item);
        return RedirectToAction("Details", new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Unwear(string id)
    {
        var item = await _wardrobeRepository.GetByIdAsync(id);
        if (item is null || item.UserId != UserId ||
            item.IsAccessory || item.Status != "currentlyWorn")
            return RedirectToAction("Details", new { id });

        item.Status = "available";
        await _wardrobeRepository.UpdateAsync(item);
        return RedirectToAction("Details", new { id });
    }
}