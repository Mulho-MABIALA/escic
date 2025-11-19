using Microsoft.AspNetCore.Mvc;
using BibliothequeAPI.Models;
using BibliothequeAPI.Services;
using BibliothequeAPI.Repositories;

namespace BibliothequeAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DevController : ControllerBase
{
    private readonly IBookService _bookService;
    private readonly IUserRepository _userRepository;

    public DevController(IBookService bookService, IUserRepository userRepository)
    {
        _bookService = bookService;
        _userRepository = userRepository;
    }

    /// <summary>
    /// Ajoute des données de test à la base de données (DÉVELOPPEMENT UNIQUEMENT)
    /// </summary>
    [HttpPost("seed-data")]
    public async Task<IActionResult> SeedTestData()
    {
        try
        {
            // Vérifier si la base de données contient déjà des livres
            var existingBooks = await _bookService.GetAllAsync();
            if (existingBooks.Count > 0)
                return BadRequest(new { message = "Les données de test existent déjà" });

            var books = new List<Book>
            {
                new Book
                {
                    Title = "1984",
                    Author = "George Orwell",
                    ISBN = "978-0451524935",
                    Description = "Un roman dystopique sur un régime totalitaire",
                    Language = "French",
                    Category = "Science-Fiction",
                    Quantity = 3,
                    AvailableCopies = 3,
                    Rating = 4.5,
                    PublishedDate = new DateTime(1949, 1, 1),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Title = "Le Seigneur des Anneaux",
                    Author = "J.R.R. Tolkien",
                    ISBN = "978-2253048199",
                    Description = "Une épopée fantastique",
                    Language = "French",
                    Category = "Fantasy",
                    Quantity = 2,
                    AvailableCopies = 2,
                    Rating = 4.8,
                    PublishedDate = new DateTime(1954, 7, 29),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Title = "Harry Potter et la Pierre Philosophale",
                    Author = "J.K. Rowling",
                    ISBN = "978-2070512522",
                    Description = "Les aventures d'un jeune sorcier",
                    Language = "French",
                    Category = "Fantasy",
                    Quantity = 4,
                    AvailableCopies = 4,
                    Rating = 4.7,
                    PublishedDate = new DateTime(1997, 6, 26),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Title = "Le Comte de Monte-Cristo",
                    Author = "Alexandre Dumas",
                    ISBN = "978-2070512287",
                    Description = "Une histoire d'aventure et de vengeance",
                    Language = "French",
                    Category = "Adventure",
                    Quantity = 2,
                    AvailableCopies = 2,
                    Rating = 4.6,
                    PublishedDate = new DateTime(1844, 8, 28),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Title = "Les Misérables",
                    Author = "Victor Hugo",
                    ISBN = "978-2070512379",
                    Description = "Un roman épique de la vie parisienne",
                    Language = "French",
                    Category = "Classic",
                    Quantity = 3,
                    AvailableCopies = 3,
                    Rating = 4.4,
                    PublishedDate = new DateTime(1862, 4, 3),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Title = "Dune",
                    Author = "Frank Herbert",
                    ISBN = "978-2253048206",
                    Description = "Un épique de science-fiction sur une planète désertique",
                    Language = "French",
                    Category = "Science-Fiction",
                    Quantity = 2,
                    AvailableCopies = 2,
                    Rating = 4.5,
                    PublishedDate = new DateTime(1965, 6, 1),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Title = "Orgueil et Préjugés",
                    Author = "Jane Austen",
                    ISBN = "978-2070512397",
                    Description = "Une romance Regency anglaise",
                    Language = "French",
                    Category = "Romance",
                    Quantity = 3,
                    AvailableCopies = 3,
                    Rating = 4.6,
                    PublishedDate = new DateTime(1813, 1, 28),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Title = "Le Hobbit",
                    Author = "J.R.R. Tolkien",
                    ISBN = "978-2253048213",
                    Description = "L'aventure de Bilbo Sacquet",
                    Language = "French",
                    Category = "Fantasy",
                    Quantity = 2,
                    AvailableCopies = 2,
                    Rating = 4.7,
                    PublishedDate = new DateTime(1937, 9, 21),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Title = "Fondation",
                    Author = "Isaac Asimov",
                    ISBN = "978-2253048220",
                    Description = "Une série de science-fiction fondamentale",
                    Language = "French",
                    Category = "Science-Fiction",
                    Quantity = 2,
                    AvailableCopies = 2,
                    Rating = 4.5,
                    PublishedDate = new DateTime(1951, 6, 1),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Title = "Jane Eyre",
                    Author = "Charlotte Brontë",
                    ISBN = "978-2253048237",
                    Description = "Une histoire de passion et d'indépendance",
                    Language = "French",
                    Category = "Romance",
                    Quantity = 2,
                    AvailableCopies = 2,
                    Rating = 4.6,
                    PublishedDate = new DateTime(1847, 10, 16),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            // Ajouter tous les livres
            foreach (var book in books)
            {
                await _bookService.CreateAsync(book);
            }

            return Ok(new
            {
                message = "10 livres de test ajoutés avec succès",
                count = books.Count
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Met à jour le rôle d'un utilisateur (DÉVELOPPEMENT UNIQUEMENT)
    /// </summary>
    [HttpPost("promote-admin/{username}")]
    public async Task<IActionResult> PromoteToAdmin(string username)
    {
        try
        {
            var user = await _userRepository.GetByUsernameAsync(username);
            if (user == null)
                return NotFound(new { message = "Utilisateur non trouvé" });

            user.Role = "admin";
            await _userRepository.UpdateAsync(user.Id, user);

            return Ok(new { message = $"L'utilisateur {username} est maintenant admin" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }
}
