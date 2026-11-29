using MongoDB.Driver;
using Vestaire.Models;

namespace Vestaire.Services;

public class NotificationService(IMongoDatabase database) : INotificationService
{
    private readonly IMongoCollection<AppNotification> _coll =
        database.GetCollection<AppNotification>("Notifications");

    public Task AddAsync(string userId, string title, string message)
    {
        var n = new AppNotification { UserId = userId, Title = title, Message = message };
        return _coll.InsertOneAsync(n);
    }

    public Task<List<AppNotification>> GetByUserAsync(string userId, bool unreadOnly = false)
    {
        var f = Builders<AppNotification>.Filter.Eq(x => x.UserId, userId);
        if (unreadOnly)
            f &= Builders<AppNotification>.Filter.Eq(x => x.IsRead, false);
        return _coll.Find(f).SortByDescending(x => x.CreatedAt).Limit(50).ToListAsync();
    }

    public Task MarkReadAsync(string id) =>
        _coll.UpdateOneAsync(x => x.Id == id, Builders<AppNotification>.Update.Set(x => x.IsRead, true));

    public Task MarkAllReadAsync(string userId) =>
        _coll.UpdateManyAsync(x => x.UserId == userId, Builders<AppNotification>.Update.Set(x => x.IsRead, true));
}
