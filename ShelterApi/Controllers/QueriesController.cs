using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShelterApi.Models;

namespace ShelterApi.Controllers;

[Route("queries")]
[ApiController]
public class QueriesController : ControllerBase
{
    private readonly AnimalshelterContext _context;

    public QueriesController(AnimalshelterContext context)
    {
        _context = context;
    }

    [HttpGet("allSheltersWithAnimals")]
    public async Task<ActionResult> AllSheltersWithAnimals()
    {
        try
        {
            var shelters = await _context.Shelters.Include(s => s.Animals).ToListAsync();

            return Ok(new { message = "Sikeres lekerdezes", result = shelters });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message, result = (object?)null });
        }
    }

    [HttpGet("allAnimalsWithShelter")]
    public async Task<ActionResult> AllAnimalsWithShelter()
    {
        try
        {
            var animals = await _context.Animals
                .Join(_context.Shelters,
                    a => a.ShelterId,
                    s => s.Id,
                    (a, s) => new { a.Id, a.Name, a.Species, a.Age, a.Weight, a.RegTime, ShelterName = s.Name })
                .ToListAsync();

            return Ok(new { message = "Sikeres lekerdezs.", result = animals });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message, result = (object?)null });
        }
    }

    [HttpGet("animalsOfShelter")]
    public async Task<ActionResult> AnimalsOfShelter(Guid shelterId)
    {
        try
        {
            var shelter = await _context.Shelters
                .Include(s => s.Animals)
                .Where(s => s.Id == shelterId)
                .FirstOrDefaultAsync();

            if (shelter == null)
            {
                return NotFound(new { message = "Nincs ilyen menhely", result = shelter });
            }

            return Ok(new { message = "Sikeres lekrdezes", result = shelter });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message, result = (object?)null });
        }
    }



    [HttpGet("animalCountByShelter")]
    public async Task<ActionResult> AnimalCountByShelter()
    {
        try
        {
            var counts = await _context.Shelters
                .Select(s => new { s.Name, AnimalCount = s.Animals.Count() })
                .OrderByDescending(x => x.AnimalCount)
                .ToListAsync();

            return Ok(new { message = "Sikeres lekerdezes", result = counts });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message, result = (object?)null });
        }
    }
}
