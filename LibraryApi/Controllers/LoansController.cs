using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryApi.Data;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/loans")]
[Authorize(Roles = "Admin")]
public class LoansController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool activeOnly = false)
    {
        var query = context.Loans.AsNoTracking();
        if (activeOnly) query = query.Where(x => x.ReturnedAt == null);
        return Ok(await query.OrderByDescending(x => x.BorrowedAt)
            .Select(x => new { x.Id, x.BookId, BookTitle = x.Book.Title, x.Borrower,
                x.BorrowedAt, x.DueAt, x.ReturnedAt }).ToListAsync());
    }

    [HttpPost("{id:int}/return")]
    public async Task<IActionResult> Return(int id)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();
        var now = DateTime.UtcNow;
        var changed = await context.Loans.Where(x => x.Id == id && x.ReturnedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.ReturnedAt, now));
        if (changed == 0)
            return NotFound(new { message = "Active loan not found." });

        var bookId = await context.Loans.Where(x => x.Id == id).Select(x => x.BookId).SingleAsync();
        await context.Books.Where(x => x.Id == bookId && x.AvailableCopies < x.TotalCopies)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.AvailableCopies, x => x.AvailableCopies + 1));
        await transaction.CommitAsync();
        return Ok(new { message = "Book returned." });
    }
}
