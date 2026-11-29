using MongoDB.Driver;
using Vestaire.Models;

namespace Vestaire.Services;

public class WardrobeRepository(IMongoDatabase database) : IWardrobeRepository
{
    private readonly IMongoCollection<WardrobeItem> _collection =
        database.GetCollection<WardrobeItem>("WardrobeItems");

    public Task<List<WardrobeItem>> GetByUserAsync(string userId) =>
        _collection.Find(x => x.UserId == userId).ToListAsync();

    public async Task<WardrobeItem?> GetByIdAsync(string id) =>
        await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();

    public Task CreateAsync(WardrobeItem item) =>
        _collection.InsertOneAsync(item);

    public Task UpdateAsync(WardrobeItem item) =>
        _collection.ReplaceOneAsync(x => x.Id == item.Id, item);

    public Task DeleteAsync(string id) =>
        _collection.DeleteOneAsync(x => x.Id == id);
}

