using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Vestaire.Models;

/// <summary>One planned look for a single date (YYYY-MM-DD). One plan per date.</summary>
public class Plan
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty;

    /// <summary>Date key: YYYY-MM-DD (local date).</summary>
    public string DateKey { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string LookId { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
