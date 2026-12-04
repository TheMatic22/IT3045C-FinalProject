using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Api.Models;
using Api.Data;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public MoviesController(ApplicationDbContext context)
    {
        _context = context;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetMovie([FromQuery] int? movieid)
    {
        if (movieid is null or 0)
        {
            return Ok(await _context.Movie
                .OrderBy(m => m.MovieId)
                .Take(5)
                .ToListAsync());
        }

        var movie = await _context.Movie.FindAsync(movieid.Value);

        if (movie == null)
        {
            return NotFound();
        }

        return Ok(movie);
    }
    // PUT: api/Movie/5
    [HttpPut("{movieid}")]
    public async Task<IActionResult> PutMovie(int movieid, Movie movie)
    {
        if (movieid != movie.MovieId)
        {
            return BadRequest();
        }

        _context.Entry(movie).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!MovieExists(movieid))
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

    // POST: api/Movie
    [HttpPost]
    public async Task<ActionResult<Movie>> PostMovie(Movie movie)
    {
        _context.Movie.Add(movie);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetMovie", new { movieid = movie.MovieId }, movie);
    }

    // DELETE: api/Movie/5
    [HttpDelete("{movieid}")]
    public async Task<IActionResult> DeleteMovie(int movieid)
    {
        var movie = await _context.Movie.FindAsync(movieid);
        if (movie == null)
        {
            return NotFound();
        }

        _context.Movie.Remove(movie);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool MovieExists(int movieid)
    {
        return _context.Movie.Any(e => e.MovieId == movieid);
    }
}
