using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vestaire.Models;
using Vestaire.Services;

namespace Vestaire.Controllers;

[Authorize]
public class PlanController(IPlanRepository planRepository, ILookRepository lookRepository) : Controller
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(string? month = null)
    {
        var today = DateTime.Now;
        var year = month != null && int.TryParse(month.AsSpan(0, 4), out var y) ? y : today.Year;
        var monthNum = month != null && month.Length >= 6 && int.TryParse(month.AsSpan(5, 2), out var m) ? m : today.Month;
        var start = new DateTime(year, monthNum, 1);
        var end = start.AddMonths(1).AddDays(-1);
        var fromKey = start.ToString("yyyy-MM-dd");
        var toKey = end.ToString("yyyy-MM-dd");
        var plans = await planRepository.GetByUserAsync(UserId, fromKey, toKey);
        var looks = await lookRepository.GetByUserAsync(UserId);
        ViewBag.Plans = plans;
        ViewBag.Looks = looks;
        ViewBag.Year = year;
        ViewBag.Month = monthNum;
        ViewBag.TodayKey = today.ToString("yyyy-MM-dd");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Assign(string dateKey, string lookId)
    {
        var look = await lookRepository.GetByIdAsync(lookId);
        if (look is null || look.UserId != UserId) return RedirectToAction(nameof(Index));
        var plan = new Plan { UserId = UserId, DateKey = dateKey, LookId = lookId };
        await planRepository.CreateOrReplaceAsync(plan);
        return RedirectToAction(nameof(Index), new { month = dateKey.Length >= 7 ? dateKey[..7] : (string?)null });
    }

    [HttpPost]
    public async Task<IActionResult> Remove(string planId)
    {
        if (!string.IsNullOrEmpty(planId))
        {
            var plan = await planRepository.GetByIdAsync(planId);
            if (plan != null && plan.UserId == UserId)
                await planRepository.DeleteAsync(planId);
        }
        return RedirectToAction(nameof(Index));
    }
}
