using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MonProjetMvc.Models;

[BsonIgnoreExtraElements]
public class Review
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public int MovieId { get; set; }            // référence logique vers SQL Server
    public string Author { get; set; } = "";
    public int Rating { get; set; }             // 1 à 5
    public string? Comment { get; set; }
    public List<string> Tags { get; set; } = new();
    public bool? Spoiler { get; set; }          // champs facultatifs : structure variable
    public string? Language { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}