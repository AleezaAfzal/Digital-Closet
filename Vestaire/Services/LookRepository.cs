using MongoDB.Driver;
using MongoDB.Driver;
using Vestaire.Models;

namespace Vestaire.Services;

public class LookRepository(IMongoDatabase database) : ILookRepository
{
    private readonly IMongoCollection<Look> _coll = database.GetCollection<Look>("Looks");

    private static bool IsValidObjectId(string id)
    {
        if (string.IsNullOrWhiteSpace(id) || id.Length != 24)
            return false;
        return id.All(c => "0123456789abcdefABCDEF".Contains(c));
    }

    private static void CleanupInvalidItemIds(Look look)
    {
        if (look?.ItemIds != null)
        {
            look.ItemIds = look.ItemIds
                .Where(id => IsValidObjectId(id))
                .ToList();
        }
    }

    public async Task<List<Look>> GetByUserAsync(string userId)
    {
        var looks = await _coll.Find(x => x.UserId == userId).ToListAsync();
        foreach (var look in looks)
            CleanupInvalidItemIds(look);
        return looks;
    }

    public async Task<List<Look>> GetAllPublicAsync()
    {
        var looks = await _coll.Find(x => x.IsPublic).SortByDescending(x => x.CreatedAt).ToListAsync();
        foreach (var look in looks)
            CleanupInvalidItemIds(look);
        return looks;
    }

    public async Task<Look?> GetByIdAsync(string id)
    {
        var look = await _coll.Find(x => x.Id == id).FirstOrDefaultAsync();
        if (look != null)
            CleanupInvalidItemIds(look);
        return look;
    }

    public Task CreateAsync(Look look) => _coll.InsertOneAsync(look);
    public Task UpdateAsync(Look look) => _coll.ReplaceOneAsync(x => x.Id == look.Id, look);
    public Task DeleteAsync(string id) => _coll.DeleteOneAsync(x => x.Id == id);
}
