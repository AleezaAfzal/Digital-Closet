using MongoDB.Driver;
using Vestaire.Models;

namespace Vestaire.Services;

public class PlanRepository(IMongoDatabase database) : IPlanRepository
{
    private readonly IMongoCollection<Plan> _coll = database.GetCollection<Plan>("Plans");

    public async Task<Plan?> GetByUserAndDateAsync(string userId, string dateKey) =>
        await _coll.Find(x => x.UserId == userId && x.DateKey == dateKey).FirstOrDefaultAsync();

    public async Task<Plan?> GetByIdAsync(string planId) =>
        await _coll.Find(x => x.Id == planId).FirstOrDefaultAsync();

    public async Task<List<Plan>> GetByUserAsync(string userId, string? fromDateKey = null, string? toDateKey = null)
    {
        var f = Builders<Plan>.Filter.Eq(x => x.UserId, userId);
        if (!string.IsNullOrEmpty(fromDateKey))
            f &= Builders<Plan>.Filter.Gte(x => x.DateKey, fromDateKey);
        if (!string.IsNullOrEmpty(toDateKey))
            f &= Builders<Plan>.Filter.Lte(x => x.DateKey, toDateKey);
        return await _coll.Find(f).ToListAsync();
    }

    public async Task CreateOrReplaceAsync(Plan plan)
    {
        await _coll.DeleteManyAsync(x => x.UserId == plan.UserId && x.DateKey == plan.DateKey);
        await _coll.InsertOneAsync(plan);
    }

    public Task DeleteAsync(string id) => _coll.DeleteOneAsync(x => x.Id == id);
    public Task DeleteByUserAndDateAsync(string userId, string dateKey) =>
        _coll.DeleteManyAsync(x => x.UserId == userId && x.DateKey == dateKey);
    public Task DeletePlansForLookAsync(string lookId) =>
        _coll.DeleteManyAsync(x => x.LookId == lookId);
}
