using Vestaire.Models;

namespace Vestaire.Services;

public interface IPlanRepository
{
    Task<Plan?> GetByUserAndDateAsync(string userId, string dateKey);
    Task<Plan?> GetByIdAsync(string planId);
    Task<List<Plan>> GetByUserAsync(string userId, string? fromDateKey = null, string? toDateKey = null);
    Task CreateOrReplaceAsync(Plan plan);
    Task DeleteAsync(string id);
    Task DeleteByUserAndDateAsync(string userId, string dateKey);
    Task DeletePlansForLookAsync(string lookId);
}
