using MongoDB.Bson;
using MongoDB.Driver;
using BibliothequeAPI.Models;
using BibliothequeAPI.Services;

namespace BibliothequeAPI.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IMongoCollection<User> _usersCollection;

    public UserRepository(MongoDBContext context)
    {
        _usersCollection = context.Users;
    }

    public async Task<User?> GetByIdAsync(string id)
    {
        return await _usersCollection.Find(u => u.Id == id).FirstOrDefaultAsync();
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _usersCollection.Find(u => u.Username == username).FirstOrDefaultAsync();
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _usersCollection.Find(u => u.Email == email).FirstOrDefaultAsync();
    }

    public async Task<List<User>> GetAllAsync()
    {
        return await _usersCollection.Find(Builders<User>.Filter.Empty).ToListAsync();
    }

    public async Task<string> CreateAsync(User user)
    {
        user.Id = ObjectId.GenerateNewId().ToString();
        user.CreatedAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;
        await _usersCollection.InsertOneAsync(user);
        return user.Id;
    }

    public async Task UpdateAsync(string id, User user)
    {
        user.Id = id;
        user.UpdatedAt = DateTime.UtcNow;
        await _usersCollection.ReplaceOneAsync(u => u.Id == id, user);
    }

    public async Task DeleteAsync(string id)
    {
        await _usersCollection.DeleteOneAsync(u => u.Id == id);
    }
}
