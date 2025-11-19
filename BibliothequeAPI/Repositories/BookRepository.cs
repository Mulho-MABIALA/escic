using MongoDB.Bson;
using MongoDB.Driver;
using BibliothequeAPI.Models;
using BibliothequeAPI.Services;

namespace BibliothequeAPI.Repositories;

public class BookRepository : IBookRepository
{
    private readonly IMongoCollection<Book> _booksCollection;

    public BookRepository(MongoDBContext context)
    {
        _booksCollection = context.Books;
    }

    public async Task<Book?> GetByIdAsync(string id)
    {
        return await _booksCollection.Find(b => b.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Book?> GetByISBNAsync(string isbn)
    {
        return await _booksCollection.Find(b => b.ISBN == isbn).FirstOrDefaultAsync();
    }

    public async Task<List<Book>> GetByCategoryAsync(string category)
    {
        return await _booksCollection.Find(b => b.Category == category).ToListAsync();
    }

    public async Task<List<Book>> GetByAuthorAsync(string author)
    {
        return await _booksCollection.Find(b => b.Author.Contains(author)).ToListAsync();
    }

    public async Task<List<Book>> SearchAsync(string query)
    {
        var filter = Builders<Book>.Filter.Or(
            Builders<Book>.Filter.Regex(b => b.Title, query),
            Builders<Book>.Filter.Regex(b => b.Author, query),
            Builders<Book>.Filter.Regex(b => b.Description, query)
        );
        return await _booksCollection.Find(filter).ToListAsync();
    }

    public async Task<List<Book>> GetAllAsync()
    {
        return await _booksCollection.Find(Builders<Book>.Filter.Empty).ToListAsync();
    }

    public async Task<string> CreateAsync(Book book)
    {
        book.Id = ObjectId.GenerateNewId().ToString();
        book.CreatedAt = DateTime.UtcNow;
        book.UpdatedAt = DateTime.UtcNow;
        book.AvailableCopies = book.Quantity;
        await _booksCollection.InsertOneAsync(book);
        return book.Id;
    }

    public async Task UpdateAsync(string id, Book book)
    {
        book.Id = id;
        book.UpdatedAt = DateTime.UtcNow;
        await _booksCollection.ReplaceOneAsync(b => b.Id == id, book);
    }

    public async Task DeleteAsync(string id)
    {
        await _booksCollection.DeleteOneAsync(b => b.Id == id);
    }
}
