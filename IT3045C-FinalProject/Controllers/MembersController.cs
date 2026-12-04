using Api.Data;
using Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public MembersController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Members
    [HttpGet]
    public async Task<IActionResult> GetMembers(int? id)
    {
        if (id is null or 0)
        {
            return Ok(await _context.Members
            .OrderBy(m => m.MembersId)
            .Take(5)
            .ToListAsync());
        }

        var members = await _context.Members.FindAsync(id.Value);

        if (members == null)
        {
            return NotFound();
        }

        return Ok(members);
    }

    // PUT: api/Members/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMembers(int id, Members members)
    {
        if (id != members.MembersId)
        {
            return BadRequest();
        }

        _context.Entry(members).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!MembersExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Members
    [HttpPost]
    public async Task<ActionResult<Members>> PostMembers(Members members)
    {
        _context.Members.Add(members);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetMembers", new { id = members.MembersId }, members);
    }

    // DELETE: api/Members/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMembers(int id)
    {
        var members = await _context.Members.FindAsync(id);
        if (members == null)
        {
            return NotFound();
        }

        _context.Members.Remove(members);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool MembersExists(int id)
    {
        return _context.Members.Any(e => e.MembersId == id);
    }
}
