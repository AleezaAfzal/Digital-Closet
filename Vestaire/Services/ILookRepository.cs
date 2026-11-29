using Vestaire.Models;

namespace Vestaire.Services;

public interface ILookRepository
{
    Task<List<Look>> GetByUserAsync(string userId);
    Task<List<Look>> GetAllPublicAsync();
    Task<Look?> GetByIdAsync(string id);
    Task CreateAsync(Look look);
    Task UpdateAsync(Look look);
    Task DeleteAsync(string id);
}
