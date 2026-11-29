using Vestaire.Models;

namespace Vestaire.Services;

public interface INotificationService
{
    Task AddAsync(string userId, string title, string message);
    Task<List<AppNotification>> GetByUserAsync(string userId, bool unreadOnly = false);
    Task MarkReadAsync(string id);
    Task MarkAllReadAsync(string userId);
}
