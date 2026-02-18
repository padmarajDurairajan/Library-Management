using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly AppDbContext _context;
    public MembersController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<List<Member>>> GetAll()
        => Ok(await _context.Members.AsNoTracking().ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Member>> GetById(int id)
    {
        var member = await _context.Members.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        return member is null ? NotFound() : Ok(member);
    }

    [HttpPost]
    public async Task<ActionResult<Member>> Create(Member input)
    {
        _context.Members.Add(input);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = input.Id }, input);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Member input)
    {
        var existing = await _context.Members.FirstOrDefaultAsync(m => m.Id == id);
        if (existing is null) return NotFound();

        existing.FullName = input.FullName;
        existing.Email = input.Email;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _context.Members.FirstOrDefaultAsync(m => m.Id == id);
        if (existing is null) return NotFound();

        _context.Members.Remove(existing);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
