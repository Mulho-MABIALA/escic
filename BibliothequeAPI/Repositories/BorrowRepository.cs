using MongoDB.Bson;
using MongoDB.Driver;
using BibliothequeAPI.Models;
using BibliothequeAPI.Services;

namespace BibliothequeAPI.Repositories;

public class BorrowRepository : IBorrowRepository
{
    private readonly IMongoCollection<Borrow> _borrowsCollection;

    public BorrowRepository(MongoDBContext context)
    {
        _borrowsCollection = context.Borrows;
    }

    public async Task<Borrow?> GetByIdAsync(string id)
    {
        return await _borrowsCollection.Find(b => b.Id == id).FirstOrDefaultAsync();
    }

    public async Task<List<Borrow>> GetByUserIdAsync(string userId)
    {
        return await _borrowsCollection.Find(b => b.UserId == userId).ToListAsync();
    }

    public async Task<List<Borrow>> GetByBookIdAsync(string bookId)
    {
        return await _borrowsCollection.Find(b => b.BookId == bookId).ToListAsync();
    }

    public async Task<List<Borrow>> GetActiveAsync()
    {
        return await _borrowsCollection.Find(b => b.Status == "active").ToListAsync();
    }

    public async Task<List<Borrow>> GetOverdueAsync()
    {
        return await _borrowsCollection.Find(b => b.DueDate < DateTime.UtcNow && b.Status == "active").ToListAsync();
    }

    public async Task<List<Borrow>> GetAllAsync()
    {
        return await _borrowsCollection.Find(Builders<Borrow>.Filter.Empty).ToListAsync();
    }

    public async Task<string> CreateAsync(Borrow borrow)
    {
        borrow.Id = ObjectId.GenerateNewId().ToString();
        await _borrowsCollection.InsertOneAsync(borrow);
        return borrow.Id;
    }

    public async Task UpdateAsync(string id, Borrow borrow)
    {
        borrow.Id = id;
        await _borrowsCollection.ReplaceOneAsync(b => b.Id == id, borrow);
    }

    public async Task DeleteAsync(string id)
    {
        await _borrowsCollection.DeleteOneAsync(b => b.Id == id);
    }
}
