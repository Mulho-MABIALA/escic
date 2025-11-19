using MongoDB.Driver;
using BibliothequeAPI.Models;
using BibliothequeAPI.Settings;

namespace BibliothequeAPI.Services;

public class MongoDBContext
{
    private readonly IMongoDatabase _database;

    public MongoDBContext(MongoDBSettings settings)
    {
        var client = new MongoClient(settings.ConnectionString);
        _database = client.GetDatabase(settings.DatabaseName);
    }

    public IMongoCollection<User> Users => _database.GetCollection<User>("users");
    public IMongoCollection<Book> Books => _database.GetCollection<Book>("books");
    public IMongoCollection<Borrow> Borrows => _database.GetCollection<Borrow>("borrows");
}
