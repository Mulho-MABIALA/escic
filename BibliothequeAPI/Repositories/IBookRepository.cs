using BibliothequeAPI.Models;

namespace BibliothequeAPI.Repositories;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(string id);
    Task<Book?> GetByISBNAsync(string isbn);
    Task<List<Book>> GetByCategoryAsync(string category);
    Task<List<Book>> GetByAuthorAsync(string author);
    Task<List<Book>> SearchAsync(string query);
    Task<List<Book>> GetAllAsync();
    Task<string> CreateAsync(Book book);
    Task UpdateAsync(string id, Book book);
    Task DeleteAsync(string id);
}
