using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Vestaire.Models;

public class AppUser
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string ProfilePicture { get; set; } = string.Empty;

    public string City { get; set; } = "Lahore";
    public string StyleVibe { get; set; } = "Mixed";

    public bool LaundryReminders { get; set; } = true;
    public bool InactiveItemReminders { get; set; } = true;

    public string Theme { get; set; } = "SoftPurple";
}

