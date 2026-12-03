using Allatmenhely.Models;
using Allatmenhely.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Allatmenhely.Controllers
{
    [ApiController]
    [Route("animals")]
    public class AnimalsController : ControllerBase
    {
        private readonly AnimalshelterContext _context;

        public AnimalsController(AnimalshelterContext context)
        {
            _context = context;
        }

        [HttpPost("newAnimal")]
        public async Task<IActionResult> NewAnimal(NewAnimalDto dto)
        {
            try
            {
                if (!await _context.Shelters.AnyAsync(s => s.Id == dto.ShelterId))
                {
                    return NotFound(new { message = "A menhely nem található.", result = (object?)null });
                }

                var animal = new Animal
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Species = dto.Species,
                    Age = dto.Age,
                    Weight = dto.Weight,
                    RegTime = DateTime.Now,
                    ShelterId = dto.ShelterId
                };

                _context.Animals.Add(animal);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Az állat sikeresen rögzítve.", result = animal });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, result = (object?)null });
            }
        }

        [HttpGet("allAnimal")]
        public async Task<IActionResult> AllAnimal()
        {
            try
            {
                var animals = await _context.Animals.ToListAsync();

                if (animals.Count == 0)
                {
                    return NotFound(new { message = "Nincs állat az adatbázisban.", result = (object?)null });
                }

                return Ok(new { message = "Sikeres lekérdezés.", result = animals });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, result = (object?)null });
            }
        }

        [HttpGet("byId")]
        public async Task<IActionResult> ById(Guid id)
        {
            try
            {
                var animal = await _context.Animals.FirstOrDefaultAsync(a => a.Id == id);

                if (animal == null)
                {
                    return NotFound(new { message = "Az állat nem található.", result = (object?)null });
                }

                return Ok(new { message = "Sikeres lekérdezés.", result = animal });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, result = (object?)null });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update(Guid id, UpdateAnimalDto dto)
        {
            try
            {
                var animal = await _context.Animals.FirstOrDefaultAsync(a => a.Id == id);

                if (animal == null)
                {
                    return NotFound(new { message = "Az állat nem található.", result = (object?)null });
                }

                if (!await _context.Shelters.AnyAsync(s => s.Id == dto.ShelterId))
                {
                    return NotFound(new { message = "A menhely nem található.", result = (object?)null });
                }

                animal.Name = dto.Name;
                animal.Species = dto.Species;
                animal.Age = dto.Age;
                animal.Weight = dto.Weight;
                animal.ShelterId = dto.ShelterId;

                await _context.SaveChangesAsync();

                return Ok(new { message = "Az állat sikeresen módosítva.", result = animal });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, result = (object?)null });
            }
        }

        [HttpDelete("deleteAnimal")]
        public async Task<IActionResult> DeleteAnimal(Guid id)
        {
            try
            {
                var animal = await _context.Animals.FirstOrDefaultAsync(a => a.Id == id);

                if (animal == null)
                {
                    return NotFound(new { message = "Az állat nem található.", result = (object?)null });
                }

                _context.Animals.Remove(animal);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Az állat sikeresen törölve.", result = animal });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, result = (object?)null });
            }
        }
    }
}