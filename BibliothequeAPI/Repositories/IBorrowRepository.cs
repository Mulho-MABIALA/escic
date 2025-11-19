using BibliothequeAPI.Models;

namespace BibliothequeAPI.Repositories;

public interface IBorrowRepository
{
    Task<Borrow?> GetByIdAsync(string id);
    Task<List<Borrow>> GetByUserIdAsync(string userId);
    Task<List<Borrow>> GetByBookIdAsync(string bookId);
    Task<List<Borrow>> GetActiveAsync();
    Task<List<Borrow>> GetOverdueAsync();
    Task<List<Borrow>> GetAllAsync();
    Task<string> CreateAsync(Borrow borrow);
    Task UpdateAsync(string id, Borrow borrow);
    Task DeleteAsync(string id);
}
