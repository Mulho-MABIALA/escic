using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BibliothequeAPI.Models;

[BsonIgnoreExtraElements]
public class Book
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

    [BsonElement("title")]
    public string Title { get; set; } = string.Empty;

    [BsonElement("author")]
    public string Author { get; set; } = string.Empty;

    [BsonElement("isbn")]
    public string ISBN { get; set; } = string.Empty;

    [BsonElement("description")]
    public string Description { get; set; } = string.Empty;

    [BsonElement("publishedDate")]
    public DateTime PublishedDate { get; set; }

    [BsonElement("publisher")]
    public string Publisher { get; set; } = string.Empty;

    [BsonElement("pages")]
    public int Pages { get; set; }

    [BsonElement("category")]
    public string Category { get; set; } = string.Empty;

    [BsonElement("language")]
    public string Language { get; set; } = "French";

    [BsonElement("quantity")]
    public int Quantity { get; set; }

    [BsonElement("availableCopies")]
    public int AvailableCopies { get; set; }

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updatedAt")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("coverUrl")]
    public string CoverUrl { get; set; } = string.Empty;

    [BsonElement("rating")]
    public double Rating { get; set; } = 0;
}
