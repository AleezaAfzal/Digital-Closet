using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Vestaire.Models;

public class WardrobeItem
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;  // stored path/url
    public string Category { get; set; } = string.Empty;
    public string Subcategory { get; set; } = string.Empty;

    public List<string> Color { get; set; } = new();
    public string Brand { get; set; } = string.Empty;
    public string Material { get; set; } = string.Empty;
    public string Fabric { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public List<string> Season { get; set; } = new();
    public List<string> Occasion { get; set; } = new();

    public string WarmthLevel { get; set; } = string.Empty;
    public string ComfortLevel { get; set; } = string.Empty;

    // Accessory-specific
    public string MetalType { get; set; } = string.Empty;
    public string Gemstone { get; set; } = string.Empty;
    public string Weight { get; set; } = string.Empty;

    public bool IsFavorite { get; set; }
    public bool IsAccessory { get; set; }

    // "available" | "currentlyWorn" | "inLaundry"
    public string Status { get; set; } = "available";

    public int WearCount { get; set; }
    public DateTime? LastWorn { get; set; }
    public int TimesUsed { get; set; }
    public DateTime? LastUsed { get; set; }
    public DateTime? LaundryTimestamp { get; set; }
    public DateTime DateAdded { get; set; } = DateTime.UtcNow;
    public string Notes { get; set; } = string.Empty;
}