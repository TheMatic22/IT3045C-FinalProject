using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Api.Models;
using Api.Data;

[Route("api/[controller]")]
[ApiController]
public class CarsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public CarsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetCar([FromQuery] int? id)
    {
        if (id is null or 0)
        {
            return Ok(await _context.Cars
                .OrderBy(c => c.Id)
                .Take(5)
                .ToListAsync());
        }

        var car = await _context.Cars.FindAsync(id.Value);

        if (car == null)
        {
            return NotFound();
        }

        return Ok(car);
    }


    // PUT: api/Car/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCar(int? id, Car car)
    {
        if (id != car.Id)
        {
            return BadRequest();
        }

        _context.Entry(car).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CarExists(id))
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

    // POST: api/Car
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Car>> PostCar(Car car)
    {
        _context.Cars.Add(car);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetCar", new { id = car.Id }, car);
    }

    // DELETE: api/Car/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCar(int? id)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car == null)
        {
            return NotFound();
        }

        _context.Cars.Remove(car);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool CarExists(int? id)
    {
        return _context.Cars.Any(e => e.Id == id);
    }
}
