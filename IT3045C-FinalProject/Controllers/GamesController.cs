
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Api.Models;
using Api.Data;

public class GamesController : Controller
{
    private readonly ApplicationDbContext _context;

    public GamesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Games>>> GetGames()
        => await _context.Games.ToListAsync();

    // GET: GAMESS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Games.ToListAsync());
    }

    // GET: GAMESS/Details/5
    public async Task<IActionResult> Details(int? gameid)
    {
        if (gameid == null)
        {
            return NotFound();
        }

        var games = await _context.Games
            .FirstOrDefaultAsync(m => m.GameId == gameid);
        if (games == null)
        {
            return NotFound();
        }

        return View(games);
    }

    // GET: GAMESS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: GAMESS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("GameId,Title,DevName,ReleaseYear,Genre")] Games games)
    {
        if (ModelState.IsValid)
        {
            _context.Add(games);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(games);
    }

    // GET: GAMESS/Edit/5
    public async Task<IActionResult> Edit(int? gameid)
    {
        if (gameid == null)
        {
            return NotFound();
        }

        var games = await _context.Games.FindAsync(gameid);
        if (games == null)
        {
            return NotFound();
        }
        return View(games);
    }

    // POST: GAMESS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? gameid, [Bind("GameId,Title,DevName,ReleaseYear,Genre")] Games games)
    {
        if (gameid != games.GameId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(games);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GamesExists(games.GameId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(games);
    }

    // GET: GAMESS/Delete/5
    public async Task<IActionResult> Delete(int? gameid)
    {
        if (gameid == null)
        {
            return NotFound();
        }

        var games = await _context.Games
            .FirstOrDefaultAsync(m => m.GameId == gameid);
        if (games == null)
        {
            return NotFound();
        }

        return View(games);
    }

    // POST: GAMESS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? gameid)
    {
        var games = await _context.Games.FindAsync(gameid);
        if (games != null)
        {
            _context.Games.Remove(games);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool GamesExists(int? gameid)
    {
        return _context.Games.Any(e => e.GameId == gameid);
    }
}
