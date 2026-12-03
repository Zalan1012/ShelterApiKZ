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
}