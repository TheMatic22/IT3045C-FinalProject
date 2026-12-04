
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Api.Models;
using Api.Data;

[Route("api/[controller]")]
[ApiController]
public class GamesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public GamesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetGames(int? id)
    {
        if (id == null || id == 0)
        {
            var games = await _context.Games
                .OrderBy(g => g.GameId)
                .Take(5)
                .ToListAsync();

            return Ok(games);
        }
        else
        {
            var games = await _context.Games
                .FirstOrDefaultAsync(g => g.GameId == id);

            if (games == null)
                return NotFound();

            return Ok(games);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(
    [Bind("GameId,Title,DevName,ReleaseYear,Genre")] Games games)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        _context.Add(games);
        await _context.SaveChangesAsync();

        return Ok(games);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Edit(int id, Games games)
    {
        if (id != games.GameId)
            return BadRequest();

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            _context.Update(games);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!GamesExists(games.GameId))
                return NotFound();
            else
                throw;
        }

        return Ok(games);
    }

    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var games = await _context.Games.FindAsync(id);

        if (games == null)
            return NotFound();

        _context.Games.Remove(games);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool GamesExists(int? gameid)
    {
        return _context.Games.Any(e => e.GameId == gameid);
    }
}
