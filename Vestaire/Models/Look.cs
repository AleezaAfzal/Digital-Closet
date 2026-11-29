using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Vestaire.Models;

public class Look
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
    /// <summary>IDs of WardrobeItem in this look.</summary>
    public List<string> ItemIds { get; set; } = new();
    /// <summary>Canvas composition data (Base64 image from canvas)</summary>
    public string CanvasImageData { get; set; } = string.Empty;
    /// <summary>Optional cover image URL (or first item image).</summary>
    public string CoverImageUrl { get; set; } = string.Empty;
    public int WearCount { get; set; }
    public DateTime? LastWornAt { get; set; }
    public bool IsCurrentlyWorn { get; set; }
    public bool IsPublic { get; set; }
    public int LikesCount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
