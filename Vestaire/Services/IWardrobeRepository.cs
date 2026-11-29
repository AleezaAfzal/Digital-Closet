using Vestaire.Models;

namespace Vestaire.Services;

public interface IWardrobeRepository
{
    Task<List<WardrobeItem>> GetByUserAsync(string userId);
    Task<WardrobeItem?> GetByIdAsync(string id);
    Task CreateAsync(WardrobeItem item);
    Task UpdateAsync(WardrobeItem item);
    Task DeleteAsync(string id);
}

