using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BibliothequeAPI.Models;
using BibliothequeAPI.Services;

namespace BibliothequeAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Book>>> GetAll()
    {
        try
        {
            var books = await _bookService.GetAllAsync();
            return Ok(books);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Book>> GetById(string id)
    {
        try
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
                return NotFound(new { message = "Livre non trouvé" });

            return Ok(book);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<Book>>> Search([FromQuery] string query)
    {
        try
        {
            if (string.IsNullOrEmpty(query))
                return BadRequest(new { message = "Veuillez fournir un terme de recherche" });

            var books = await _bookService.SearchAsync(query);
            return Ok(books);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpGet("category/{category}")]
    public async Task<ActionResult<List<Book>>> GetByCategory(string category)
    {
        try
        {
            var books = await _bookService.GetByCategoryAsync(category);
            return Ok(books);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<string>> Create([FromBody] Book book)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var bookId = await _bookService.CreateAsync(book);
            return CreatedAtAction(nameof(GetById), new { id = bookId }, new { id = bookId });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Update(string id, [FromBody] Book book)
    {
        try
        {
            var existingBook = await _bookService.GetByIdAsync(id);
            if (existingBook == null)
                return NotFound(new { message = "Livre non trouvé" });

            await _bookService.UpdateAsync(id, book);
            return Ok(new { message = "Livre mis à jour avec succès" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(string id)
    {
        try
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
                return NotFound(new { message = "Livre non trouvé" });

            await _bookService.DeleteAsync(id);
            return Ok(new { message = "Livre supprimé avec succès" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }
}
