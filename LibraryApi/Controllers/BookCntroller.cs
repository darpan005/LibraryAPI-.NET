using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryApi.DTOs;
using LibraryApi.Data;
using LibraryApi.Models;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/book")]
public class BookController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search = null)
    {
        var query = context.Books.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.Title.Contains(term) || x.Author.Contains(term));
        }
        return Ok(await query.OrderBy(x => x.Title).ThenBy(x => x.Id).ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var book = await context.Books.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return book == null ? NotFound(new { message = "Book not found." }) : Ok(book);
    }

    [Authorize(Roles = "Member,Admin")]
    [HttpPost("borrow/{id:int}")]
    public async Task<IActionResult> BorrowBook(int id, [FromBody] BorrowDto dto)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();
        var changed = await context.Books.Where(x => x.Id == id && x.AvailableCopies > 0)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.AvailableCopies, x => x.AvailableCopies - 1));
        if (changed == 0)
        {
            if (!await context.Books.AnyAsync(x => x.Id == id))
                return NotFound(new { message = "Book not found." });
            return BadRequest(new { message = "No copies are available." });
        }
        var now = DateTime.UtcNow;
        var loan = new Loan { BookId = id, Borrower = dto.Borrower.Trim(),
            BorrowedAt = now, DueAt = now.AddDays(dto.Days) };
        context.Loans.Add(loan);
        await context.SaveChangesAsync();
        await transaction.CommitAsync();
        return Ok(new { message = "Book borrowed.", loan.Id, loan.DueAt });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateBookDto dto)
    {
        var book = new Book { Title = dto.Title.Trim(), Author = dto.Author.Trim(),
            TotalCopies = dto.TotalCopies, AvailableCopies = dto.TotalCopies };
        context.Books.Add(book);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateBookDto dto)
    {
        if (dto.AvailableCopies > dto.TotalCopies)
            return BadRequest(new { message = "Available copies cannot exceed total copies." });
        await using var transaction = await context.Database.BeginTransactionAsync();
        var book = await context.Books.FindAsync(id);
        if (book == null) return NotFound(new { message = "Book not found." });
        var active = await context.Loans.CountAsync(x => x.BookId == id && x.ReturnedAt == null);
        if (dto.TotalCopies - dto.AvailableCopies < active)
            return BadRequest(new { message = "Copy counts must include all active loans." });
        book.Title = dto.Title.Trim();
        book.Author = dto.Author.Trim();
        book.TotalCopies = dto.TotalCopies;
        book.AvailableCopies = dto.AvailableCopies;
        await context.SaveChangesAsync();
        await transaction.CommitAsync();
        return Ok(book);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (await context.Loans.AnyAsync(x => x.BookId == id))
            return BadRequest(new { message = "Books with loan history cannot be deleted." });
        var book = await context.Books.FindAsync(id);
        if (book == null) return NotFound(new { message = "Book not found." });
        context.Books.Remove(book);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
