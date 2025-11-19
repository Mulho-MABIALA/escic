using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BibliothequeAPI.Models;

[BsonIgnoreExtraElements]
public class Borrow
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

    [BsonElement("userId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty;

    [BsonElement("bookId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string BookId { get; set; } = string.Empty;

    [BsonElement("borrowDate")]
    public DateTime BorrowDate { get; set; } = DateTime.UtcNow;

    [BsonElement("dueDate")]
    public DateTime DueDate { get; set; }

    [BsonElement("returnDate")]
    public DateTime? ReturnDate { get; set; }

    [BsonElement("status")]
    public string Status { get; set; } = "active"; // active, returned, overdue

    [BsonElement("notes")]
    public string Notes { get; set; } = string.Empty;
}
