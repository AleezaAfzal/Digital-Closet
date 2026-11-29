using MongoDB.Driver;
using Vestaire.Models;

namespace Vestaire.Services;

public class UserRepository
{
    private readonly IMongoCollection<AppUser> _users;

    public UserRepository(IMongoDatabase database)
    {
        _users = database.GetCollection<AppUser>("Users");
    }

    public async Task<AppUser?> GetByEmailAsync(string email) =>
        await _users.Find(u => u.Email == email).FirstOrDefaultAsync();

    public async Task<AppUser?> GetByIdAsync(string id) =>
        await _users.Find(u => u.Id == id).FirstOrDefaultAsync();

    public Task CreateAsync(AppUser user) =>
        _users.InsertOneAsync(user);

    public Task UpdateAsync(AppUser user) =>
        _users.ReplaceOneAsync(u => u.Id == user.Id, user);

    public Task DeleteAsync(string id) =>
        _users.DeleteOneAsync(u => u.Id == id);
}

