using BibliothequeAPI.Models;
using BibliothequeAPI.Repositories;

namespace BibliothequeAPI.Services;

public interface IBorrowService
{
    Task<Borrow?> GetByIdAsync(string id);
    Task<List<Borrow>> GetByUserIdAsync(string userId);
    Task<List<Borrow>> GetActiveAsync();
    Task<List<Borrow>> GetOverdueAsync();
    Task<string> BorrowBookAsync(string userId, string bookId, int borrowDays = 14);
    Task<bool> ReturnBookAsync(string borrowId);
    Task<List<Borrow>> GetAllAsync();
}

public class BorrowService : IBorrowService
{
    private readonly IBorrowRepository _borrowRepository;
    private readonly IBookRepository _bookRepository;

    public BorrowService(IBorrowRepository borrowRepository, IBookRepository bookRepository)
    {
        _borrowRepository = borrowRepository;
        _bookRepository = bookRepository;
    }

    public async Task<Borrow?> GetByIdAsync(string id)
    {
        return await _borrowRepository.GetByIdAsync(id);
    }

    public async Task<List<Borrow>> GetByUserIdAsync(string userId)
    {
        return await _borrowRepository.GetByUserIdAsync(userId);
    }

    public async Task<List<Borrow>> GetActiveAsync()
    {
        return await _borrowRepository.GetActiveAsync();
    }

    public async Task<List<Borrow>> GetOverdueAsync()
    {
        return await _borrowRepository.GetOverdueAsync();
    }

    public async Task<string> BorrowBookAsync(string userId, string bookId, int borrowDays = 14)
    {
        // Vérifier si le livre existe
        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book == null)
            throw new Exception("Le livre n'existe pas");

        // Vérifier la disponibilité
        if (book.AvailableCopies <= 0)
            throw new Exception("Le livre n'est pas disponible");

        // Créer l'emprunt
        var borrow = new Borrow
        {
            UserId = userId,
            BookId = bookId,
            BorrowDate = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(borrowDays),
            Status = "active"
        };

        var borrowId = await _borrowRepository.CreateAsync(borrow);

        // Mettre à jour la disponibilité du livre
        book.AvailableCopies--;
        await _bookRepository.UpdateAsync(bookId, book);

        return borrowId;
    }

    public async Task<bool> ReturnBookAsync(string borrowId)
    {
        var borrow = await _borrowRepository.GetByIdAsync(borrowId);
        if (borrow == null)
            return false;

        // Mettre à jour le statut de l'emprunt
        borrow.Status = "returned";
        borrow.ReturnDate = DateTime.UtcNow;
        await _borrowRepository.UpdateAsync(borrowId, borrow);

        // Mettre à jour la disponibilité du livre
        var book = await _bookRepository.GetByIdAsync(borrow.BookId);
        if (book != null)
        {
            book.AvailableCopies++;
            await _bookRepository.UpdateAsync(borrow.BookId, book);
        }

        return true;
    }

    public async Task<List<Borrow>> GetAllAsync()
    {
        return await _borrowRepository.GetAllAsync();
    }
}
