using BibliothequeAPI.Models;
using BibliothequeAPI.Repositories;

namespace BibliothequeAPI.Services;

public interface IBookService
{
    Task<Book?> GetByIdAsync(string id);
    Task<List<Book>> GetAllAsync();
    Task<List<Book>> SearchAsync(string query);
    Task<List<Book>> GetByCategoryAsync(string category);
    Task<string> CreateAsync(Book book);
    Task UpdateAsync(string id, Book book);
    Task DeleteAsync(string id);
    Task<bool> IsAvailableAsync(string bookId, int quantity = 1);
}

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<Book?> GetByIdAsync(string id)
    {
        return await _bookRepository.GetByIdAsync(id);
    }

    public async Task<List<Book>> GetAllAsync()
    {
        return await _bookRepository.GetAllAsync();
    }

    public async Task<List<Book>> SearchAsync(string query)
    {
        return await _bookRepository.SearchAsync(query);
    }

    public async Task<List<Book>> GetByCategoryAsync(string category)
    {
        return await _bookRepository.GetByCategoryAsync(category);
    }

    public async Task<string> CreateAsync(Book book)
    {
        book.CreatedAt = DateTime.UtcNow;
        book.UpdatedAt = DateTime.UtcNow;
        return await _bookRepository.CreateAsync(book);
    }

    public async Task UpdateAsync(string id, Book book)
    {
        await _bookRepository.UpdateAsync(id, book);
    }

    public async Task DeleteAsync(string id)
    {
        await _bookRepository.DeleteAsync(id);
    }

    public async Task<bool> IsAvailableAsync(string bookId, int quantity = 1)
    {
        var book = await _bookRepository.GetByIdAsync(bookId);
        return book != null && book.AvailableCopies >= quantity;
    }
}
