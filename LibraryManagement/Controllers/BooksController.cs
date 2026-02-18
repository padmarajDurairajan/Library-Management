using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _context;
    public BooksController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<List<Book>>> GetAll()
        => Ok(await _context.Books.AsNoTracking().ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Book>> GetById(int id)
    {
        var book = await _context.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
        return book is null ? NotFound() : Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult<Book>> Create(Book input)
    {
        _context.Books.Add(input);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = input.Id }, input);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Book input)
    {
        var existing = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (existing is null) return NotFound();

        existing.Title = input.Title;
        existing.Author = input.Author;
        existing.Isbn = input.Isbn;
        existing.AvailableCopies = input.AvailableCopies;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (existing is null) return NotFound();

        _context.Books.Remove(existing);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
