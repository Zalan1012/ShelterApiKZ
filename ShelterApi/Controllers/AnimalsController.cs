using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShelterApi.Models;
using ShelterApi.Models.DTOs;

namespace ShelterApi.Controllers;

[Route("animals")]
[ApiController]
public class AnimalsController : ControllerBase
{
    private readonly AnimalshelterContext _context;

    public AnimalsController(AnimalshelterContext context)
    {
        _context = context;
    }


    [HttpPost("newAnimal")]
    public async Task<ActionResult> NewAnimal(NewAnimalDto dto)
    {
        try
          
        {
            if (!await _context.Shelters.AnyAsync(s => s.Id == dto.ShelterId))
            {
                return NotFound(new { message = "Nincs ilyen menhely", result = (object?)null });
            }

            var animal = new Animal
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Species = dto.Species,
                Age = dto.Age,
                Weight = dto.Weight,
                ShelterId = dto.ShelterId,
                RegTime = DateTime.Now
            };

            await _context.Animals.AddAsync(animal);
            await _context.SaveChangesAsync();

            return StatusCode(201, new { message = "Felvevee", result = animal });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message, result = (object?)null });
        }
    }

    [HttpGet("allAnimal")]
    public async Task<ActionResult> AllAnimal()
    {
        try
        {
            var animals = await _context.Animals.ToListAsync();

            if (animals.Count == 0)
            {
                return NotFound(new { message = "Nem no", result = animals });
            }

            return Ok(new { message = "Sikeres lekérdezes", result = animals });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message, result = (object?)null });
        }


    }
    [HttpGet("byId")]
    public async Task<ActionResult> ById(Guid id)
    {
        try
        {
            var animal = await _context.Animals.FirstOrDefaultAsync(a => a.Id == id);

            if (animal == null)
            {
                return NotFound(new { message = "Nem no", result = animal });
            }

            return Ok(new { message = "Sikeres lekérdezes", result = animal });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message, result = (object?)null });
        }
    }

    [HttpPut("update")]
    public async Task<ActionResult> Update(Guid id, UpdateAnimalDto dto)
    {
        try
        {
            var animal = await _context.Animals.FirstOrDefaultAsync(a => a.Id == id);

            if (animal == null)
            {
                return NotFound(new { message = "Nincs ilyen allat", result = animal });
            }

            if (!await _context.Shelters.AnyAsync(s => s.Id == dto.ShelterId))
            {
                return NotFound(new { message = "Nincs ilyen menhely", result = (object?)null });
            }

            animal.Name = dto.Name;
            animal.Species = dto.Species;
            animal.Age = dto.Age;
            animal.Weight = dto.Weight;
            animal.ShelterId = dto.ShelterId;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Sikeres modositas", result = animal });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message, result = (object?)null });
        }
    }

    [HttpDelete("deleteAnimal")]
    public async Task<ActionResult> DeleteAnimal(Guid id)
    {
        try
        {
            var animal = await _context.Animals.FirstOrDefaultAsync(a => a.Id == id);

            if (animal == null)
            {
                return NotFound(new { message = "Nincs ilyen allat", result = animal });
            }

            _context.Animals.Remove(animal);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Sikeres torles", result = animal });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message, result = (object?)null });
        }
    }
}