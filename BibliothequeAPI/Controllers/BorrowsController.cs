using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BibliothequeAPI.Models;
using BibliothequeAPI.Services;
using System.Security.Claims;

namespace BibliothequeAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BorrowsController : ControllerBase
{
    private readonly IBorrowService _borrowService;
    private readonly IBookService _bookService;

    public BorrowsController(IBorrowService borrowService, IBookService bookService)
    {
        _borrowService = borrowService;
        _bookService = bookService;
    }

    [HttpGet]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<List<Borrow>>> GetAll()
    {
        try
        {
            var borrows = await _borrowService.GetAllAsync();
            return Ok(borrows);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Borrow>> GetById(string id)
    {
        try
        {
            var borrow = await _borrowService.GetByIdAsync(id);
            if (borrow == null)
                return NotFound(new { message = "Emprunt non trouvé" });

            // Vérifier que l'utilisateur n'accède que à ses propres emprunts
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (borrow.UserId != userId && !User.IsInRole("admin"))
                return Forbid();

            return Ok(borrow);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpGet("user")]
    public async Task<ActionResult<List<Borrow>>> GetByCurrentUser()
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var borrows = await _borrowService.GetByUserIdAsync(userId);
            return Ok(borrows);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpGet("active")]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<List<Borrow>>> GetActive()
    {
        try
        {
            var borrows = await _borrowService.GetActiveAsync();
            return Ok(borrows);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpGet("overdue")]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<List<Borrow>>> GetOverdue()
    {
        try
        {
            var borrows = await _borrowService.GetOverdueAsync();
            return Ok(borrows);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpPost("borrow/{bookId}")]
    public async Task<ActionResult<string>> BorrowBook(string bookId, [FromQuery] int days = 14)
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            // Vérifier que le livre existe
            var book = await _bookService.GetByIdAsync(bookId);
            if (book == null)
                return NotFound(new { message = "Livre non trouvé" });

            var borrowId = await _borrowService.BorrowBookAsync(userId, bookId, days);
            return Ok(new { id = borrowId, message = "Livre emprunté avec succès" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{borrowId}/return")]
    public async Task<IActionResult> ReturnBook(string borrowId)
    {
        try
        {
            var borrow = await _borrowService.GetByIdAsync(borrowId);
            if (borrow == null)
                return NotFound(new { message = "Emprunt non trouvé" });

            // Vérifier que l'utilisateur retourne son propre livre
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (borrow.UserId != userId && !User.IsInRole("admin"))
                return Forbid();

            var success = await _borrowService.ReturnBookAsync(borrowId);
            if (!success)
                return BadRequest(new { message = "Impossible de retourner le livre" });

            return Ok(new { message = "Livre retourné avec succès" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }
}
