using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private readonly AppDbContext _context;
    public LoansController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<List<Loan>>> GetAll()
        => Ok(await _context.Loans
            .AsNoTracking()
            .Include(l => l.Book)
            .Include(l => l.Member)
            .ToListAsync());

    [HttpPost]
    public async Task<ActionResult<Loan>> Create(Loan input)
    {
        var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == input.BookId);
        if (book is null) return BadRequest("Book not found.");

        var member = await _context.Members.FirstOrDefaultAsync(m => m.Id == input.MemberId);
        if (member is null) return BadRequest("Member not found.");

        if (book.AvailableCopies <= 0) return Conflict("No available copies.");

        book.AvailableCopies -= 1;

        var loan = new Loan
        {
            BookId = input.BookId,
            MemberId = input.MemberId,
            LoanDate = DateTime.UtcNow
        };

        _context.Loans.Add(loan);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = loan.Id }, loan);
    }

    [HttpPut("{id:int}/return")]
    public async Task<IActionResult> ReturnBook(int id)
    {
        var loan = await _context.Loans.FirstOrDefaultAsync(l => l.Id == id);
        if (loan is null) return NotFound();
        if (loan.ReturnDate is not null) return Conflict("Already returned.");

        var book = await _context.Books.FirstAsync(b => b.Id == loan.BookId);
        book.AvailableCopies += 1;

        loan.ReturnDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return NoContent();
    }
}
